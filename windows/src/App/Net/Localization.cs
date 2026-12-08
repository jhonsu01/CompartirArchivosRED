using System.Globalization;
using System.IO;

namespace CompartirArchivosRED.Net;

public sealed record LanguageOption(string Code, string NativeName)
{
    public override string ToString() => NativeName;
}

/// <summary>
/// Localización compartida entre Windows (WPF) y Linux (Avalonia) en 9 idiomas:
/// English, Español, Português, Français, Deutsch, Русский, 简体中文, 日本語, 한국어.
/// </summary>
public static class I18n
{
    public static readonly IReadOnlyList<LanguageOption> Languages = new[]
    {
        new LanguageOption("en", "English"),
        new LanguageOption("es", "Español"),
        new LanguageOption("pt", "Português"),
        new LanguageOption("fr", "Français"),
        new LanguageOption("de", "Deutsch"),
        new LanguageOption("ru", "Русский"),
        new LanguageOption("zh", "简体中文"),
        new LanguageOption("ja", "日本語"),
        new LanguageOption("ko", "한국어"),
    };

    private static string _currentCode = "en";

    static I18n()
    {
        _currentCode = LoadInitialLanguage();
    }

    public static string CurrentCode => _currentCode;

    public static LanguageOption CurrentLanguage =>
        Languages.FirstOrDefault(l => l.Code == _currentCode) ?? Languages[0];

    public static event Action? LanguageChanged;

