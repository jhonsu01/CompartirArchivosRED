using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using CompartirArchivosRED.Net;

namespace CompartirArchivosRED;

public partial class MainWindow : Window
{
    private readonly string _selfId;
    private readonly string _selfName = Environment.MachineName;
    private readonly DiscoveryService _discovery;
    private readonly TransferService _transfer;
    private readonly ObservableCollection<Peer> _peers = new();

    private readonly TextBlock _selfInfo;
    private readonly TextBlock _folderLabel;
    private readonly TextBlock _folderText;
    private readonly Button _changeFolderBtn;
    private readonly Border _pinBanner;
    private readonly TextBlock _pinBannerTitle;
    private readonly TextBlock _pinBannerSubtitle;
    private readonly TextBlock _pinBannerCode;
    private readonly TextBlock _peersHeader;
    private readonly ListBox _peersList;
    private readonly ProgressBar _progress;
    private readonly TextBox _logBox;
    private readonly Button _openFolderBtn;
    private readonly Button _sendBtn;
    private readonly ComboBox _langCombo;
    private IncomingInfo? _activeIncoming;
    private bool _updatingLangCombo;

    public MainWindow()
    {
        AvaloniaXamlLoader.Load(this);

        _selfInfo = this.FindControl<TextBlock>("SelfInfo")!;
        _folderLabel = this.FindControl<TextBlock>("FolderLabel")!;
        _folderText = this.FindControl<TextBlock>("FolderText")!;
        _changeFolderBtn = this.FindControl<Button>("ChangeFolderBtn")!;
        _pinBanner = this.FindControl<Border>("PinBanner")!;
        _pinBannerTitle = this.FindControl<TextBlock>("PinBannerTitle")!;
        _pinBannerSubtitle = this.FindControl<TextBlock>("PinBannerSubtitle")!;
        _pinBannerCode = this.FindControl<TextBlock>("PinBannerCode")!;
        _peersHeader = this.FindControl<TextBlock>("PeersHeader")!;
        _peersList = this.FindControl<ListBox>("PeersList")!;
        _progress = this.FindControl<ProgressBar>("Progress")!;
        _logBox = this.FindControl<TextBox>("LogBox")!;
        _openFolderBtn = this.FindControl<Button>("OpenFolderBtn")!;
        _sendBtn = this.FindControl<Button>("SendBtn")!;
        _langCombo = this.FindControl<ComboBox>("LangCombo")!;

        _selfId = LoadOrCreateId();
        _discovery = new DiscoveryService(_selfId, _selfName);
        _transfer = new TransferService(_selfName);

        _folderText.Text = _transfer.DownloadFolder;
        _peersList.ItemsSource = _peers;

        _updatingLangCombo = true;
        _langCombo.ItemsSource = I18n.Languages;
        _langCombo.SelectedItem = I18n.CurrentLanguage;
        _updatingLangCombo = false;

        ApplyTranslations();
        I18n.LanguageChanged += () => Dispatcher.UIThread.Post(ApplyTranslations);

        _discovery.PeersChanged += OnPeersChanged;
        _transfer.Log += AppendLog;
        _transfer.Progress += p => Dispatcher.UIThread.Post(() => _progress.Value = p);
        _transfer.IncomingStarted += OnIncomingStarted;
        _transfer.IncomingFinished += OnIncomingFinished;

        Opened += (_, _) =>
        {
            _transfer.StartServer();
            _discovery.Start();
            AppendLog(I18n.T("log_ready"));
        };
        Closed += (_, _) => { _discovery.Dispose(); _transfer.Dispose(); };
    }

    private void ApplyTranslations()
    {
        _selfInfo.Text = I18n.T("your_device", _selfName);
        _folderLabel.Text = I18n.T("download_folder");
        _changeFolderBtn.Content = I18n.T("change");
        _pinBannerSubtitle.Text = I18n.T("share_pin_prompt");
        _peersHeader.Text = I18n.T("devices_on_network");
        _openFolderBtn.Content = I18n.T("open_folder");
        _sendBtn.Content = I18n.T("send_files");
        ToolTip.SetTip(_langCombo, I18n.T("language_tooltip"));
        if (_activeIncoming != null)
        {
            _pinBannerTitle.Text = I18n.T("incoming_banner",
                _activeIncoming.SenderName,
                _activeIncoming.FileCount,
                TransferService.FormatSize(_activeIncoming.TotalSize));
        }
    }

