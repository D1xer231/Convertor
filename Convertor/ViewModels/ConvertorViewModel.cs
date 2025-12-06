using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows.Input;

namespace Convertor.ViewModels
{
    class ConvertorViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<string> FileFormats { get; } =
            new ObservableCollection<string> { "JPG", "PNG", "WebP", "GIF", "BMP" };

        private string _selectedFormat;
        public string SelectedFormat
        {
            get => _selectedFormat;
            set
            {
                _selectedFormat = value;
                OnPropertyChanged(nameof(SelectedFormat));
                ((RelayCommand)ConvertCommand).NotifyCanExecuteChanged();
            }
        }

        private string _inputFile;
        private string _convertedFile;

        public ICommand ChooseFileCommand { get; }
        public ICommand ConvertCommand { get; }
        public ICommand SaveFileCommand { get; }

        public ConvertorViewModel()
        {
            ConvertCommand = new RelayCommand(ConvertFile, () => !string.IsNullOrEmpty(_inputFile));
            SaveFileCommand = new RelayCommand(SaveFile, () => !string.IsNullOrEmpty(_convertedFile));
            ChooseFileCommand = new RelayCommand(ChooseFile);
        }

        private void ChooseFile()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.webp"
            };

            if (dialog.ShowDialog() == true)
            {
                _inputFile = dialog.FileName;
                ((RelayCommand)ConvertCommand).NotifyCanExecuteChanged();
            }
        }

        private void ConvertFile()
        {
            if (string.IsNullOrEmpty(_inputFile) || string.IsNullOrEmpty(SelectedFormat))
                return;

            using (var image = Image.Load(_inputFile))
            {
                string ext = SelectedFormat.ToLower();
                string tempPath = Path.Combine(Path.GetTempPath(), $"img_{Guid.NewGuid()}.{ext}");

                _convertedFile = tempPath;

                switch (ext)
                {
                    case "jpg":
                        image.Save(tempPath, new JpegEncoder { Quality = 90 });
                        break;

                    case "png":
                        image.Save(tempPath, new PngEncoder());
                        break;

                    case "webp":
                        image.Save(tempPath, new WebpEncoder());
                        break;

                    case "bmp":
                        image.Save(tempPath, new BmpEncoder());
                        break;

                    case "gif":
                        image.Save(tempPath, new GifEncoder());
                        break;
                }
            }

            ((RelayCommand)SaveFileCommand).NotifyCanExecuteChanged();
        }

        private void SaveFile()
        {
            if (string.IsNullOrEmpty(_convertedFile)) return;

            var dialog = new SaveFileDialog
            {
                Filter = $"{SelectedFormat} files|*.{SelectedFormat.ToLower()}",
                FileName = $"converted.{SelectedFormat.ToLower()}"
            };

            if (dialog.ShowDialog() == true)
            {
                File.Copy(_convertedFile, dialog.FileName, true);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
           PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
