package ai.mragentic.companion.ui

import androidx.activity.compose.BackHandler
import androidx.compose.foundation.background
import androidx.compose.foundation.border
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.WindowInsets
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.heightIn
import androidx.compose.foundation.layout.navigationBars
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.windowInsetsPadding
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.shadow
import androidx.compose.ui.graphics.Brush
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import ai.mragentic.companion.ui.screens.SettingsScreen

private enum class Screen(val label: String) {
    WORKSPACE("Workspace"), CHAT("AI Chat"), AGENTS("Agents"), TERMINAL("Terminal"), SETTINGS("Settings")
}

@Composable
fun MrAgenticApp() {
    var current by rememberSaveable { mutableStateOf(Screen.WORKSPACE) }
    BackHandler(enabled = current == Screen.SETTINGS) { current = Screen.WORKSPACE }

    Surface(modifier = Modifier.fillMaxSize(), color = MaterialTheme.colorScheme.background) {
        if (current == Screen.SETTINGS) {
            SettingsScreen(onBack = { current = Screen.WORKSPACE })
        } else {
            Column(modifier = Modifier.fillMaxSize()) {
                WorkspaceHeader(onSettings = { current = Screen.SETTINGS })
                when (current) {
                    Screen.WORKSPACE -> WorkspaceHome(modifier = Modifier.weight(1f))
                    Screen.CHAT -> FeatureStatus("AI Chat", "Provider-backed chat is planned. This screen does not send or save messages.", Modifier.weight(1f))
                    Screen.AGENTS -> FeatureStatus("Agents", "Agent planning, tool permissions, and approvals are planned.", Modifier.weight(1f))
                    Screen.TERMINAL -> FeatureStatus("Terminal", "Secure tool execution is planned and is not active.", Modifier.weight(1f))
                    Screen.SETTINGS -> Unit
                }
                BottomNavigation(current = current, onSelect = { current = it })
            }
        }
    }
}

@Composable
private fun WorkspaceHeader(onSettings: () -> Unit) {
    Row(
        modifier = Modifier.fillMaxWidth().background(Color(0xFF2D2D2D)).padding(horizontal = 16.dp, vertical = 13.dp),
        verticalAlignment = Alignment.CenterVertically,
        horizontalArrangement = Arrangement.SpaceBetween,
    ) {
        Row(verticalAlignment = Alignment.CenterVertically) {
            Box(modifier = Modifier.size(34.dp).background(MaterialTheme.colorScheme.primary, RoundedCornerShape(9.dp)), contentAlignment = Alignment.Center) {
                Text("A", fontWeight = FontWeight.Bold, color = Color.White)
            }
            Column(modifier = Modifier.padding(start = 10.dp)) {
                Text("MR.Agentic AI", fontSize = 14.sp, fontWeight = FontWeight.SemiBold)
                Text("Home · Workspace", fontSize = 10.sp, color = MaterialTheme.colorScheme.onSurfaceVariant)
            }
        }
        TextButton(onClick = onSettings) { Text("Settings") }
    }
}

