using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 侧边栏引导弹窗（场景里的 cebianPanel 实例）运行时守护。
///
/// 解决三个现场问题：
/// 1) 点右上角 X 也会跳到侧边栏 —— close 和 go 是兄弟节点、都挂在 box 下面，
///    SidebarButtonBinder 之前按「父节点是 box」判断，把 close 也算成了跳转按钮。
/// 2) 从侧边栏返回后屏幕上残留一块半透明遮罩 —— 跳转前没关面板，回来时面板处于半激活的错乱状态。
/// 3) 面板打开时，画面上「看广告领奖励」（jiliBtn）和「侧边栏入口」（cebianBtn）还浮在上面，
///    和弹窗内容叠在一起很乱。
///
/// 做法：运行时挂到面板根节点上，接管两个按钮的点击；
/// 关闭一律作用于根节点（连遮罩一起隐藏）；面板打开期间把两个悬浮按钮收起来。
/// 不改预制体结构。
/// </summary>
public class SidebarPanelFix : MonoBehaviour
{
    private const string PanelName = "cebianPanel";

    /// <summary>面板按钮是否已由本类接管（SidebarButtonBinder 据此跳过，避免跳转执行两次）。</summary>
    public static bool Active { get; private set; }

    private Button closeButton;
    private Button goButton;
    private GameObject jiliButton;
    private GameObject cebianButton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        TryAttach();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        TryAttach();
    }

    private static void TryAttach()
    {
        Transform panel = FindPanel();
        if (panel == null)
        {
            // 场景里没有预摆面板时静默返回
            return;
        }

        if (panel.GetComponent<SidebarPanelFix>() == null)
        {
            panel.gameObject.AddComponent<SidebarPanelFix>();
        }

        Active = true;
    }

    private void Awake()
    {
        closeButton = transform.Find("box/close")?.GetComponent<Button>();
        goButton = transform.Find("box/go")?.GetComponent<Button>();

        BindClose();
        BindGo();
        CacheFloatingButtons();
    }

    private void OnEnable()
    {
        // 弹窗盖住整屏时，把底下那两个悬浮按钮收起来，避免文字和图形互相叠
        SetFloatingButtonsVisible(false);
    }

    private void OnDisable()
    {
        // 关闭弹窗后交回 PanelTotal 统一刷新（它会根据当前是否在游戏中决定显隐）
        PanelTotal panelTotal = FindObjectOfType<PanelTotal>();
        if (panelTotal != null)
        {
            panelTotal.RefreshFloatingButtons();
        }
        else
        {
            SetFloatingButtonsVisible(true);
        }
    }

    private void BindClose()
    {
        if (closeButton == null)
        {
            Debug.LogWarning("[侧边栏] 没找到关闭按钮 box/close");
            return;
        }

        // 去掉 Binder 误挂的跳转脚本，否则点 X 仍会触发 navigateToScene
        SidebarButtonClickHook hook = closeButton.GetComponent<SidebarButtonClickHook>();
        if (hook != null)
        {
            Destroy(hook);
        }

        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(() => Close("关闭按钮"));
    }

    private void BindGo()
    {
        if (goButton == null)
        {
            Debug.LogWarning("[侧边栏] 没找到前往按钮 box/go");
            return;
        }

        goButton.onClick.RemoveAllListeners();
        goButton.onClick.AddListener(() =>
        {
            // 关键：先关面板再跳转。跳过去之后本页会被挂起，
            // 回来时如果面板还开着，布局重建就会出现那块残留遮罩。
            Close("前往侧边栏");

            if (AdManager.Instance == null)
            {
                Debug.LogError("[侧边栏] 场景里没有 AdManager，无法跳转");
                SidebarDiagnostics.Tip("找不到 AdManager，无法跳转");
                return;
            }

            AdManager.Instance.NavigateToScene(
                () => Debug.Log("[侧边栏] 跳转回调：成功"),
                err => Debug.LogError($"[侧边栏] 跳转回调：失败 {err}"));
        });
    }

    private void Close(string reason)
    {
        Debug.Log($"[侧边栏] 关闭面板（{reason}）");

        // 关根节点：黑遮罩、白卡片、所有子元素一起消失，
        // 不会出现「内容关了、遮罩还留在屏幕上」的情况
        gameObject.SetActive(false);
    }

    private void CacheFloatingButtons()
    {
        Transform canvas = transform.parent;
        if (canvas == null)
        {
            return;
        }

        if (jiliButton == null)
        {
            Transform t = canvas.Find("jiliBtn");
            if (t != null)
            {
                jiliButton = t.gameObject;
            }
        }

        if (cebianButton == null)
        {
            Transform t = canvas.Find("cebianBtn");
            if (t != null)
            {
                cebianButton = t.gameObject;
            }
        }
    }

    private void SetFloatingButtonsVisible(bool visible)
    {
        if (jiliButton != null && jiliButton.activeSelf != visible)
        {
            jiliButton.SetActive(visible);
        }

        if (cebianButton != null && cebianButton.activeSelf != visible)
        {
            cebianButton.SetActive(visible);
        }
    }

    /// <summary>找到场景里的 cebianPanel（面板默认未激活，必须用 FindObjectsOfTypeAll）。</summary>
    private static Transform FindPanel()
    {
        Transform[] all = Resources.FindObjectsOfTypeAll<Transform>();
        for (int i = 0; i < all.Length; i++)
        {
            Transform t = all[i];
            if (t == null || t.name != PanelName)
            {
                continue;
            }

            // 排除预制体资源本身，只保留场景里的实例
            if (!t.gameObject.scene.IsValid())
            {
                continue;
            }

            return t;
        }

        return null;
    }
}
