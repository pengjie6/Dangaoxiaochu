using UnityEngine;

/// <summary>
/// 侧边栏链路诊断：把「点击有没有被接收到 / 平台返回了什么」直接画在屏幕上。
/// 起因：抖音开发者工具里 Unity 游戏调 tt.navigateToScene 既不跳转、也不一定有回调，
/// 只看控制台很难判断是「没点到」还是「平台拒绝」，所以给一个不依赖控制台的可见反馈。
///
/// 注意：屏幕提示默认是【关闭】的。
/// 它用 OnGUI 在屏幕上方 8%~36% 的位置画一块 92% 宽、28% 高的半透明底，
/// 跳转侧边栏后 realtimeSinceStartup 会归零，这层底会长时间不消失，
/// 现场表现就是「从侧边栏回来，屏幕顶上一直挂着一块灰色阴影」。
/// 日志不受影响，需要现场排查时把 Enabled 改成 true 即可。
/// </summary>
public class SidebarDiagnostics : MonoBehaviour
{
    /// <summary>总开关。默认关闭屏幕提示（仍会打日志）。</summary>
    public static bool Enabled = false;

    private static SidebarDiagnostics instance;
    private static string message = string.Empty;

    private GUIStyle style;

    public static void Tip(string msg)
    {
        Debug.Log("[侧边栏][Tip] " + msg);
        if (!Enabled)
        {
            return;
        }

        message = msg;

        if (instance == null)
        {
            GameObject go = new GameObject("SidebarDiagnostics");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<SidebarDiagnostics>();
        }

        instance.RestartHideTimer();
    }

    /// <summary>用 Invoke 计时而不是比较 realtimeSinceStartup：
    /// 从侧边栏返回后引擎时间会归零，比较时间戳会导致这块提示长期挂着。</summary>
    private void RestartHideTimer()
    {
        CancelInvoke(nameof(ClearMessage));
        Invoke(nameof(ClearMessage), 8f);
    }

    private void ClearMessage()
    {
        message = string.Empty;
    }

    private void OnGUI()
    {
        if (!Enabled || string.IsNullOrEmpty(message))
        {
            return;
        }

        if (this.style == null)
        {
            this.style = new GUIStyle(GUI.skin.label)
            {
                fontSize = Mathf.Max(16, Screen.height / 40),
                wordWrap = true,
                alignment = TextAnchor.UpperCenter
            };
            this.style.normal.textColor = Color.white;
        }

        Rect rect = new Rect(Screen.width * 0.04f, Screen.height * 0.08f, Screen.width * 0.92f, Screen.height * 0.28f);

        Color old = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.45f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = old;

        GUI.Label(rect, message, this.style);
    }
}
