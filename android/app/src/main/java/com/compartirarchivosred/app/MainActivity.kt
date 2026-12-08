package com.compartirarchivosred.app

import android.Manifest
import android.app.UiModeManager
import android.content.Context
import android.content.Intent
import android.content.pm.PackageManager
import android.content.res.Configuration
import android.os.Build
import android.os.Bundle
import android.view.WindowManager
import androidx.activity.ComponentActivity
import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.compose.setContent
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.Button
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.LinearProgressIndicator
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.Scaffold
import androidx.compose.material3.Tab
import androidx.compose.material3.TabRow
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.core.content.ContextCompat
import androidx.lifecycle.viewmodel.compose.viewModel
import com.compartirarchivosred.app.i18n.I18n
import com.compartirarchivosred.app.model.IncomingInfo
import com.compartirarchivosred.app.model.Peer
import com.compartirarchivosred.app.net.formatSize
import com.compartirarchivosred.app.ui.FileExplorerScreen
import com.compartirarchivosred.app.ui.FileManagerScreen
import com.compartirarchivosred.app.ui.theme.AppTheme

class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        I18n.init(this)
        // Mantener la pantalla encendida mientras la app está abierta (evita que el
        // dispositivo entre en reposo y se desconecte de la red).
        window.addFlags(WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON)
        setContent {
            AppTheme {
                AppScreen(viewModel())
            }
        }
    }
}

