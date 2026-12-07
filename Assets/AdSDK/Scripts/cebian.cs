// TTSDK 仅在抖音小游戏（WebGL 真机）环境可用：ttsdk.dll 在编辑器平台是禁用导入的，
// 所以在编辑器里直接 using TTSDK 会编译不过。
// 这里只把「TTSDK 相关代码」放进条件编译，类本身始终存在，
// 否则编辑器里找不到 cebian 这个类，就会出现「无法添加脚本组件 'cebian'」。
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_WEBGL && !UNITY_EDITOR
using TTSDK;
using TTSDK.UNBridgeLib.LitJson;
#endif

public class cebian : MonoBehaviour
{
    [Header("前往侧边栏按钮")]
    [Tooltip("点击后跳转到抖音侧边栏（仅在抖音小游戏真机环境生效）")]
    public Button btn_Go;

    private void Start()
    {
        if (btn_Go == null)
        {
            Debug.LogWarning("[cebian] btn_Go 未赋值，侧边栏按钮不会响应点击。");
            return;
        }

        // 先移除再添加，避免重复挂载时重复注册
        btn_Go.onClick.RemoveListener(NavigateToSideBar);
        btn_Go.onClick.AddListener(NavigateToSideBar);
    }

    private void OnDestroy()
    {
        if (btn_Go != null)
        {
            btn_Go.onClick.RemoveListener(NavigateToSideBar);
        }
    }

    /// <summary>
    /// 跳转到侧边栏。
    /// 编辑器/非 WebGL 平台下只打印日志，保证脚本可以正常挂载和调试 UI。
    /// </summary>
    public void NavigateToSideBar()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try
        {
            var data = new JsonData
            {
                ["scene"] = "sidebar",
            };
            TT.NavigateToScene(data, () =>
            {
                Debug.Log("navigate to scene success");
            }, () =>
            {
                Debug.Log("navigate to scene complete");
            }, (errCode, errMsg) =>
            {
                Debug.Log($"navigate to scene error, errCode:{errCode}, errMsg:{errMsg}");
            });
        }
        catch (System.Exception e)
        {
            Debug.LogError("跳转到侧边栏异常: " + e.Message);
        }
#else
        Debug.Log("[cebian] 侧边栏跳转仅在抖音小游戏真机（WebGL）环境生效，当前平台已跳过。");
#endif
    }
}
