using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 挂在「前往侧边栏」按钮上，负责把点击转给 AdManager.NavigateToScene，
/// 同时打日志 + 屏幕提示（开发者工具里接口会静默无响应，没有屏幕提示看不出发生了什么）。
/// 由 SidebarButtonBinder 在运行时自动挂载。
/// </summary>
public class SidebarButtonClickHook : MonoBehaviour
{
    private Button button;

    public void Bind(Button btn)
    {
        this.button = btn;
        btn.onClick.RemoveListener(this.OnClick);
        btn.onClick.AddListener(this.OnClick);
    }

    private void OnClick()
    {
        Debug.Log("[侧边栏] 点击『前往侧边栏』（cebianPanel 按钮）");
        SidebarDiagnostics.Tip("已收到点击，正在请求侧边栏…");

        AdManager manager = AdManager.Instance;
        if (manager == null)
        {
            Debug.LogError("[侧边栏] 场景里没有 AdManager，无法跳转侧边栏");
            SidebarDiagnostics.Tip("场景里没有 AdManager，无法跳转");
            return;
        }

        manager.NavigateToScene(
            () => Debug.Log("[侧边栏] 跳转回调：成功"),
            err => Debug.LogError($"[侧边栏] 跳转回调：失败 {err}"));
    }
}
