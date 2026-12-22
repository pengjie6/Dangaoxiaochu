using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 侧边栏引导弹窗。
/// 只做一件事：玩家点「前往侧边栏」→ 调 tt.navigateToScene({scene:"sidebar"}) 进入抖音侧边栏。
/// 不发奖、不做 24 小时次数限制、不写 PlayerPrefs。
/// </summary>
public class AdSliderBar : MonoBehaviour
{
    private static AdSliderBar instance;

    [SerializeField] private Button btnClose;
    [SerializeField] private Button btnConfirm;

    // 预制体里原来的「奖励展示」区域。现在不发奖，这里始终保持隐藏，
    // 保留字段只是为了不动预制体，避免出现「有奖励图但领不到」的误导。
    [SerializeField] private GameObject awardPanel;

    public static void Show()
    {
        if (instance == null)
        {
            GameObject prefab = Resources.Load<GameObject>("AdSliderBar");
            if (prefab == null)
            {
                Debug.LogError("AdSliderBar 预制体未找到，请确保其位于 Resources 文件夹中。");
                return;
            }

            GameObject go = Instantiate(prefab);
            instance = go.GetComponent<AdSliderBar>();
            if (instance == null)
            {
                Debug.LogError("AdSliderBar 脚本未附加到预制体上，请检查预制体设置。");
                Destroy(go);
                return;
            }
        }

        instance.gameObject.SetActive(true);
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        if (this.btnClose != null)
        {
            this.btnClose.onClick.AddListener(this.OnClose);
        }
        else
        {
            Debug.LogError("[侧边栏] 弹窗的关闭按钮 btnClose 没有赋值");
        }

        if (this.btnConfirm != null)
        {
            this.btnConfirm.onClick.AddListener(this.OnConfirm);
        }
        else
        {
            Debug.LogError("[侧边栏] 弹窗的『前往侧边栏』按钮 btnConfirm 没有赋值，点击不会有任何反应");
        }

        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (this.awardPanel != null)
        {
            this.awardPanel.SetActive(false);
        }
    }

    private void OnClose()
    {
        this.gameObject.SetActive(false);
    }

    private void OnConfirm()
    {
        Debug.Log("[侧边栏] 点击『前往侧边栏』");
        // 屏幕上也给一行反馈：开发者工具里接口可能既不跳转也不回调，
        // 有这行提示才能区分「点击没被接收到」和「收到了但平台不响应」。
        SidebarDiagnostics.Tip("已收到点击，正在请求侧边栏…");

        if (AdManager.Instance == null)
        {
            Debug.LogError("[侧边栏] 场景里找不到 AdManager，无法跳转");
            SidebarDiagnostics.Tip("找不到 AdManager，无法跳转");
            return;
        }

        AdManager.Instance.NavigateToScene(
            () => Debug.Log("[侧边栏] 已请求跳转，宿主正在进入侧边栏"),
            err => Debug.LogError($"[侧边栏] 跳转失败：{err}"));
    }
}
