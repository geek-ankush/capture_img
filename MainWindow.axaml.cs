using Avalonia.Controls;
using LibVLCSharp.Shared;
using LibVLCSharp.Avalonia;
using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace capture_img;

public partial class MainWindow : Window
{
    private LibVLC? _libVLC;
    private MediaPlayer? _mediaPlayer;
    private string _gateEntry;
    private string _rtspUrl;
    private const string ApiUrl = "https://your-cpi-api-endpoint.com/upload"; // Replace with actual CPI API URL

    public MainWindow(string gateEntry, string rtspUrl)
    {
        _gateEntry = gateEntry;
        _rtspUrl = rtspUrl;
        InitializeComponent();
        SetupVLC();
    }

    private void SetupVLC()
    {
        Core.Initialize();
        _libVLC = new LibVLC();
        _mediaPlayer = new MediaPlayer(_libVLC);

        var videoView = this.FindControl<VideoView>("VideoView");
        if (videoView != null)
        {
            videoView.MediaPlayer = _mediaPlayer;
            var media = new Media(_libVLC, _rtspUrl, FromType.FromLocation);
            _mediaPlayer.Media = media;
            _mediaPlayer.Play();
        }
    }

    private async void OnCaptureClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_mediaPlayer != null)
        {
            string tempPath = Path.GetTempFileName() + ".png";
            bool success = _mediaPlayer.TakeSnapshot(0, tempPath, 0, 0);
            if (success)
            {
                byte[] imageBytes = File.ReadAllBytes(tempPath);
                string base64Image = Convert.ToBase64String(imageBytes);
                await SendToApi(_gateEntry, base64Image);
                File.Delete(tempPath);
            }
        }
    }

    private async Task SendToApi(string gateEntry, string base64Image)
    {
        using var client = new HttpClient();
        var json = $"{{\"gateEntry\":\"{gateEntry}\",\"image\":\"{base64Image}\"}}";
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await client.PostAsync(ApiUrl, content);
        if (response.IsSuccessStatusCode)
        {
            // Handle success
            Console.WriteLine("Image sent successfully");
        }
        else
        {
            // Handle error
            Console.WriteLine("Failed to send image");
        }
    }
}