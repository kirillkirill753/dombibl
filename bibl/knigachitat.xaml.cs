using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Drawing;
using System.Drawing.Imaging;
using PdfiumViewer;

namespace bibl
{
    public partial class knigachitat : Window
    {
        private string pdfFilePath;
        private int currentPage = 0;
        private int pageCount = 0;
        private PdfDocument pdfDocument;
        private double currentZoom = 1.0;

        public knigachitat(string pdfPath)
        {
            InitializeComponent();
            this.pdfFilePath = pdfPath;
            Loaded += (s, e) => LoadPdf();
        }

        private void LoadPdf()
        {
            try
            {
                if (string.IsNullOrEmpty(pdfFilePath) || !File.Exists(pdfFilePath))
                {
                    MessageBox.Show("PDF файл не найден");
                    Close();
                    return;
                }

                pdfDocument = PdfDocument.Load(pdfFilePath);
                pageCount = pdfDocument.PageCount;

                RenderPage(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки PDF: {ex.Message}");
                Close();
            }
        }

        private void RenderPage(int page)
        {
            if (page < 0 || page >= pageCount)
                return;

            currentPage = page;
            pageInfo.Text = $"{currentPage + 1} / {pageCount}";
            zoomInfo.Text = $"{currentZoom * 100:0}%";

            try
            {
                var pageSize = pdfDocument.PageSizes[currentPage];
                double aspectRatio = pageSize.Width / pageSize.Height;

                int renderWidth = (int)(pageSize.Width * currentZoom);
                int renderHeight = (int)(pageSize.Height * currentZoom);

                using (var image = pdfDocument.Render(
                    currentPage,
                    renderWidth,
                    renderHeight,
                    96, 96, false))
                {
                    pdfImage.Source = ConvertImageToBitmapSource(image);
                    pdfImage.Width = renderWidth;
                    pdfImage.Height = renderHeight;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отображения страницы: {ex.Message}");
            }
        }

        private BitmapSource ConvertImageToBitmapSource(Image image)
        {
            using (var memory = new MemoryStream())
            {
                image.Save(memory, ImageFormat.Bmp);
                memory.Position = 0;
                var bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memory;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();
                bitmapImage.Freeze();
                return bitmapImage;
            }
        }

        private void PrevPage_Click(object sender, RoutedEventArgs e)
        {
            if (currentPage > 0)
                RenderPage(currentPage - 1);
        }

        private void NextPage_Click(object sender, RoutedEventArgs e)
        {
            if (currentPage < pageCount - 1)
                RenderPage(currentPage + 1);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Left)
                PrevPage_Click(sender, e);
            else if (e.Key == Key.Right)
                NextPage_Click(sender, e);
            else if (e.Key == Key.Escape)
                Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void OpenWithExternalViewer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (File.Exists(pdfFilePath))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = pdfFilePath,
                        UseShellExecute = true
                    });
                }
                else
                {
                    MessageBox.Show("PDF файл не найден");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия PDF: {ex.Message}");
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            pdfDocument?.Dispose();
        }

        private void ZoomIn_Click(object sender, RoutedEventArgs e)
        {
            currentZoom *= 1.2;
            RenderPage(currentPage);
        }

        private void ZoomOut_Click(object sender, RoutedEventArgs e)
        {
            currentZoom /= 1.2;
            if (currentZoom < 0.1)
                currentZoom = 0.1;
            RenderPage(currentPage);
        }

        private void FitToWidth_Click(object sender, RoutedEventArgs e)
        {
            pdfImage.Stretch = Stretch.Uniform;
            currentZoom = 1.0;
            RenderPage(currentPage);
        }

        private void ActualSize_Click(object sender, RoutedEventArgs e)
        {
            pdfImage.Stretch = Stretch.None;
            currentZoom = 1.0;
            RenderPage(currentPage);
        }
    }
}