@Composable
fun AppScreen(vm: MainViewModel) {
    val context = LocalContext.current
    // Suscribirse a cambios de idioma en tiempo real.
    val langCode = I18n.currentCode
    var showLangDialog by remember { mutableStateOf(false) }
    var selectedId by remember { mutableStateOf<String?>(null) }
    val selectedPeer = vm.peers.firstOrNull { it.id == selectedId }
    var explorerMode by remember { mutableStateOf<String?>(null) } // null | "send" | "folder"
    var logExpanded by remember { mutableStateOf(false) }
    var tab by remember { mutableStateOf(0) } // 0 = Dispositivos, 1 = Archivos

    val picker = rememberLauncherForActivityResult(
        ActivityResultContracts.GetMultipleContents()
    ) { uris ->
        val peer = vm.peers.firstOrNull { it.id == selectedId }
        if (peer != null && uris.isNotEmpty()) vm.send(peer, uris)
    }

    val folderPicker = rememberLauncherForActivityResult(
        ActivityResultContracts.OpenDocumentTree()
    ) { uri -> if (uri != null) vm.setReceiveFolder(uri) }

    // Permiso de notificaciones (Android 13+).
    val notifPermLauncher = rememberLauncherForActivityResult(
        ActivityResultContracts.RequestPermission()
    ) { }
    LaunchedEffect(Unit) {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU &&
            ContextCompat.checkSelfPermission(context, Manifest.permission.POST_NOTIFICATIONS)
            != PackageManager.PERMISSION_GRANTED
        ) {
            notifPermLauncher.launch(Manifest.permission.POST_NOTIFICATIONS)
        }
    }

    if (explorerMode != null && (explorerMode == "folder" || selectedPeer != null)) {
        val folderMode = explorerMode == "folder"
        FileExplorerScreen(
            title = if (folderMode) I18n.t("choose_receive_folder")
            else I18n.t("explorer_send_title", selectedPeer?.name ?: ""),
            pickFolder = folderMode,
            onPickFiles = { files ->
                selectedPeer?.let { vm.sendLocal(it, files) }
                explorerMode = null
            },
            onPickFolder = { dir -> vm.setReceiveDir(dir); explorerMode = null },
            onClose = { explorerMode = null }
        )
        return
    }

    Scaffold(containerColor = MaterialTheme.colorScheme.background) { padding ->
        Column(
            Modifier
                .padding(padding)
                .fillMaxSize()
        ) {
            Row(
                Modifier
                    .fillMaxWidth()
                    .padding(start = 16.dp, end = 16.dp, top = 16.dp),
                verticalAlignment = Alignment.CenterVertically
            ) {
                Column(Modifier.weight(1f)) {
                    Text(
                        "📡 Compartir Archivos RED",
                        style = MaterialTheme.typography.titleLarge,
                        fontSize = 19.sp,
                        fontWeight = FontWeight.Bold,
                        color = MaterialTheme.colorScheme.onBackground,
                        maxLines = 1,
                        overflow = TextOverflow.Ellipsis
                    )
                    Text(
                        I18n.t("your_device", vm.selfName),
                        style = MaterialTheme.typography.bodySmall,
                        color = MaterialTheme.colorScheme.onSurfaceVariant,
                        maxLines = 1,
                        overflow = TextOverflow.Ellipsis
                    )
                }
                Spacer(Modifier.width(8.dp))
                OutlinedButton(
                    onClick = { showLangDialog = true },
                    contentPadding = PaddingValues(horizontal = 10.dp, vertical = 6.dp)
                ) {
                    Text("🌐 ${I18n.currentLanguage.nativeName}", fontSize = 13.sp, maxLines = 1)
                }
            }
            TabRow(
                selectedTabIndex = tab,
                containerColor = MaterialTheme.colorScheme.background,
                contentColor = MaterialTheme.colorScheme.primary
            ) {
                Tab(selected = tab == 0, onClick = { tab = 0 }) {
                    Text(I18n.t("tab_devices"), modifier = Modifier.padding(14.dp))
                }
                Tab(selected = tab == 1, onClick = { tab = 1 }) {
                    Text(I18n.t("tab_files"), modifier = Modifier.padding(14.dp))
                }
            }
            if (tab == 1) {
                Box(Modifier.weight(1f)) { FileManagerScreen(vm.receiveDirFile) }
                return@Column
            }
            Column(
                Modifier
                    .weight(1f)
                    .padding(16.dp)
            ) {

            Card(
                modifier = Modifier.fillMaxWidth(),
                colors = CardDefaults.cardColors(containerColor = MaterialTheme.colorScheme.surface)
            ) {
                Row(
                    Modifier
                        .fillMaxWidth()
                        .padding(12.dp),
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Column(Modifier.weight(1f)) {
                        Text(
                            I18n.t("receive_folder"),
                            style = MaterialTheme.typography.bodySmall,
                            color = MaterialTheme.colorScheme.onSurfaceVariant
                        )
                        Text(
                            vm.receiveFolder,
                            maxLines = 1,
                            color = MaterialTheme.colorScheme.onBackground
                        )
                    }
                    Spacer(Modifier.width(8.dp))
                    OutlinedButton(onClick = {
                        val tree = Intent(Intent.ACTION_OPEN_DOCUMENT_TREE)
                        if (!isTv(context) && tree.resolveActivity(context.packageManager) != null)
                            folderPicker.launch(null)
                        else explorerMode = "folder"
                    }) { Text(I18n.t("change")) }
                }
            }

            Spacer(Modifier.height(12.dp))

            vm.incoming?.let { IncomingBanner(it) }

            Text(
                I18n.t("devices_on_network"),
                style = MaterialTheme.typography.titleMedium,
                fontWeight = FontWeight.SemiBold,
                color = MaterialTheme.colorScheme.onBackground,
                modifier = Modifier.padding(vertical = 8.dp)
            )

            Card(
                modifier = Modifier
                    .weight(1f)
                    .fillMaxWidth(),
                colors = CardDefaults.cardColors(containerColor = MaterialTheme.colorScheme.surface)
            ) {
                if (vm.peers.isEmpty()) {
                    Box(Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
                        Text(
                            I18n.t("searching_devices"),
                            color = MaterialTheme.colorScheme.onSurfaceVariant
                        )
                    }
                } else {
                    LazyColumn(Modifier.fillMaxSize().padding(8.dp)) {
                        items(vm.peers, key = { it.id }) { peer ->
                            PeerRow(peer, peer.id == selectedId) { selectedId = peer.id }
                        }
                    }
                }
            }

            Spacer(Modifier.height(12.dp))
            LinearProgressIndicator(
                progress = { vm.progress },
                modifier = Modifier.fillMaxWidth(),
                color = MaterialTheme.colorScheme.primary,
                trackColor = MaterialTheme.colorScheme.surfaceVariant
            )

            Spacer(Modifier.height(8.dp))
            Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
                Text(
                    vm.log.lastOrNull() ?: "",
                    style = MaterialTheme.typography.bodySmall,
                    color = MaterialTheme.colorScheme.onSurfaceVariant,
                    maxLines = 1,
                    modifier = Modifier.weight(1f)
                )
                TextButton(onClick = { logExpanded = !logExpanded }) {
                    Text(if (logExpanded) I18n.t("hide_log") else I18n.t("show_log"))
                }
            }
            if (logExpanded) {
                Card(
                    modifier = Modifier
                        .height(140.dp)
                        .fillMaxWidth(),
                    colors = CardDefaults.cardColors(containerColor = MaterialTheme.colorScheme.surface)
                ) {
                    LazyColumn(
                        modifier = Modifier.fillMaxSize().padding(8.dp),
                        reverseLayout = true
                    ) {
                        items(vm.log.asReversed()) { line ->
                            Text(
                                line,
                                style = MaterialTheme.typography.bodySmall,
                                color = MaterialTheme.colorScheme.onSurfaceVariant
                            )
                        }
                    }
                }
            }

            Spacer(Modifier.height(12.dp))
            Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.End) {
                OutlinedButton(
                    onClick = { explorerMode = "send" },
                    enabled = selectedPeer != null
                ) { Text(I18n.t("explorer")) }
                Spacer(Modifier.width(8.dp))
                Button(
                    onClick = {
                        // Si el dispositivo no tiene selector de documentos (Android TV),
                        // se abre el explorador interno.
                        val getContent = Intent(Intent.ACTION_GET_CONTENT).apply {
                            type = "*/*"
                            addCategory(Intent.CATEGORY_OPENABLE)
                        }
                        if (!isTv(context) && getContent.resolveActivity(context.packageManager) != null)
                            picker.launch("*/*")
                        else explorerMode = "send"
                    },
                    enabled = selectedPeer != null
                ) {
                    Text(
                        if (selectedPeer != null) I18n.t("send_to", selectedPeer.name)
                        else I18n.t("send")
                    )
                }
            }
            }
        }
    }

    if (showLangDialog) {
        LanguageDialog(
            currentCode = langCode,
            onSelect = { code ->
                I18n.setLanguage(context, code)
                showLangDialog = false
            },
            onDismiss = { showLangDialog = false }
        )
    }

    vm.pinRequestPeer?.let { peerName ->
        PinDialog(
            peerName = peerName,
            onSubmit = { vm.submitPin(it) },
            onCancel = { vm.cancelPin() }
        )
    }
}

