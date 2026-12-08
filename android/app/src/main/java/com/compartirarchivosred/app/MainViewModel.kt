package com.compartirarchivosred.app

import android.Manifest
import android.app.Application
import android.app.NotificationChannel
import android.app.NotificationManager
import android.content.Context
import android.content.Intent
import android.content.pm.PackageManager
import android.net.Uri
import android.os.Build
import android.os.Handler
import android.os.Looper
import androidx.core.app.NotificationCompat
import androidx.core.app.NotificationManagerCompat
import androidx.core.content.ContextCompat
import androidx.documentfile.provider.DocumentFile
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableFloatStateOf
import androidx.compose.runtime.mutableStateListOf
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.setValue
import androidx.lifecycle.AndroidViewModel
import com.compartirarchivosred.app.i18n.I18n
import com.compartirarchivosred.app.model.IncomingInfo
import com.compartirarchivosred.app.model.Peer
import com.compartirarchivosred.app.net.DiscoveryService
import com.compartirarchivosred.app.net.TransferService
import java.io.File
import java.text.SimpleDateFormat
import java.util.Date
import java.util.Locale
import java.util.UUID
import java.util.concurrent.ArrayBlockingQueue
import kotlin.concurrent.thread

class MainViewModel(app: Application) : AndroidViewModel(app) {

    val selfName: String = Build.MODEL ?: "Android"
    private val selfId: String = loadOrCreateId(app)

    var peers by mutableStateOf<List<Peer>>(emptyList()); private set
    var progress by mutableFloatStateOf(0f); private set
    var incoming by mutableStateOf<IncomingInfo?>(null); private set
    var pinRequestPeer by mutableStateOf<String?>(null); private set
    var receiveFolder by mutableStateOf(""); private set
    val log = mutableStateListOf<String>()

    private val main = Handler(Looper.getMainLooper())
    private val pinQueue = ArrayBlockingQueue<String>(1)

    private val discovery = DiscoveryService(app, selfId, selfName) { list ->
        post { peers = list }
    }
    private val transfer = TransferService(
        app, selfName,
        onLog = { line -> post { addLog(line) } },
        onProgress = { p -> post { progress = p } },
        onIncoming = { info -> post { incoming = info } },
        onNotify = { title, text -> notify(title, text) }
    )

    val downloadPath: String get() = transfer.downloadDir.absolutePath

    /** Carpeta donde llegan los archivos, como File (para el administrador de archivos).
     *  Si la recepción es una carpeta SAF, se muestra la interna de la app. */
    val receiveDirFile: File get() = transfer.receiveDir ?: transfer.downloadDir

    init {
        I18n.init(app)
        createChannel(app)
        receiveFolder = transfer.downloadDir.absolutePath
        loadReceiveFolder(app)
        transfer.startServer()
        discovery.start()
        addLog(I18n.t("log_ready"))
    }

    // ---- Notificaciones ----

    private var notifId = 1000

