using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CompartirArchivosRED.Net;
using Microsoft.Win32;

namespace CompartirArchivosRED;

public partial class MainWindow : Window
{
    private readonly string _selfId;
    private readonly string _selfName = Environment.MachineName;
    private readonly DiscoveryService _discovery;
    private readonly TransferService _transfer;
    private readonly ObservableCollection<Peer> _peers = new();
    private IncomingInfo? _activeIncoming;

    public MainWindow()
    {
        InitializeComponent();

        _selfId = LoadOrCreateId();
        _discovery = new DiscoveryService(_selfId, _selfName);
        _transfer = new TransferService(_selfName);

        FolderText.Text = _transfer.DownloadFolder;
        PeersList.ItemsSource = _peers;
        PeersList.SelectionChanged += (_, _) => SendBtn.IsEnabled = PeersList.SelectedItem != null;

        ApplyTranslations();
        I18n.LanguageChanged += () => Dispatcher.Invoke(ApplyTranslations);

        _discovery.PeersChanged += OnPeersChanged;
        _transfer.Log += AppendLog;
        _transfer.Progress += p => Dispatcher.Invoke(() => Progress.Value = p);
        _transfer.IncomingStarted += OnIncomingStarted;
        _transfer.IncomingFinished += OnIncomingFinished;

        Loaded += (_, _) =>
        {
            _transfer.StartServer();
            _discovery.Start();
            AppendLog(I18n.T("log_ready"));
        };
        Closed += (_, _) => { _discovery.Dispose(); _transfer.Dispose(); };
    }

    private void ApplyTranslations()
    {
        SelfInfo.Text = I18n.T("your_device", _selfName);
        FolderLabel.Text = I18n.T("download_folder");
        ChangeFolderBtn.Content = I18n.T("change");
        PinBannerSubtitle.Text = I18n.T("share_pin_prompt");
        PeersHeader.Text = I18n.T("devices_on_network");
        OpenFolderBtn.Content = I18n.T("open_folder");
        SendBtn.Content = I18n.T("send_files");
        LangBtn.Content = $"🌐 {I18n.CurrentLanguage.NativeName} ▾";
        LangBtn.ToolTip = I18n.T("language_tooltip");
        if (_activeIncoming != null)
        {
            PinBannerTitle.Text = I18n.T("incoming_banner",
                _activeIncoming.SenderName,
                _activeIncoming.FileCount,
                TransferService.FormatSize(_activeIncoming.TotalSize));
        }
    }

    private void LangBtn_Click(object sender, RoutedEventArgs e)
    {
        var menu = new ContextMenu
        {
            Background = (Brush)FindResource("SurfaceBrush"),
            Foreground = (Brush)FindResource("TextBrush"),
            BorderBrush = (Brush)FindResource("SurfaceAltBrush")
        };
        foreach (var lang in I18n.Languages)
        {
            var isCurrent = lang.Code == I18n.CurrentCode;
            var item = new MenuItem
            {
                Header = isCurrent ? $"✓  {lang.NativeName}" : $"     {lang.NativeName}",
                Background = (Brush)FindResource("SurfaceBrush"),
                Foreground = isCurrent ? (Brush)FindResource("AccentBrush") : (Brush)FindResource("TextBrush"),
                FontWeight = isCurrent ? FontWeights.SemiBold : FontWeights.Normal
            };
            var code = lang.Code;
            item.Click += (_, _) => I18n.SetLanguage(code);
            menu.Items.Add(item);
        }
        menu.PlacementTarget = LangBtn;
        menu.IsOpen = true;
    }

    private void OnPeersChanged() => Dispatcher.Invoke(() =>
    {
        var current = _discovery.Peers;
        var selectedId = (PeersList.SelectedItem as Peer)?.Id;
        _peers.Clear();
        foreach (var p in current) _peers.Add(p);
        if (selectedId != null)
        {
            var again = _peers.FirstOrDefault(p => p.Id == selectedId);
            if (again != null) PeersList.SelectedItem = again;
        }
    });

    private void OnIncomingStarted(IncomingInfo info) => Dispatcher.Invoke(() =>
    {
        _activeIncoming = info;
        PinBannerTitle.Text = I18n.T("incoming_banner",
            info.SenderName, info.FileCount, TransferService.FormatSize(info.TotalSize));
        PinBannerCode.Text = info.Pin;
        PinBanner.Visibility = Visibility.Visible;
    });

