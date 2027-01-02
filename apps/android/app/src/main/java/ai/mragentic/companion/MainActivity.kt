package ai.mragentic.companion

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import ai.mragentic.companion.ui.MrAgenticApp
import ai.mragentic.companion.ui.theme.MrAgenticTheme

class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContent {
            MrAgenticTheme {
                MrAgenticApp()
            }
        }
    }
}
