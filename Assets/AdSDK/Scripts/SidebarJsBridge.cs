using System.Runtime.InteropServices;

/// <summary>
/// 直连容器的 tt.navigateToScene（实现见 Assets/Plugins/WebGL/TTSidebar.jslib）。
/// 目的：TTSDK 的侧边栏接口带容器版本判定，某些环境（尤其抖音开发者工具）会
/// 「不调用也不回调」，从 C# 侧完全看不出发生了什么。直连 JS 至少能拿到
/// success / fail(errMsg) / 接口不存在 三种真实结果。
/// </summary>
public static class SidebarJsBridge
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern int TTSidebar_Navigate();
    [DllImport("__Internal")] private static extern int TTSidebar_GetState();
    [DllImport("__Internal")] private static extern string TTSidebar_GetMessage();

    /// <summary>发起跳转。返回 false 表示该环境没有 tt.navigateToScene，调用方应回退到 TTSDK。</summary>
    public static bool TryNavigate()
    {
        try
        {
            return TTSidebar_Navigate() == 1;
        }
        catch (System.Exception e)
        {
            UnityEngine.Debug.LogWarning($"[侧边栏] 直连 JS 调用失败：{e.Message}");
            return false;
        }
    }

    /// <summary>0 = 等待中，1 = 成功，负数 = 失败。</summary>
    public static int GetState()
    {
        try
        {
            return TTSidebar_GetState();
        }
        catch
        {
            return -99;
        }
    }

    public static string GetMessage()
    {
        try
        {
            return TTSidebar_GetMessage() ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }
#else
    // 编辑器 / PC：没有真实侧边栏
    public static bool TryNavigate() { return false; }
    public static int GetState() { return -99; }
    public static string GetMessage() { return string.Empty; }
#endif
}
