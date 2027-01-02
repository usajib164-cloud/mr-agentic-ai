package ai.mragentic.companion.ui.screens

import androidx.compose.foundation.background
import androidx.compose.foundation.border
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp

@Composable
fun SettingsScreen(onBack: () -> Unit) {
    Column(modifier = Modifier.fillMaxSize().background(MaterialTheme.colorScheme.background)) {
        Row(
            modifier = Modifier.fillMaxWidth().background(Color(0xFF2D2D2D)).padding(horizontal = 12.dp, vertical = 8.dp),
            verticalAlignment = Alignment.CenterVertically,
            horizontalArrangement = Arrangement.SpaceBetween,
        ) {
            TextButton(onClick = onBack) { Text("←  Back") }
            Text("Settings", fontSize = 16.sp, fontWeight = FontWeight.SemiBold)
            Text("Local", modifier = Modifier.padding(end = 12.dp), color = MaterialTheme.colorScheme.onSurfaceVariant, fontSize = 10.sp)
        }
        Column(modifier = Modifier.fillMaxSize().verticalScroll(rememberScrollState()).padding(horizontal = 18.dp, vertical = 20.dp)) {
            Text("Settings", fontSize = 25.sp, fontWeight = FontWeight.Bold)
            Text("Manage this device's workspace preferences.", modifier = Modifier.padding(top = 5.dp, bottom = 22.dp), color = MaterialTheme.colorScheme.onSurfaceVariant, fontSize = 12.sp)
            SettingsGroup("AI & INTELLIGENCE") {
                SettingsRow("Model providers", "Provider setup will be available after the secure provider service is built.", "PLANNED")
                SettingsRow("Companion behavior", "Persona controls are not connected yet.", "PLANNED")
                SettingsRow("Memory & context", "No conversation or personal memory is stored by this shell.", "NOT CONNECTED")
            }
            SettingsGroup("PERSONAL EXPERIENCE") {
                SettingsRow("Appearance", "Dark workspace · Violet accent", "ACTIVE")
                SettingsRow("Language", "Bengali and English conversation support is planned.", "PLANNED")
                SettingsRow("Voice", "Microphone access is not requested by this shell.", "PLANNED")
            }
            SettingsGroup("DEVICES") {
                SettingsRow("Windows control", "No device actions are active.", "PLANNED")
                SettingsRow("Pair Android device", "Pairing and sync are not implemented.", "PLANNED")
            }
            SettingsGroup("SECURITY & PRIVACY") {
                SettingsRow("App lock", "Local profile and secure key storage are not implemented.", "NOT CONNECTED")
                SettingsRow("Data controls", "Export, deletion, and retention controls will be built with local storage.", "PLANNED")
            }
            Text("No permissions or provider credentials are used in this build.", modifier = Modifier.padding(top = 18.dp), color = MaterialTheme.colorScheme.onSurfaceVariant, fontSize = 10.sp)
        }
    }
}

@Composable
private fun SettingsGroup(title: String, content: @Composable () -> Unit) {
    Text(title, modifier = Modifier.padding(bottom = 8.dp), color = MaterialTheme.colorScheme.onSurfaceVariant, fontSize = 10.sp, letterSpacing = .7.sp, fontWeight = FontWeight.SemiBold)
    Column(modifier = Modifier.fillMaxWidth().padding(bottom = 18.dp).background(MaterialTheme.colorScheme.surface, RoundedCornerShape(12.dp)).border(1.dp, MaterialTheme.colorScheme.outline, RoundedCornerShape(12.dp))) {
        content()
    }
}

@Composable
private fun SettingsRow(title: String, detail: String, status: String) {
    Column(modifier = Modifier.fillMaxWidth().padding(horizontal = 14.dp, vertical = 13.dp)) {
        Row(modifier = Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.SpaceBetween, verticalAlignment = Alignment.CenterVertically) {
            Text(title, fontSize = 12.sp, fontWeight = FontWeight.Medium)
            Text(status, color = if (status == "ACTIVE") MaterialTheme.colorScheme.secondary else MaterialTheme.colorScheme.onSurfaceVariant, fontSize = 8.sp, letterSpacing = .4.sp)
        }
        Text(detail, modifier = Modifier.padding(top = 5.dp), color = MaterialTheme.colorScheme.onSurfaceVariant, fontSize = 10.sp, lineHeight = 15.sp)
    }
}