@Composable
private fun WorkspaceHome(modifier: Modifier = Modifier) {
    Column(modifier = modifier.verticalScroll(rememberScrollState()).padding(horizontal = 16.dp, vertical = 18.dp)) {
        Text("COMPANION SPACE", color = MaterialTheme.colorScheme.secondary, fontSize = 10.sp, letterSpacing = 1.1.sp)
        Text("MR.Agentic AI মেইন ওয়ার্কস্পেস", modifier = Modifier.padding(top = 6.dp), fontSize = 21.sp, fontWeight = FontWeight.Bold)
        Text("হ্যালো! আপনার AI companion ধাপে ধাপে তৈরি হচ্ছে।", modifier = Modifier.padding(top = 5.dp), color = MaterialTheme.colorScheme.onSurfaceVariant, fontSize = 12.sp)
        Surface(
            modifier = Modifier.fillMaxWidth().heightIn(min = 520.dp).padding(top = 18.dp, bottom = 14.dp),
            color = MaterialTheme.colorScheme.surface,
            shape = RoundedCornerShape(16.dp),
            border = androidx.compose.foundation.BorderStroke(1.dp, MaterialTheme.colorScheme.outline),
        ) {
            Column(modifier = Modifier.fillMaxWidth().padding(18.dp), horizontalAlignment = Alignment.CenterHorizontally) {
                Row(modifier = Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.SpaceBetween, verticalAlignment = Alignment.CenterVertically) {
                    Column { Text("Live workspace", fontWeight = FontWeight.SemiBold); Text("Companion preview", color = MaterialTheme.colorScheme.onSurfaceVariant, fontSize = 10.sp) }
                    PlannedTag("AVATAR · PLANNED")
                }
                Spacer(modifier = Modifier.height(24.dp))
                Box(contentAlignment = Alignment.Center, modifier = Modifier.size(132.dp)) {
                    Box(modifier = Modifier.size(120.dp).border(1.dp, Color(0xFF594478), CircleShape))
                    Box(modifier = Modifier.size(86.dp).shadow(22.dp, CircleShape, ambientColor = Color(0x558B5CF6), spotColor = Color(0x668B5CF6)).background(Brush.radialGradient(listOf(Color(0xFF9884BA), Color(0xFF574478), Color(0xFF26222D))), CircleShape))
                }
                Text("আপনার AI companion এখানে থাকবে", fontSize = 15.sp, fontWeight = FontWeight.SemiBold, textAlign = TextAlign.Center)
                Text("Avatar engine এবং AI session এখনো যুক্ত করা হয়নি।", modifier = Modifier.padding(top = 7.dp), color = MaterialTheme.colorScheme.onSurfaceVariant, fontSize = 11.sp, textAlign = TextAlign.Center)
                Spacer(modifier = Modifier.height(24.dp))
                StatusCard("Current task", "Agent execution is not implemented", "NOT RUNNING")
                Spacer(modifier = Modifier.height(14.dp))
                Text("Local shell · No AI provider or device permission is active", color = MaterialTheme.colorScheme.onSurfaceVariant, fontSize = 9.sp, textAlign = TextAlign.Center)
            }
        }
        Text("MVP foundation · Windows + Android", color = MaterialTheme.colorScheme.onSurfaceVariant, fontSize = 10.sp)
    }
}

@Composable
private fun FeatureStatus(title: String, description: String, modifier: Modifier = Modifier) {
    Column(modifier = modifier.fillMaxWidth().padding(26.dp), horizontalAlignment = Alignment.CenterHorizontally, verticalArrangement = Arrangement.Center) {
        PlannedTag("PLANNED · NOT CONNECTED")
        Text(title, modifier = Modifier.padding(top = 17.dp), fontSize = 21.sp, fontWeight = FontWeight.SemiBold)
        Text(description, modifier = Modifier.padding(top = 8.dp), color = MaterialTheme.colorScheme.onSurfaceVariant, textAlign = TextAlign.Center, fontSize = 12.sp)
    }
}

@Composable
private fun StatusCard(title: String, detail: String, status: String) {
    Column(modifier = Modifier.fillMaxWidth().background(Color(0xFF303030), RoundedCornerShape(10.dp)).border(1.dp, MaterialTheme.colorScheme.outline, RoundedCornerShape(10.dp)).padding(12.dp)) {
        Row(modifier = Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.SpaceBetween) {
            Text(title, color = MaterialTheme.colorScheme.onSurfaceVariant, fontSize = 10.sp)
            Text(status, color = MaterialTheme.colorScheme.secondary, fontSize = 9.sp)
        }
        Text(detail, modifier = Modifier.padding(top = 6.dp), fontSize = 11.sp)
    }
}

@Composable
private fun PlannedTag(text: String) {
    Text(text, modifier = Modifier.background(Color(0xFF38313F), RoundedCornerShape(6.dp)).border(1.dp, Color(0xFF514269), RoundedCornerShape(6.dp)).padding(horizontal = 8.dp, vertical = 5.dp), color = Color(0xFFD2C3FF), fontSize = 8.sp, letterSpacing = .4.sp)
}

@Composable
private fun BottomNavigation(current: Screen, onSelect: (Screen) -> Unit) {
    Row(modifier = Modifier.fillMaxWidth().background(Color(0xFF2D2D2D)).windowInsetsPadding(WindowInsets.navigationBars).padding(horizontal = 4.dp, vertical = 4.dp), horizontalArrangement = Arrangement.SpaceEvenly) {
        listOf(Screen.WORKSPACE, Screen.CHAT, Screen.AGENTS, Screen.TERMINAL).forEach { screen ->
            val active = current == screen
            TextButton(onClick = { onSelect(screen) }, modifier = Modifier.weight(1f)) {
                Text(if (active) "◆\n${screen.label}" else "◇\n${screen.label}", textAlign = TextAlign.Center, fontSize = 10.sp, lineHeight = 14.sp, color = if (active) MaterialTheme.colorScheme.secondary else MaterialTheme.colorScheme.onSurfaceVariant)
            }
        }
    }
}