    private fun createChannel(app: Application) {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            val ch = NotificationChannel(
                "transfers", I18n.t("notif_channel_transfers"), NotificationManager.IMPORTANCE_DEFAULT
            )
            (app.getSystemService(Context.NOTIFICATION_SERVICE) as NotificationManager)
                .createNotificationChannel(ch)
        }
    }

    fun notify(title: String, text: String) {
        val app = getApplication<Application>()
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU &&
            ContextCompat.checkSelfPermission(app, Manifest.permission.POST_NOTIFICATIONS)
            != PackageManager.PERMISSION_GRANTED
        ) return
        val n = NotificationCompat.Builder(app, "transfers")
            .setSmallIcon(android.R.drawable.stat_sys_download_done)
            .setContentTitle(title)
            .setContentText(text)
            .setAutoCancel(true)
            .build()
        try { NotificationManagerCompat.from(app).notify(notifId++, n) } catch (_: Exception) {}
    }

    // ---- Carpeta de recepción ----

    /** Carpeta de recepción vía explorador interno (java.io.File), útil en Android TV. */
    fun setReceiveDir(dir: File) {
        val app = getApplication<Application>()
        app.getSharedPreferences("settings", Context.MODE_PRIVATE).edit()
            .putString("receive_dir", dir.absolutePath)
            .remove("receive_tree_uri").apply()
        transfer.receiveTreeUri = null
        transfer.receiveDir = dir
        receiveFolder = dir.absolutePath
        addLog(I18n.t("log_receive_folder", dir.absolutePath))
    }

    /** Fija la carpeta de recepción (árbol SAF elegido por el usuario) y la persiste. */
    fun setReceiveFolder(uri: Uri) {
        val app = getApplication<Application>()
        try {
            app.contentResolver.takePersistableUriPermission(
                uri,
                Intent.FLAG_GRANT_READ_URI_PERMISSION or Intent.FLAG_GRANT_WRITE_URI_PERMISSION
            )
        } catch (_: Exception) {}
        app.getSharedPreferences("settings", Context.MODE_PRIVATE).edit()
            .putString("receive_tree_uri", uri.toString())
            .remove("receive_dir").apply()
        transfer.receiveDir = null
        transfer.receiveTreeUri = uri
        receiveFolder = folderLabel(app, uri)
        addLog(I18n.t("log_receive_folder", receiveFolder))
    }

    private fun loadReceiveFolder(app: Application) {
        val prefs = app.getSharedPreferences("settings", Context.MODE_PRIVATE)
        val uriStr = prefs.getString("receive_tree_uri", null)
        if (uriStr != null) {
            val uri = Uri.parse(uriStr)
            transfer.receiveTreeUri = uri
            receiveFolder = folderLabel(app, uri)
            return
        }
        val dir = prefs.getString("receive_dir", null)
        if (dir != null) {
            transfer.receiveDir = File(dir)
            receiveFolder = dir
        }
    }

    private fun folderLabel(context: Context, uri: Uri): String {
        return try {
            DocumentFile.fromTreeUri(context, uri)?.name ?: (uri.lastPathSegment ?: uri.toString())
        } catch (_: Exception) {
            uri.toString()
        }
    }

    /** Envío desde el selector del sistema (content URIs). */
    fun send(peer: Peer, uris: List<Uri>) {
        if (uris.isEmpty()) return
        thread(isDaemon = true) { transfer.sendUris(peer, uris, pinProvider(peer.name)) }
    }

    /** Envío desde el explorador interno (archivos locales). */
    fun sendLocal(peer: Peer, files: List<File>) {
        if (files.isEmpty()) return
        thread(isDaemon = true) { transfer.sendFiles(peer, files, pinProvider(peer.name)) }
    }

    private fun pinProvider(peerName: String): () -> String? = {
        post { pinRequestPeer = peerName }
        val v = try { pinQueue.take() } catch (e: InterruptedException) { CANCEL }
        post { pinRequestPeer = null }
        if (v == CANCEL) null else v
    }

    fun submitPin(pin: String) { pinQueue.offer(pin) }
    fun cancelPin() { pinQueue.offer(CANCEL) }

    private fun addLog(line: String) {
        val t = SimpleDateFormat("HH:mm:ss", Locale.getDefault()).format(Date())
        log.add("[$t] $line")
        if (log.size > 200) log.removeAt(0)
    }

    private fun post(block: () -> Unit) = main.post(block)

    override fun onCleared() {
        discovery.stop()
        transfer.stop()
    }

    private fun loadOrCreateId(app: Application): String {
        return try {
            val f = File(app.filesDir, "device-id.txt")
            if (f.exists()) {
                val s = f.readText().trim()
                if (s.isNotEmpty()) return s
            }
            val id = UUID.randomUUID().toString().replace("-", "")
            f.writeText(id)
            id
        } catch (e: Exception) {
            UUID.randomUUID().toString().replace("-", "")
        }
    }

    companion object {
        private const val CANCEL = "\u0000CANCEL"
    }
}