@Composable
private fun LanguageDialog(
    currentCode: String,
    onSelect: (String) -> Unit,
    onDismiss: () -> Unit
) {
    AlertDialog(
        onDismissRequest = onDismiss,
        title = { Text("🌐 ${I18n.t("language")}") },
        text = {
            LazyColumn {
                items(I18n.languages, key = { it.code }) { lang ->
                    val selected = lang.code == currentCode
                    Row(
                        Modifier
                            .fillMaxWidth()
                            .clip(RoundedCornerShape(8.dp))
                            .background(
                                if (selected) MaterialTheme.colorScheme.surfaceVariant
                                else androidx.compose.ui.graphics.Color.Transparent
                            )
                            .clickable { onSelect(lang.code) }
                            .padding(horizontal = 12.dp, vertical = 12.dp),
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        Text(
                            lang.nativeName,
                            modifier = Modifier.weight(1f),
                            fontWeight = if (selected) FontWeight.Bold else FontWeight.Normal,
                            color = if (selected) MaterialTheme.colorScheme.primary
                            else MaterialTheme.colorScheme.onBackground
                        )
                        if (selected) {
                            Text("✓", color = MaterialTheme.colorScheme.primary, fontWeight = FontWeight.Bold)
                        }
                    }
                }
            }
        },
        confirmButton = {
            TextButton(onClick = onDismiss) { Text(I18n.t("close")) }
        }
    )
}