    private void LangCombo_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_updatingLangCombo) return;
        if (_langCombo.SelectedItem is LanguageOption opt)
            I18n.SetLanguage(opt.Code);
    }

    private void PeersList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        => _sendBtn.IsEnabled = _peersList.SelectedItem != null;

    private void OnPeersChanged() => Dispatcher.UIThread.Post(() =>
    {
        var current = _discovery.Peers;
        var selectedId = (_peersList.SelectedItem as Peer)?.Id;
        _peers.Clear();
        foreach (var p in current) _peers.Add(p);
        if (selectedId != null)
        {
            var again = _peers.FirstOrDefault(p => p.Id == selectedId);
            if (again != null) _peersList.SelectedItem = again;
        }
    });

    private void OnIncomingStarted(IncomingInfo info) => Dispatcher.UIThread.Post(() =>
    {
        _activeIncoming = info;
        _pinBannerTitle.Text = I18n.T("incoming_banner",
            info.SenderName, info.FileCount, TransferService.FormatSize(info.TotalSize));
        _pinBannerCode.Text = info.Pin;
        _pinBanner.IsVisible = true;
    });

    private void OnIncomingFinished(bool ok) => Dispatcher.UIThread.Post(() =>
    {
        _activeIncoming = null;
        _pinBanner.IsVisible = false;
        AppendLog(I18n.T(ok ? "log_receive_done" : "log_receive_failed"));
    });

    private async void SendBtn_Click(object? sender, RoutedEventArgs e)
    {
        if (_peersList.SelectedItem is not Peer peer) return;

        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = I18n.T("select_files_title"),
            AllowMultiple = true
        });
        if (files == null || files.Count == 0) return;

        var paths = files
            .Select(f => f.TryGetLocalPath())
            .Where(p => !string.IsNullOrEmpty(p))
            .Select(p => p!)
            .ToList();
        if (paths.Count == 0) { AppendLog(I18n.T("log_cannot_read_selected")); return; }

        _sendBtn.IsEnabled = false;
        try
        {
            Func<Task<string?>> pinProvider = () =>
            {
                var tcs = new TaskCompletionSource<string?>();
                Dispatcher.UIThread.Post(async () =>
                {
                    try { tcs.SetResult(await AskPinAsync(peer.Name)); }
                    catch (Exception ex) { tcs.SetException(ex); }
                });
                return tcs.Task;
            };
            await Task.Run(() => _transfer.SendFilesAsync(peer, paths, pinProvider));
        }
        finally
        {
            _sendBtn.IsEnabled = _peersList.SelectedItem != null;
        }
    }

    private void ChangeFolderBtn_Click(object? sender, RoutedEventArgs e) => _ = ChangeFolderAsync();

    private async Task ChangeFolderAsync()
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = I18n.T("choose_folder_title"),
            AllowMultiple = false
        });
        var path = folders?.FirstOrDefault()?.TryGetLocalPath();
        if (!string.IsNullOrEmpty(path) && _transfer.ChangeDownloadFolder(path!))
            _folderText.Text = _transfer.DownloadFolder;
    }

    private void OpenFolderBtn_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "xdg-open",
                Arguments = _transfer.DownloadFolder,
                UseShellExecute = false
            });
        }
        catch (Exception ex) { AppendLog(I18n.T("log_folder_open_error", ex.Message)); }
    }

    /// <summary>Diálogo modal para introducir el PIN mostrado en el receptor.</summary>
    private async Task<string?> AskPinAsync(string peerName)
    {
        var input = new TextBox { FontSize = 22, MaxLength = 6 };
        string? result = null;

        var dlg = new Window
        {
            Title = I18n.T("pin_dialog_title"),
            Width = 380,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = new SolidColorBrush(Color.Parse("#121212"))
        };

        var ok = new Button { Content = I18n.T("accept"), IsDefault = true, MinWidth = 90 };
        var cancel = new Button { Content = I18n.T("cancel"), MinWidth = 90 };
        ok.Click += (_, _) => { result = input.Text; dlg.Close(); };
        cancel.Click += (_, _) => { result = null; dlg.Close(); };

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8
        };
        buttons.Children.Add(cancel);
        buttons.Children.Add(ok);

        var panel = new StackPanel { Margin = new Thickness(20), Spacing = 12 };
        panel.Children.Add(new TextBlock
        {
            Text = I18n.T("pin_dialog_message", peerName),
            Foreground = Brushes.White,
            TextWrapping = TextWrapping.Wrap
        });
        panel.Children.Add(input);
        panel.Children.Add(buttons);
        dlg.Content = panel;

        await dlg.ShowDialog(this);
        return result;
    }

    private void AppendLog(string line) => Dispatcher.UIThread.Post(() =>
    {
        _logBox.Text += $"[{DateTime.Now:HH:mm:ss}] {line}{Environment.NewLine}";
        _logBox.CaretIndex = _logBox.Text?.Length ?? 0;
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
