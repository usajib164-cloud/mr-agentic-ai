package ai.mragentic.companion.ui.theme

import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.darkColorScheme
import androidx.compose.runtime.Composable
import androidx.compose.ui.graphics.Color

private val WorkspaceColors = darkColorScheme(
    primary = Color(0xFF8B5CF6),
    onPrimary = Color(0xFFF5F5F5),
    background = Color(0xFF262626),
    onBackground = Color(0xFFF5F5F5),
    surface = Color(0xFF2D2D2D),
    onSurface = Color(0xFFF5F5F5),
    surfaceVariant = Color(0xFF303030),
    onSurfaceVariant = Color(0xFFA8A8A8),
    outline = Color(0xFF414141),
    secondary = Color(0xFFC4B5FD),
)

@Composable
fun MrAgenticTheme(content: @Composable () -> Unit) {
    MaterialTheme(colorScheme = WorkspaceColors, content = content)
}
