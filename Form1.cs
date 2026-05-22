using Docnet.Core;
using Docnet.Core.Models;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using SkiaSharp;
using System;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PdfImageExporter
{
    [SupportedOSPlatform("windows")]
    public partial class Form1 : Form
    {
        private WebView2? webView;
        private static readonly object FolderLock = new object();
        private bool isAutoFlipping = false;
        private string currentSessionFolder = "";

        public Form1()
        {
            InitializeComponent();
            InitializeWebView();
            SetupCustomControls();
        }

        private void SetupCustomControls()
        {
            numericUpDown1.Minimum = 72;
            numericUpDown1.Maximum = 1200;
            if (numericUpDown1.Value < 300) numericUpDown1.Value = 300;
        }

        private async void InitializeWebView()
        {
            try
            {
                webView = new WebView2 { Dock = DockStyle.Fill };
                pnlBrowser.Controls.Add(webView);

                string userDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PdfImageExporter_Cache");
                var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);

                await webView.EnsureCoreWebView2Async(env);

                if (webView.CoreWebView2 != null)
                {
                    webView.CoreWebView2.WebResourceResponseReceived += CoreWebView2_WebResourceResponseReceived;
                    webView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("WebView2 motoru başlatılamadı! Edge Runtime yüklü olduğundan emin olun.\nHata: " + ex.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 1. "PC" BUTONU (YEREL BİLGİSAYARDAN PDF SEÇME)
        private void btnSelectPdf_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Dışarı Aktarılacak PDF Dosyasını Seçin";
                ofd.Filter = "PDF Dosyaları (*.pdf)|*.pdf";
                if (ofd.ShowDialog() != DialogResult.OK) return;
                txtPdfPath.Text = ofd.FileName;
            }
        }

        // 2. "RESİMLERİ AKTAR" BUTONU (YEREL PDF'İ RESME DÖNÜŞTÜRME)
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPdfPath.Text) || !File.Exists(txtPdfPath.Text))
            {
                MessageBox.Show("Lütfen geçerli bir PDF dosyası seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ProcessPdfSource(txtPdfPath.Text, null);
        }

        // 3. "web" BUTONU (SİTEYİ TARAYICIDA AÇMA)
        private void btnOpenBrowser_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim();
            if (string.IsNullOrEmpty(url) || !url.StartsWith("http"))
            {
                MessageBox.Show("Lütfen önce geçerli bir internet adresi girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            currentSessionFolder = Path.Combine(desktopPath, "Yakalanan_Dergi_Sayfalari", "Kitap_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));

            if (webView?.CoreWebView2 != null)
            {
                webView.CoreWebView2.Navigate(url);
            }
        }

        // 4. "RUN" BUTONU (OTOMATİK SAYFA ÇEVİRME BOTU)
        private void btnRunAutoFlip_Click(object sender, EventArgs e)
        {
            if (webView?.CoreWebView2 == null) return;

            isAutoFlipping = !isAutoFlipping;

            if (sender is System.Windows.Forms.Button dynamicButton)
            {
                if (isAutoFlipping)
                {
                    dynamicButton.Text = "STOP";
                    dynamicButton.BackColor = System.Drawing.Color.Red;
                    TriggerJavaScriptFlip();
                }
                else
                {
                    dynamicButton.Text = "RUN";
                    dynamicButton.BackColor = System.Drawing.Color.Green;
                }
            }
        }

        private async void CoreWebView2_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (!isAutoFlipping) return;
            await Task.Delay(1500); // Sayfa yüklenme gecikmesi
            TriggerJavaScriptFlip();
        }

        private async void TriggerJavaScriptFlip()
        {
            if (webView?.CoreWebView2 == null || !isAutoFlipping) return;

            string jsScript = @"
                (function() {
                    var nextBtn = document.querySelector('.next-button') || 
                                  document.querySelector('.icon-next') || 
                                  document.querySelector('.btn-next') ||
                                  document.querySelector('.next') ||
                                  document.querySelector('[class*=""next""]');
                    
                    if (nextBtn) {
                        if(nextBtn.classList.contains('disabled') || nextBtn.getAttribute('disabled') === 'true' || nextBtn.style.pointerEvents === 'none') {
                            return 'END_OF_BOOK';
                        }
                        nextBtn.click();
                        return 'CLICKED';
                    }
                    
                    var event = new KeyboardEvent('keydown', { keyCode: 39, which: 39 });
                    document.dispatchEvent(event);
                    return 'KEY_SENT';
                })();";

            try
            {
                string result = await webView.CoreWebView2.ExecuteScriptAsync(jsScript);
                if (result != null && result.Contains("END_OF_BOOK"))
                {
                    StopAutoFlipAndBuild();
                }
            }
            catch { }
        }

        private void StopAutoFlipAndBuild()
        {
            isAutoFlipping = false;
            this.BeginInvoke((MethodInvoker)delegate {
                Control[] runButtons = this.Controls.Find("btnRunAutoFlip", true);
                if (runButtons.Length > 0 && runButtons[0] is System.Windows.Forms.Button myButton)
                {
                    myButton.Text = "RUN";
                    myButton.BackColor = System.Drawing.Color.Green;
                }
                MessageBox.Show("Kitabın sonuna ulaşıldı! Otomatik çevirme botu durduruldu. Şimdi üstteki 'Sayfa Birleştir' butonuna basarak yüksek çözünürlüklü çıktı alabilirsiniz.", "Kitap Bitti", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        // ASENKRON AĞ TRAFİĞİ TAKİPÇİSİ
        private async void CoreWebView2_WebResourceResponseReceived(object? sender, CoreWebView2WebResourceResponseReceivedEventArgs e)
        {
            if (e.Response == null) return;

            int statusCode = e.Response.StatusCode;
            if (statusCode != 200 && statusCode != 304) return;

            string? rawUrl = null;
            string? contentType = null;

            try
            {
                rawUrl = e.Request?.Uri;
                if (e.Response.Headers != null)
                {
                    contentType = e.Response.Headers.GetHeader("Content-Type")?.ToLower();
                }
            }
            catch { return; }

            if (string.IsNullOrEmpty(rawUrl) || !rawUrl.StartsWith("http")) return;

            try
            {
                using (Stream responseStream = await e.Response.GetContentAsync())
                {
                    if (responseStream == null) return;

                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        await responseStream.CopyToAsync(memoryStream);
                        byte[] interceptedBytes = memoryStream.ToArray();

                        if (interceptedBytes.Length < 50000) return;

                        string fileHeader = Encoding.ASCII.GetString(interceptedBytes, 0, Math.Min(4, interceptedBytes.Length));
                        bool isRealPdf = fileHeader.StartsWith("%PDF", StringComparison.Ordinal);

                        if (isRealPdf)
                        {
                            if (!string.IsNullOrEmpty(currentSessionFolder))
                            {
                                string localSessionFolder = currentSessionFolder;
                                _ = Task.Run(() => {
                                    try
                                    {
                                        lock (FolderLock) { if (!Directory.Exists(localSessionFolder)) Directory.CreateDirectory(localSessionFolder); }
                                        File.WriteAllBytes(Path.Combine(localSessionFolder, "OrijinalBelge_" + DateTime.Now.Ticks + ".pdf"), interceptedBytes);
                                    }
                                    catch { }
                                });
                            }
                        }
                        else if (contentType != null && (contentType.StartsWith("image/") || contentType.Contains("octet-stream")))
                        {
                            bool shouldSplit = false;
                            this.Invoke((MethodInvoker)delegate {
                            Control[] controls = this.Controls.Find("chkSplitPages", true);
                                if (controls.Length > 0 && controls[0] is CheckBox chk) shouldSplit = chk.Checked;
                            });
                            _ = Task.Run(() => SafeSaveToDiskExtended(interceptedBytes, shouldSplit));
                        }
                    }
                }
            }
            catch { }
        }
        private async Task SafeSaveToDiskExtended(byte[] fileBytes, bool shouldSplit)
        {
            try
            {
                if (string.IsNullOrEmpty(currentSessionFolder)) return;
                lock (FolderLock)
                {
                    if (!Directory.Exists(currentSessionFolder))
                        Directory.CreateDirectory(currentSessionFolder);
                }
                using (SKBitmap originalBitmap = SKBitmap.Decode(fileBytes))
                {
                    if (originalBitmap == null) return;
                    if (shouldSplit && originalBitmap.Width > originalBitmap.Height)
                    {
                        int halfWidth = originalBitmap.Width / 2;
                        using (SKBitmap leftPage = new SKBitmap(halfWidth, originalBitmap.Height))
                        {
                            originalBitmap.ExtractSubset(leftPage, new SKRectI(0, 0, halfWidth, originalBitmap.Height));
                            await SaveBitmapWithTimestamp(leftPage, "_Sol");
                        }
                        using (SKBitmap rightPage = new SKBitmap(halfWidth, originalBitmap.Height))
                        {
                            originalBitmap.ExtractSubset(rightPage, new SKRectI(halfWidth, 0, originalBitmap.Width, originalBitmap.Height));
                            await SaveBitmapWithTimestamp(rightPage, "_Sag");
                        }
                    }
                    else
                    {
                        await SaveBitmapWithTimestamp(originalBitmap, "");
                    }
                }
            }
            catch { }
        }
        private async Task SaveBitmapWithTimestamp(SKBitmap bitmap, string suffix)
        {
            string fileName = "Sayfa_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + suffix + ".png";
            string fullPath = Path.Combine(currentSessionFolder, fileName);
            using (SKImage image = SKImage.FromBitmap(bitmap))
            using (SKData data = image.Encode(SKEncodedImageFormat.Png, 100))
            using (FileStream fs = File.OpenWrite(fullPath))
            {
                await data.AsStream().CopyToAsync(fs);
            }
        }
        // 5. "SAYFA BİRLEŞTİR" BUTONU (YÜKSEK ÇÖZÜNÜRLÜKLÜ VE SIKIŞTIRMALI PDF MOTORU)
        private async void btnCreatePdf_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentSessionFolder) || !Directory.Exists(currentSessionFolder))
            {
                MessageBox.Show("Önce tarayıcıdan bir flipbook açıp sayfaların kaydedilmesini sağlayın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string[] imageFiles = Directory.GetFiles(currentSessionFolder, "*.png");
            if (imageFiles.Length == 0)
            {
                MessageBox.Show("Klasörde birleştirilecek herhangi bir sayfa resmi bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Array.Sort(imageFiles);
            int selectedDpi = (int)numericUpDown1.Value;
            bool useCompression = false;
            Control[] compressControls = this.Controls.Find("chkCompressPdf", true);
            if (compressControls.Length > 0 && compressControls[0] is CheckBox chkComp)
                useCompression = chkComp.Checked;
            string? parentDirectory = Directory.GetParent(currentSessionFolder)?.FullName;
            if (string.IsNullOrEmpty(parentDirectory)) return;
            string suffix = useCompression ? "_Sikistirilmis_WebP" : "Maksimum_Kalite";
            string pdfOutputPath = Path.Combine(parentDirectory, "Birlestirilmis_Dokuman" + selectedDpi + "DPI" + suffix + ".pdf");
            System.Windows.Forms.Button? triggerButton = null;
            triggerButton = sender as System.Windows.Forms.Button;
            if (triggerButton != null) triggerButton.Enabled = false;
            progressBar1.Maximum = imageFiles.Length;
            progressBar1.Value = 0;
            try
            {
                await Task.Run(() =>
                {
                    using (var pdfStream = new SKFileWStream(pdfOutputPath))
                    using (var document = SKDocument.CreatePdf(pdfStream))
                    {
                        for (int i = 0; i < imageFiles.Length; i++)
                        {
                            int currentIndex = i;
                            string imagePath = imageFiles[currentIndex];
                            using (var bitmap = SKBitmap.Decode(imagePath))
                            {
                                if (bitmap == null) continue;
                                double scale = selectedDpi / 72.0;
                                int targetWidth = (int)(bitmap.Width * scale);
                                int targetHeight = (int)(bitmap.Height * scale);
                                using (var canvas = document.BeginPage(targetWidth, targetHeight))
                                {
                                    using (SKBitmap scaledBitmap = new SKBitmap(targetWidth, targetHeight))
                                    {
                                        var samplingOptions = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear);
                                        bitmap.ScalePixels(scaledBitmap, samplingOptions);
                                        if (useCompression)
                                        {
                                            using (SKImage img = SKImage.FromBitmap(scaledBitmap))
                                            using (SKData compressedData = img.Encode(SKEncodedImageFormat.Webp, 75))
                                            using (SKBitmap webpBitmap = SKBitmap.Decode(compressedData))
                                            {
                                                canvas.DrawBitmap(webpBitmap ?? scaledBitmap, 0, 0);
                                            }
                                        }
                                        else
                                        {
                                            canvas.DrawBitmap(scaledBitmap, 0, 0);
                                        }
                                    }
                                    document.EndPage();
                                }
                            }
                            this.BeginInvoke((MethodInvoker)delegate {
                                progressBar1.Value = currentIndex + 1;
                            });
                        }
                        document.Close();
                    }
                });
                MessageBox.Show("Yüksek çözünürlüklü (" + selectedDpi + " DPI) PDF belgeniz başarıyla oluşturuldu!\n\nDosya Yolu: " + pdfOutputPath, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF oluşturulurken sistemsel hata meydana geldi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (triggerButton != null) triggerButton.Enabled = true;
            }
        }
        // ANA PDF DÖNÜŞTÜRÜCÜ VE VEKTÖREL RENDER MOTORU (YEREL PDF'LER İÇİN)
        private async void ProcessPdfSource(string filePath, byte[]? fileBytes)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog { Description = "PNG'lerin kaydedileceği klasörü seçin." })
            {
                if (fbd.ShowDialog() != DialogResult.OK) return;
                string outputFolder = fbd.SelectedPath;
                int targetDpi = (int)numericUpDown1.Value;
                try
                {
                    var library = DocLib.Instance;
                    bool isPathSource = !string.IsNullOrEmpty(filePath);
                    using (var infoReader = isPathSource ?
                    library.GetDocReader(filePath, new PageDimensions(1080, 1920)) :
                    library.GetDocReader(fileBytes!, new PageDimensions(1080, 1920)))
                    {
                        int pageCount = infoReader.GetPageCount();
                        progressBar1.Maximum = pageCount;
                        progressBar1.Value = 0;
                        await Task.Run(() =>
                        {
                            for (int i = 0; i < pageCount; i++)
                            {
                                int currentPageIndex = i;
                                using (var pageReader = infoReader.GetPageReader(currentPageIndex))
                                {
                                    int rawWidth = pageReader.GetPageWidth();
                                    int rawHeight = pageReader.GetPageHeight();
                                    double scale = targetDpi / 72.0;
                                    int targetWidth = (int)(rawWidth * scale);
                                    int targetHeight = (int)(rawHeight * scale);
                                    byte[] bgraBytes = pageReader.GetImage();
                                    string outPath = Path.Combine(outputFolder, "Sayfa_" + (currentPageIndex + 1) + ".png");
                                    var info = new SKImageInfo(rawWidth, rawHeight, SKColorType.Bgra8888, SKAlphaType.Premul);
                                    using (SKBitmap bitmap = new SKBitmap())
                                    {
                                        var gcHandle = GCHandle.Alloc(bgraBytes, GCHandleType.Pinned);
                                        bitmap.InstallPixels(info, gcHandle.AddrOfPinnedObject(), info.RowBytes, delegate { gcHandle.Free(); });
                                        using (SKBitmap scaledBitmap = new SKBitmap(targetWidth, targetHeight))
                                        {
                                            var samplingOptions = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear);
                                            bitmap.ScalePixels(scaledBitmap, samplingOptions);
                                            using (SKImage image = SKImage.FromBitmap(scaledBitmap))
                                            using (SKData data = image.Encode(SKEncodedImageFormat.Png, 100))
                                            using (FileStream fs = File.OpenWrite(outPath))
                                            {
                                                data.SaveTo(fs);
                                            }
                                        }
                                    }
                                }
                                this.BeginInvoke((MethodInvoker)delegate {
                                    progressBar1.Value = currentPageIndex + 1;
                                });
                            }
                        });
                    }
                    MessageBox.Show("Dönüştürme işlemi başarıyla tamamlandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dönüştürme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

