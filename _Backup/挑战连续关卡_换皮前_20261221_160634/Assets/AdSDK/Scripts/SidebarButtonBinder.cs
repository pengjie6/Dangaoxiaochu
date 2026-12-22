using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 场景里的「前往侧边栏」按钮（Assets/AdSDK/Resources/cebianPanel.prefab → box/go）
/// 在预制体里和场景覆盖里都【没有任何 OnClick 绑定】，点它不会执行任何代码，
/// 现场表现就是「点了完全没反应，控制台也一条日志都没有」。
///
/// 这里在运行时按文字/层级把这个按钮找出来并补上点击事件，不需要改预制体和场景，
/// 避免手动改 YAML 带来的引用错乱风险。
/// </summary>
public static class SidebarButtonBinder
{
    private const string PanelName = "cebianPanel";
    private const string ButtonText = "前往侧边栏";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoBind()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        BindAll();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BindAll();
    }

    /// <summary>把当前场景里所有「前往侧边栏」按钮接上点击事件，返回本次接上的数量。</summary>
    public static int BindAll()
    {
        // SidebarPanelFix 已经接管了 close/go 的点击，这里再绑一次会让跳转执行两遍
        if (SidebarPanelFix.Active)
        {
            Debug.Log("[侧边栏] 面板按钮已由 SidebarPanelFix 接管，跳过自动绑定");
            return 0;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid())
        {
            return 0;
        }

        int count = 0;
        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            GameObject root = roots[i];
            if (root == null)
            {
                continue;
            }

            // includeInactive: 面板默认是关闭状态（m_IsActive: 0），不包含未激活物体就找不到它
            Button[] buttons = root.GetComponentsInChildren<Button>(true);
            for (int j = 0; j < buttons.Length; j++)
            {
                Button btn = buttons[j];
                if (btn == null || btn.GetComponent<SidebarButtonClickHook>() != null)
                {
                    continue;
                }

                if (!IsSidebarButton(btn))
                {
                    continue;
                }

                btn.gameObject.AddComponent<SidebarButtonClickHook>().Bind(btn);
                count++;
                Debug.Log($"[侧边栏] 已为按钮接上点击事件：{GetPath(btn.transform)}");
            }
        }

        if (count > 0)
        {
            Debug.Log($"[侧边栏] 本次共接上 {count} 个『前往侧边栏』按钮");
        }

        return count;
    }

    /// <summary>
    /// 判定是不是「前往侧边栏」按钮：
    /// 1) 按钮上的文字精确等于「前往侧边栏」；
    /// 2) 或者它挂在 cebianPanel 面板的 box 下面（文字以后被改也不会漏）。
    /// 注意不能只判断「文字包含侧边栏」：入口按钮 cebianBtn 是纯图片按钮，误判会把面板打开逻辑抢掉。
    /// </summary>
    private static bool IsSidebarButton(Button btn)
    {
        // 关闭按钮必须排除：它和「前往侧边栏」按钮是兄弟节点，都挂在 cebianPanel/box 下面，
        // 之前按「父节点叫 box」判断，结果把 close 也当成了跳转按钮，
        // 现场表现就是「点右上角 X 也跳到侧边栏」。
        if (btn.name.IndexOf("close", System.StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return false;
        }

        Text label = btn.GetComponentInChildren<Text>(true);
        if (label != null && !string.IsNullOrEmpty(label.text) && label.text.Trim() == ButtonText)
        {
            return true;
        }

        // 兜底：只认 cebianPanel/box/go 这一个节点，不再用「父节点是 box」这种宽泛条件
        return btn.name == "go" && GetPath(btn.transform).Contains(PanelName + "/");
    }

    private static string GetPath(Transform t)
    {
        string path = t.name;
        Transform p = t.parent;
        while (p != null)
        {
            path = p.name + "/" + path;
            p = p.parent;
        }

        return path;
    }
}