    private static string SettingsFile => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "CompartirArchivosRED", "language.txt");

    private static string LoadInitialLanguage()
    {
        try
        {
            if (File.Exists(SettingsFile))
            {
                var saved = File.ReadAllText(SettingsFile).Trim().ToLowerInvariant();
                if (Strings.ContainsKey(saved)) return saved;
            }
        }
        catch { }

        var sys = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
        return Strings.ContainsKey(sys) ? sys : "en";
    }

    public static void SetLanguage(string code)
    {
        var norm = (code ?? "").Trim().ToLowerInvariant();
        if (!Strings.ContainsKey(norm) || norm == _currentCode) return;

        _currentCode = norm;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile)!);
            File.WriteAllText(SettingsFile, norm);
        }
        catch { }

        LanguageChanged?.Invoke();
    }

    public static string T(string key, params object[] args)
    {
        if (!Strings.TryGetValue(_currentCode, out var map) || !map.TryGetValue(key, out var val))
        {
            if (!Strings["en"].TryGetValue(key, out val)) return key;
        }
        return args.Length == 0 ? val : string.Format(CultureInfo.InvariantCulture, val, args);
    }

    private static readonly Dictionary<string, Dictionary<string, string>> Strings = new()
    {
        ["en"] = new()
        {
            ["your_device"] = "Your device: {0}",
            ["download_folder"] = "Download folder",
            ["change"] = "Change…",
            ["share_pin_prompt"] = "Share this PIN with the sender:",
            ["devices_on_network"] = "Devices on your network",
            ["open_folder"] = "Open folder",
            ["send_files"] = "Send files",
            ["incoming_banner"] = "«{0}» wants to send you {1} file(s) ({2}).",
            ["select_files_title"] = "Select files to send",
            ["choose_folder_title"] = "Choose download folder",
            ["pin_dialog_title"] = "Pairing PIN",
            ["pin_dialog_message"] = "Enter the 6-digit PIN shown on «{0}»:",
            ["cancel"] = "Cancel",
            ["accept"] = "OK",
            ["log_ready"] = "Ready. Searching for devices on the network…",
            ["log_receive_done"] = "Reception completed successfully.",
            ["log_receive_failed"] = "Reception cancelled or failed.",
            ["log_folder_open_error"] = "Could not open folder: {0}",
            ["log_cannot_read_selected"] = "Could not read the selected files.",
            ["log_download_folder"] = "Download folder: {0}",
            ["log_folder_change_error"] = "Could not change folder: {0}",
            ["log_incoming_offer"] = "Request from «{0}» ({1} file(s)). PIN: {2}",
            ["log_pin_expired"] = "PIN expired.",
            ["log_pin_incorrect"] = "Incorrect PIN.",
            ["log_received_file"] = "Received: {0} ({1})",
            ["log_receive_error"] = "Receive error: {0}",
            ["log_no_valid_files"] = "No valid files to send.",
            ["log_no_pin_requested"] = "Receiver did not request a PIN.",
            ["log_send_cancelled"] = "Send cancelled.",
            ["log_rejected"] = "Rejected by receiver: {0}",
            ["reason_unknown"] = "unknown",
            ["log_sent_file"] = "Sent: {0} ({1})",
            ["log_transfer_complete"] = "Transfer completed.",
            ["log_send_error"] = "Send error: {0}",
            ["language_tooltip"] = "Language",
        },
        ["es"] = new()
        {
            ["your_device"] = "Tu dispositivo: {0}",
            ["download_folder"] = "Carpeta de descargas",
            ["change"] = "Cambiar…",
            ["share_pin_prompt"] = "Comparte este PIN con quien te envía:",
            ["devices_on_network"] = "Dispositivos en tu red",
            ["open_folder"] = "Abrir carpeta",
            ["send_files"] = "Enviar archivos",
            ["incoming_banner"] = "«{0}» quiere enviarte {1} archivo(s) ({2}).",
            ["select_files_title"] = "Selecciona archivos a enviar",
            ["choose_folder_title"] = "Elige la carpeta de descargas",
            ["pin_dialog_title"] = "PIN de emparejamiento",
            ["pin_dialog_message"] = "Introduce el PIN de 6 dígitos que aparece en «{0}»:",
            ["cancel"] = "Cancelar",
            ["accept"] = "Aceptar",
            ["log_ready"] = "Listo. Buscando dispositivos en la red…",
            ["log_receive_done"] = "Recepción finalizada correctamente.",
            ["log_receive_failed"] = "Recepción cancelada o fallida.",
            ["log_folder_open_error"] = "No se pudo abrir la carpeta: {0}",
            ["log_cannot_read_selected"] = "No se pudieron leer los archivos seleccionados.",
            ["log_download_folder"] = "Carpeta de descargas: {0}",
            ["log_folder_change_error"] = "No se pudo cambiar la carpeta: {0}",
            ["log_incoming_offer"] = "Solicitud de «{0}» ({1} archivo/s). PIN: {2}",
            ["log_pin_expired"] = "PIN expirado.",
            ["log_pin_incorrect"] = "PIN incorrecto.",
            ["log_received_file"] = "Recibido: {0} ({1})",
            ["log_receive_error"] = "Error en recepción: {0}",
            ["log_no_valid_files"] = "No hay archivos válidos que enviar.",
            ["log_no_pin_requested"] = "El receptor no solicitó PIN.",
            ["log_send_cancelled"] = "Envío cancelado.",
            ["log_rejected"] = "Rechazado por el receptor: {0}",
            ["reason_unknown"] = "desconocido",
            ["log_sent_file"] = "Enviado: {0} ({1})",
            ["log_transfer_complete"] = "Transferencia completada.",
            ["log_send_error"] = "Error en envío: {0}",
            ["language_tooltip"] = "Idioma",
        },
        ["pt"] = new()
        {
            ["your_device"] = "Seu dispositivo: {0}",
            ["download_folder"] = "Pasta de downloads",
            ["change"] = "Alterar…",
            ["share_pin_prompt"] = "Compartilhe este PIN com o remetente:",
            ["devices_on_network"] = "Dispositivos na sua rede",
            ["open_folder"] = "Abrir pasta",
            ["send_files"] = "Enviar arquivos",
            ["incoming_banner"] = "«{0}» quer enviar {1} arquivo(s) ({2}).",
            ["select_files_title"] = "Selecione os arquivos para enviar",
            ["choose_folder_title"] = "Escolha a pasta de downloads",
            ["pin_dialog_title"] = "PIN de pareamento",
            ["pin_dialog_message"] = "Digite o PIN de 6 dígitos exibido em «{0}»:",
            ["cancel"] = "Cancelar",
            ["accept"] = "OK",
            ["log_ready"] = "Pronto. Procurando dispositivos na rede…",
            ["log_receive_done"] = "Recebimento concluído com sucesso.",
            ["log_receive_failed"] = "Recebimento cancelado ou falhou.",
            ["log_folder_open_error"] = "Não foi possível abrir a pasta: {0}",
            ["log_cannot_read_selected"] = "Não foi possível ler os arquivos selecionados.",
            ["log_download_folder"] = "Pasta de downloads: {0}",
            ["log_folder_change_error"] = "Não foi possível alterar a pasta: {0}",
            ["log_incoming_offer"] = "Solicitação de «{0}» ({1} arquivo(s)). PIN: {2}",
            ["log_pin_expired"] = "PIN expirado.",
            ["log_pin_incorrect"] = "PIN incorreto.",
            ["log_received_file"] = "Recebido: {0} ({1})",
            ["log_receive_error"] = "Erro no recebimento: {0}",
            ["log_no_valid_files"] = "Nenhum arquivo válido para enviar.",
            ["log_no_pin_requested"] = "O destinatário não solicitou PIN.",
            ["log_send_cancelled"] = "Envio cancelado.",
            ["log_rejected"] = "Rejeitado pelo destinatário: {0}",
            ["reason_unknown"] = "desconhecido",
            ["log_sent_file"] = "Enviado: {0} ({1})",
            ["log_transfer_complete"] = "Transferência concluída.",
            ["log_send_error"] = "Erro no envio: {0}",
            ["language_tooltip"] = "Idioma",
        },
        ["fr"] = new()
        {
            ["your_device"] = "Votre appareil : {0}",
            ["download_folder"] = "Dossier de téléchargement",
            ["change"] = "Modifier…",
            ["share_pin_prompt"] = "Partagez ce code PIN avec l'expéditeur :",
            ["devices_on_network"] = "Appareils sur votre réseau",
            ["open_folder"] = "Ouvrir le dossier",
            ["send_files"] = "Envoyer des fichiers",
            ["incoming_banner"] = "« {0} » souhaite vous envoyer {1} fichier(s) ({2}).",
            ["select_files_title"] = "Sélectionner les fichiers à envoyer",
            ["choose_folder_title"] = "Choisir le dossier de téléchargement",
            ["pin_dialog_title"] = "Code PIN d'appairage",
            ["pin_dialog_message"] = "Saisissez le code PIN à 6 chiffres affiché sur « {0} » :",
            ["cancel"] = "Annuler",
            ["accept"] = "Valider",
            ["log_ready"] = "Prêt. Recherche d'appareils sur le réseau…",
            ["log_receive_done"] = "Réception terminée avec succès.",
            ["log_receive_failed"] = "Réception annulée ou échouée.",
            ["log_folder_open_error"] = "Impossible d'ouvrir le dossier : {0}",
            ["log_cannot_read_selected"] = "Impossible de lire les fichiers sélectionnés.",
            ["log_download_folder"] = "Dossier de téléchargement : {0}",
            ["log_folder_change_error"] = "Impossible de changer le dossier : {0}",
            ["log_incoming_offer"] = "Demande de « {0} » ({1} fichier(s)). PIN : {2}",
            ["log_pin_expired"] = "Code PIN expiré.",
            ["log_pin_incorrect"] = "Code PIN incorrect.",
            ["log_received_file"] = "Reçu : {0} ({1})",
            ["log_receive_error"] = "Erreur de réception : {0}",
            ["log_no_valid_files"] = "Aucun fichier valide à envoyer.",
            ["log_no_pin_requested"] = "Le destinataire n'a pas demandé de code PIN.",
            ["log_send_cancelled"] = "Envoi annulé.",
            ["log_rejected"] = "Refusé par le destinataire : {0}",
            ["reason_unknown"] = "inconnu",
            ["log_sent_file"] = "Envoyé : {0} ({1})",
            ["log_transfer_complete"] = "Transfert terminé.",
            ["log_send_error"] = "Erreur d'envoi : {0}",
            ["language_tooltip"] = "Langue",
        },
        ["de"] = new()
        {
            ["your_device"] = "Ihr Gerät: {0}",
            ["download_folder"] = "Download-Ordner",
            ["change"] = "Ändern…",
            ["share_pin_prompt"] = "Teilen Sie diese PIN mit dem Absender:",
            ["devices_on_network"] = "Geräte in Ihrem Netzwerk",
            ["open_folder"] = "Ordner öffnen",
            ["send_files"] = "Dateien senden",
            ["incoming_banner"] = "„{0}“ möchte Ihnen {1} Datei(en) ({2}) senden.",
            ["select_files_title"] = "Dateien zum Senden auswählen",
            ["choose_folder_title"] = "Download-Ordner wählen",
            ["pin_dialog_title"] = "Kopplungs-PIN",
            ["pin_dialog_message"] = "Geben Sie die 6-stellige PIN ein, die auf „{0}“ angezeigt wird:",
            ["cancel"] = "Abbrechen",
            ["accept"] = "OK",
            ["log_ready"] = "Bereit. Suche nach Geräten im Netzwerk…",
            ["log_receive_done"] = "Empfang erfolgreich abgeschlossen.",
            ["log_receive_failed"] = "Empfang abgebrochen oder fehlgeschlagen.",
            ["log_folder_open_error"] = "Ordner konnte nicht geöffnet werden: {0}",
            ["log_cannot_read_selected"] = "Ausgewählte Dateien konnten nicht gelesen werden.",
            ["log_download_folder"] = "Download-Ordner: {0}",
            ["log_folder_change_error"] = "Ordner konnte nicht geändert werden: {0}",
            ["log_incoming_offer"] = "Anfrage von „{0}“ ({1} Datei(en)). PIN: {2}",
            ["log_pin_expired"] = "PIN abgelaufen.",
            ["log_pin_incorrect"] = "Falsche PIN.",
            ["log_received_file"] = "Empfangen: {0} ({1})",
            ["log_receive_error"] = "Empfangsfehler: {0}",
            ["log_no_valid_files"] = "Keine gültigen Dateien zum Senden.",
            ["log_no_pin_requested"] = "Der Empfänger hat keine PIN angefordert.",
            ["log_send_cancelled"] = "Senden abgebrochen.",
            ["log_rejected"] = "Vom Empfänger abgelehnt: {0}",
            ["reason_unknown"] = "unbekannt",
            ["log_sent_file"] = "Gesendet: {0} ({1})",
            ["log_transfer_complete"] = "Übertragung abgeschlossen.",
            ["log_send_error"] = "Sendefehler: {0}",
            ["language_tooltip"] = "Sprache",
        },
        ["ru"] = new()
        {
            ["your_device"] = "Ваше устройство: {0}",
            ["download_folder"] = "Папка загрузок",
            ["change"] = "Изменить…",
            ["share_pin_prompt"] = "Сообщите этот PIN отправителю:",
            ["devices_on_network"] = "Устройства в вашей сети",
            ["open_folder"] = "Открыть папку",
            ["send_files"] = "Отправить файлы",
            ["incoming_banner"] = "«{0}» хочет отправить вам {1} файл(ов) ({2}).",
            ["select_files_title"] = "Выберите файлы для отправки",
            ["choose_folder_title"] = "Выберите папку загрузок",
            ["pin_dialog_title"] = "PIN-код сопряжения",
            ["pin_dialog_message"] = "Введите 6-значный PIN-код, отображаемый на «{0}»:",
            ["cancel"] = "Отмена",
            ["accept"] = "ОК",
            ["log_ready"] = "Готово. Поиск устройств в сети…",
            ["log_receive_done"] = "Получение успешно завершено.",
            ["log_receive_failed"] = "Получение отменено или не удалось.",
            ["log_folder_open_error"] = "Не удалось открыть папку: {0}",
            ["log_cannot_read_selected"] = "Не удалось прочитать выбранные файлы.",
            ["log_download_folder"] = "Папка загрузок: {0}",
            ["log_folder_change_error"] = "Не удалось изменить папку: {0}",
            ["log_incoming_offer"] = "Запрос от «{0}» ({1} файл(ов)). PIN: {2}",
            ["log_pin_expired"] = "Срок действия PIN истёк.",
            ["log_pin_incorrect"] = "Неверный PIN.",
            ["log_received_file"] = "Получено: {0} ({1})",
            ["log_receive_error"] = "Ошибка получения: {0}",
            ["log_no_valid_files"] = "Нет подходящих файлов для отправки.",
            ["log_no_pin_requested"] = "Получатель не запросил PIN.",
            ["log_send_cancelled"] = "Отправка отменена.",
            ["log_rejected"] = "Отклонено получателем: {0}",
            ["reason_unknown"] = "неизвестно",
            ["log_sent_file"] = "Отправлено: {0} ({1})",
            ["log_transfer_complete"] = "Передача завершена.",
            ["log_send_error"] = "Ошибка отправки: {0}",
            ["language_tooltip"] = "Язык",
        },
        ["zh"] = new()
        {
            ["your_device"] = "您的设备：{0}",
            ["download_folder"] = "下载文件夹",
            ["change"] = "更改…",
            ["share_pin_prompt"] = "将此 PIN 码告诉发送方：",
            ["devices_on_network"] = "网络中的设备",
            ["open_folder"] = "打开文件夹",
            ["send_files"] = "发送文件",
            ["incoming_banner"] = "“{0}”想要向您发送 {1} 个文件（{2}）。",
            ["select_files_title"] = "选择要发送的文件",
            ["choose_folder_title"] = "选择下载文件夹",
            ["pin_dialog_title"] = "配对 PIN 码",
            ["pin_dialog_message"] = "请输入“{0}”上显示的 6 位 PIN 码：",
            ["cancel"] = "取消",
            ["accept"] = "确定",
            ["log_ready"] = "就绪。正在搜索网络中的设备…",
            ["log_receive_done"] = "接收成功完成。",
            ["log_receive_failed"] = "接收已取消或失败。",
            ["log_folder_open_error"] = "无法打开文件夹：{0}",
            ["log_cannot_read_selected"] = "无法读取所选文件。",
            ["log_download_folder"] = "下载文件夹：{0}",
            ["log_folder_change_error"] = "无法更改文件夹：{0}",
            ["log_incoming_offer"] = "来自“{0}”的请求（{1} 个文件）。PIN：{2}",
            ["log_pin_expired"] = "PIN 码已过期。",
            ["log_pin_incorrect"] = "PIN 码错误。",
            ["log_received_file"] = "已接收：{0}（{1}）",
            ["log_receive_error"] = "接收错误：{0}",
            ["log_no_valid_files"] = "没有可发送的有效文件。",
            ["log_no_pin_requested"] = "接收方未请求 PIN 码。",
            ["log_send_cancelled"] = "已取消发送。",
            ["log_rejected"] = "被接收方拒绝：{0}",
            ["reason_unknown"] = "未知",
            ["log_sent_file"] = "已发送：{0}（{1}）",
            ["log_transfer_complete"] = "传输完成。",
            ["log_send_error"] = "发送错误：{0}",
            ["language_tooltip"] = "语言",
        },
        ["ja"] = new()
        {
            ["your_device"] = "このデバイス：{0}",
            ["download_folder"] = "ダウンロードフォルダー",
            ["change"] = "変更…",
            ["share_pin_prompt"] = "この PIN を送信者に伝えてください：",
            ["devices_on_network"] = "ネットワーク上のデバイス",
            ["open_folder"] = "フォルダーを開く",
            ["send_files"] = "ファイルを送信",
            ["incoming_banner"] = "「{0}」が {1} 件のファイル（{2}）を送信しようとしています。",
            ["select_files_title"] = "送信するファイルを選択",
            ["choose_folder_title"] = "ダウンロードフォルダーを選択",
            ["pin_dialog_title"] = "ペアリング PIN",
            ["pin_dialog_message"] = "「{0}」に表示されている 6 桁の PIN を入力してください：",
            ["cancel"] = "キャンセル",
            ["accept"] = "OK",
            ["log_ready"] = "準備完了。ネットワーク上のデバイスを検索中…",
            ["log_receive_done"] = "受信が正常に完了しました。",
            ["log_receive_failed"] = "受信がキャンセルまたは失敗しました。",
            ["log_folder_open_error"] = "フォルダーを開けませんでした：{0}",
            ["log_cannot_read_selected"] = "選択したファイルを読み込めませんでした。",
            ["log_download_folder"] = "ダウンロードフォルダー：{0}",
            ["log_folder_change_error"] = "フォルダーを変更できませんでした：{0}",
            ["log_incoming_offer"] = "「{0}」からのリクエスト（{1} 件）。PIN：{2}",
            ["log_pin_expired"] = "PIN の有効期限が切れました。",
            ["log_pin_incorrect"] = "PIN が正しくありません。",
            ["log_received_file"] = "受信済み：{0}（{1}）",
            ["log_receive_error"] = "受信エラー：{0}",
            ["log_no_valid_files"] = "送信可能なファイルがありません。",
            ["log_no_pin_requested"] = "受信側が PIN を要求しませんでした。",
            ["log_send_cancelled"] = "送信がキャンセルされました。",
            ["log_rejected"] = "受信側に拒否されました：{0}",
            ["reason_unknown"] = "不明",
            ["log_sent_file"] = "送信済み：{0}（{1}）",
            ["log_transfer_complete"] = "転送が完了しました。",
            ["log_send_error"] = "送信エラー：{0}",
            ["language_tooltip"] = "言語",
        },
        ["ko"] = new()
        {
            ["your_device"] = "내 기기: {0}",
            ["download_folder"] = "다운로드 폴더",
            ["change"] = "변경…",
            ["share_pin_prompt"] = "보내는 사람에게 이 PIN을 알려주세요:",
            ["devices_on_network"] = "네트워크의 기기",
            ["open_folder"] = "폴더 열기",
            ["send_files"] = "파일 보내기",
            ["incoming_banner"] = "«{0}»에서 파일 {1}개({2})를 보내려고 합니다.",
            ["select_files_title"] = "보낼 파일 선택",
            ["choose_folder_title"] = "다운로드 폴더 선택",
            ["pin_dialog_title"] = "페어링 PIN",
            ["pin_dialog_message"] = "«{0}»에 표시된 6자리 PIN을 입력하세요:",
            ["cancel"] = "취소",
            ["accept"] = "확인",
            ["log_ready"] = "준비됨. 네트워크에서 기기를 찾는 중…",
            ["log_receive_done"] = "수신이 완료되었습니다.",
            ["log_receive_failed"] = "수신이 취소되었거나 실패했습니다.",
            ["log_folder_open_error"] = "폴더를 열 수 없습니다: {0}",
            ["log_cannot_read_selected"] = "선택한 파일을 읽을 수 없습니다.",
            ["log_download_folder"] = "다운로드 폴더: {0}",
            ["log_folder_change_error"] = "폴더를 변경할 수 없습니다: {0}",
            ["log_incoming_offer"] = "«{0}»의 요청 ({1}개 파일). PIN: {2}",
            ["log_pin_expired"] = "PIN이 만료되었습니다.",
            ["log_pin_incorrect"] = "잘못된 PIN입니다.",
            ["log_received_file"] = "수신됨: {0} ({1})",
            ["log_receive_error"] = "수신 오류: {0}",
            ["log_no_valid_files"] = "보낼 유효한 파일이 없습니다.",
            ["log_no_pin_requested"] = "수신 측에서 PIN을 요청하지 않았습니다.",
            ["log_send_cancelled"] = "전송이 취소되었습니다.",
            ["log_rejected"] = "수신 측에서 거부됨: {0}",
            ["reason_unknown"] = "알 수 없음",
            ["log_sent_file"] = "전송됨: {0} ({1})",
            ["log_transfer_complete"] = "전송이 완료되었습니다.",
            ["log_send_error"] = "전송 오류: {0}",
            ["language_tooltip"] = "언어",
        },
    };
}