    private void OnIncomingFinished(bool ok) => Dispatcher.Invoke(() =>
    {
        _activeIncoming = null;
        PinBanner.Visibility = Visibility.Collapsed;
        AppendLog(I18n.T(ok ? "log_receive_done" : "log_receive_failed"));
    });

    private async void SendBtn_Click(object sender, RoutedEventArgs e)
    {
        if (PeersList.SelectedItem is not Peer peer) return;

        var dlg = new OpenFileDialog { Multiselect = true, Title = I18n.T("select_files_title") };
        if (dlg.ShowDialog() != true) return;
        var files = dlg.FileNames;

        SendBtn.IsEnabled = false;
        try
        {
            Func<Task<string?>> pinProvider = () => Dispatcher.InvokeAsync(() => AskPin(peer.Name)).Task;
            await Task.Run(() => _transfer.SendFilesAsync(peer, files, pinProvider));
        }
        finally
        {
            SendBtn.IsEnabled = PeersList.SelectedItem != null;
        }
    }

    private void OpenFolderBtn_Click(object sender, RoutedEventArgs e)
    {
        try { Process.Start(new ProcessStartInfo(_transfer.DownloadFolder) { UseShellExecute = true }); }
        catch (Exception ex) { AppendLog(I18n.T("log_folder_open_error", ex.Message)); }
    }

    private void ChangeFolderBtn_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFolderDialog
        {
            Title = I18n.T("choose_folder_title"),
            InitialDirectory = _transfer.DownloadFolder
        };
        if (dlg.ShowDialog() == true && _transfer.ChangeDownloadFolder(dlg.FolderName))
            FolderText.Text = _transfer.DownloadFolder;
    }

    /// <summary>Diálogo modal para introducir el PIN mostrado en el receptor.</summary>
    private string? AskPin(string peerName)
    {
        var win = new Window
        {
            Title = I18n.T("pin_dialog_title"),
            Width = 400,
            SizeToContent = SizeToContent.Height,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Owner = this,
            Background = (Brush)FindResource("BgBrush")
        };

        var stack = new StackPanel { Margin = new Thickness(20) };
        stack.Children.Add(new TextBlock
        {
            Text = I18n.T("pin_dialog_message", peerName),
            Foreground = (Brush)FindResource("TextBrush"),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 12)
        });

        var input = new TextBox
        {
            FontSize = 22,
            FontFamily = new FontFamily("Consolas"),
            MaxLength = 6,
            Padding = new Thickness(8),
            Background = (Brush)FindResource("SurfaceBrush"),
            Foreground = (Brush)FindResource("TextBrush"),
            BorderThickness = new Thickness(0)
        };
        stack.Children.Add(input);

        string? result = null;
        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 16, 0, 0)
        };
        var cancel = new Button { Content = I18n.T("cancel"), Margin = new Thickness(0, 0, 10, 0), MinWidth = 90 };
        var ok = new Button { Content = I18n.T("accept"), MinWidth = 90, IsDefault = true };
        cancel.Background = (Brush)FindResource("SurfaceAltBrush");
        cancel.Foreground = (Brush)FindResource("TextBrush");
        cancel.Click += (_, _) => { win.DialogResult = false; };
        ok.Click += (_, _) => { result = input.Text; win.DialogResult = true; };
        buttons.Children.Add(cancel);
        buttons.Children.Add(ok);
        stack.Children.Add(buttons);

        win.Content = stack;
        input.Focus();
        return win.ShowDialog() == true ? result : null;
    }

    private void AppendLog(string line) => Dispatcher.Invoke(() =>
    {
        LogBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {line}{Environment.NewLine}");
        LogBox.ScrollToEnd();
    });

    private static string LoadOrCreateId()
    {
        try
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "CompartirArchivosRED");
            Directory.CreateDirectory(dir);
            string file = Path.Combine(dir, "device-id.txt");
            if (File.Exists(file))
            {
                string existing = File.ReadAllText(file).Trim();
                if (!string.IsNullOrWhiteSpace(existing)) return existing;
            }
            string id = Guid.NewGuid().ToString("N");
            File.WriteAllText(file, id);
            return id;
        }
        catch
        {
            return Guid.NewGuid().ToString("N");
        }
    }
}