@Composable
private fun IncomingBanner(info: IncomingInfo) {
    Card(
        modifier = Modifier
            .fillMaxWidth()
            .padding(bottom = 12.dp),
        colors = CardDefaults.cardColors(containerColor = MaterialTheme.colorScheme.surfaceVariant)
    ) {
        Column(Modifier.padding(16.dp)) {
            Text(
                I18n.t("incoming_banner", info.senderName, info.fileCount, formatSize(info.totalSize)),
                color = MaterialTheme.colorScheme.onBackground,
                fontWeight = FontWeight.SemiBold
            )
            Text(
                I18n.t("share_pin_prompt"),
                style = MaterialTheme.typography.bodySmall,
                color = MaterialTheme.colorScheme.onSurfaceVariant,
                modifier = Modifier.padding(top = 6.dp)
            )
            Text(
                info.pin,
                fontSize = 34.sp,
                fontWeight = FontWeight.Bold,
                fontFamily = FontFamily.Monospace,
                color = MaterialTheme.colorScheme.primary
            )
        }
    }
}

@Composable
private fun PeerRow(peer: Peer, selected: Boolean, onClick: () -> Unit) {
    val icon = when (peer.platform) {
        "windows" -> "🖥️"
        "android" -> "📱"
        else -> "💻"
    }
    Row(
        Modifier
            .fillMaxWidth()
            .padding(vertical = 3.dp)
            .clip(RoundedCornerShape(10.dp))
            .background(
                if (selected) MaterialTheme.colorScheme.surfaceVariant
                else androidx.compose.ui.graphics.Color.Transparent
            )
            .clickable(onClick = onClick)
            .padding(12.dp),
        verticalAlignment = Alignment.CenterVertically
    ) {
        Text(icon, modifier = Modifier.padding(end = 12.dp))
        Column(Modifier.weight(1f)) {
            Text(
                peer.name,
                fontWeight = FontWeight.SemiBold,
                fontSize = 16.sp,
                color = MaterialTheme.colorScheme.onBackground
            )
            Text(
                peer.display,
                style = MaterialTheme.typography.bodySmall,
                color = MaterialTheme.colorScheme.onSurfaceVariant
            )
        }
        if (selected) {
            Text("✓", color = MaterialTheme.colorScheme.primary, fontWeight = FontWeight.Bold)
        }
    }
}

@Composable
private fun PinDialog(peerName: String, onSubmit: (String) -> Unit, onCancel: () -> Unit) {
    var pin by remember { mutableStateOf("") }
    AlertDialog(
        onDismissRequest = onCancel,
        title = { Text(I18n.t("pin_dialog_title")) },
        text = {
            Column {
                Text(I18n.t("pin_dialog_message", peerName))
                Spacer(Modifier.height(12.dp))
                OutlinedTextField(
                    value = pin,
                    onValueChange = { if (it.length <= 6 && it.all { c -> c.isDigit() }) pin = it },
                    singleLine = true,
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Number)
                )
            }
        },
        confirmButton = { TextButton(onClick = { onSubmit(pin) }) { Text(I18n.t("accept")) } },
        dismissButton = { TextButton(onClick = onCancel) { Text(I18n.t("cancel")) } }
    )
}

/** True si el dispositivo es una Android TV (no tiene selector de documentos del sistema). */
private fun isTv(context: Context): Boolean {
    val ui = context.getSystemService(Context.UI_MODE_SERVICE) as? UiModeManager
    return ui?.currentModeType == Configuration.UI_MODE_TYPE_TELEVISION
}
