using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UIAnimation;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PanelTotal : UIPanel
{
    public RectTransform subTopRect;
    [SerializeField] UIPanelShowUp uiPanelShowUp;
    public Transform Transform;
    [SerializeField] CanvasGroup functionCG;
    [SerializeField] CanvasGroup functionCG2;
    [SerializeField] Button playBtn;
    [SerializeField] Button settingBtn;
    [SerializeField] Button dailyBtn;
    [SerializeField] Button dailyQuestBtn;
    [SerializeField] Button spinBtn;
    [SerializeField] Button decorBtn;
    [SerializeField] Button mainGameNavBtn;
    [SerializeField] Button bakeryNavBtn;
    [SerializeField] Button decorationNavBtn;
    [SerializeField] Button shopNavBtn;
    [SerializeField] Button questNavBtn;
    
    [SerializeField] GameObject mainSceneContent;
    [SerializeField] GameObject commonContent;
    [SerializeField] GameObject mainMenuContent;
    [SerializeField] GameObject navBarContent;
    //[SerializeField] GameObject backGround;
    [SerializeField] GameObject objBlockAll;
    [SerializeField] TextMeshProUGUI txtCurrentLevel;
    [SerializeField] TextMeshProUGUI txtCurrentExp;
    //[SerializeField] Image imgNextCake;
    [SerializeField] Slider sliderLevelExp;
    [SerializeField] Slider sliderQuickTimeEvent;
    [SerializeField] Transform trsCoin;
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] CanvasGroup quickEventCanvasGroup;
    [SerializeField] List<TransitionUI> transitionUIList;

    [SerializeField] CanvasGroup backGroundCG;
    [SerializeField] GameObject backGround;
    [SerializeField] GameObject functinBar;
    [SerializeField] GameObject dailyNoti;
    [SerializeField] GameObject spinNoti;
    [SerializeField] GameObject settingNoti;
    [SerializeField] GameObject bakeryNoti;
    [SerializeField] GameObject questNoti;
    [SerializeField] GameObject objQuickTimeEvents;

    [SerializeField] TextMeshProUGUI txtCountCake;
    [SerializeField] TextMeshProUGUI txtTime;

    // 侧边栏引导按钮 / 看广告领金币按钮：只在「主菜单 - 主界面」这一屏显示
    GameObject cebianBtn;
    GameObject jiliBtn;

    int showingCake = -1;
    public override void Awake()
    {
        panelType = UIPanelType.PanelTotal;
        base.Awake();
        EventManager.AddListener(EventName.ChangeExp.ToString(), ChangeExp);
        EventManager.AddListener(EventName.AddCakeCard.ToString(), CheckNoti);
        //backGround = UIManager.instance.backGround;
        CheckSubScreenObstacleBase();
        Invoke("InitCakeDecor", 0.25f);
    }

    public void CheckNoti()
    {
        dailyNoti.SetActive(ProfileManager.Instance.playerData.playerResourseSave.IsHasDailyReward());
        spinNoti.SetActive(ProfileManager.Instance.playerData.playerResourseSave.IsHasFreeSpin());
        questNoti.SetActive(ProfileManager.Instance.playerData.questDataSave.CheckShowNoticeQuest());
        //settingNoti.SetActive(ProfileManager.Instance.playerData.cakeSaveData.HasCakeUpgradeable() &&
        //    GameManager.Instance.playing);
        settingNoti.SetActive(false);
        bakeryNoti.SetActive(ProfileManager.Instance.playerData.cakeSaveData.HasCakeUpgradeable());
        if(UIManager.instance.panelGamePlay != null)
        {
            UIManager.instance.panelGamePlay.CheckNoti();
        }
    }

    void CheckSubScreenObstacleBase()
    {
        if (subTopRect == null)
        {
            return;
        }
        float screenRatio = (float)Screen.height / (float)Screen.width;
        if (screenRatio > 2.1f) // Now we got problem 
        {
            subTopRect.sizeDelta = new Vector2(0, -100);
            subTopRect.anchoredPosition = new Vector2(0, -50);
        }
        else
        {
            subTopRect.sizeDelta = new Vector2(0, 0);
            subTopRect.anchoredPosition = new Vector2(0, 0);
        }
    }

    float currentExp = 0;
    float currentValue = 0;
    int currentLevel;
    bool isChangeLevel;
    private void ChangeExp()
    {
        if (currentLevel != ProfileManager.Instance.playerData.playerResourseSave.currentLevel)
        {
            currentExp = sliderLevelExp.maxValue;
            isChangeLevel = true;
        }
        else
        {
            isChangeLevel = false;
            currentExp = ProfileManager.Instance.playerData.playerResourseSave.currentExp;
            sliderLevelExp.maxValue = ProfileManager.Instance.playerData.playerResourseSave.GetMaxExp();
        }

        currentValue = sliderLevelExp.value;
        DOVirtual.Float(currentValue, currentExp, 1f, (value) => {
            sliderLevelExp.value = value;
            txtCurrentExp.text = (int)value + "/" + sliderLevelExp.maxValue;
        }).OnComplete(() => {
            if (isChangeLevel)
            {
                sliderLevelExp.value = 0;
                sliderLevelExp.maxValue = ProfileManager.Instance.playerData.playerResourseSave.GetMaxExp();
                txtCurrentExp.text = 0 + "/" + sliderLevelExp.maxValue;
                currentLevel = ProfileManager.Instance.playerData.playerResourseSave.currentLevel;
                ChangeLevel();
            }
        });
    }
    LevelData levelData;
    private void ChangeLevel()
    {

        txtCurrentLevel.text = ProfileManager.Instance.playerData.playerResourseSave.currentLevel.ToString();
        //levelData = ProfileManager.Instance.dataConfig.levelDataConfig.GetLevel(ProfileManager.Instance.playerData.playerResourseSave.currentLevel);
        //if (levelData.cakeUnlockID != -1)
        //{
        //    imgNextCake.gameObject.SetActive(true);
        //    imgNextCake.sprite = ProfileManager.Instance.dataConfig.spriteDataConfig.GetCakeSprite(levelData.cakeUnlockID);
        //}
        //else { 
        //    imgNextCake.gameObject.SetActive(false);
        //}
    }

    void Start()
    {
        playBtn.onClick.AddListener(PlayGame);
        settingBtn.onClick.AddListener(ShowPanelSetting);
        dailyBtn.onClick.AddListener(ShowPanelDailyReward);
        dailyQuestBtn.onClick.AddListener(ShowPanelDailyQuest);
        spinBtn.onClick.AddListener(ShowPanelSpin);
        decorBtn.onClick.AddListener(ShowPanelTest);
        mainGameNavBtn.onClick.AddListener(() => ClickNavItem("主界面", mainGameNavBtn, UIManager.instance.ShowPanelTotalContent, true));
        bakeryNavBtn.onClick.AddListener(() => ClickNavItem("面包店", bakeryNavBtn, UIManager.instance.ShowPanelBakery, false));
        decorationNavBtn.onClick.AddListener(() => ClickNavItem("装饰", decorationNavBtn, UIManager.instance.ShowPanelDecorations, false));
        shopNavBtn.onClick.AddListener(() => ClickNavItem("商店", shopNavBtn, UIManager.instance.ShowPanelShop, false));
        questNavBtn.onClick.AddListener(() => ClickNavItem("任务/充值", questNavBtn, UIManager.instance.ShowPanelTopUp, false));
        confirmBuyBtn.onClick.AddListener(OnConfirmShowAds);
        confirmCloseBtn.onClick.AddListener(CloseConfirmShowAds);

        currentLevel = ProfileManager.Instance.playerData.playerResourseSave.currentLevel;
        ChangeLevel();
        ChangeExp();
        CheckNoti();
        RefreshFloatingButtons();
    }

    /// <summary>
    /// 导航条点击统一入口：切面板 + 背景/功能栏状态 + 同步导航条选中态。
    /// 每条点击都打日志，方便区分「按钮没点到」和「点到了但面板没打开」。
    /// </summary>
    void ClickNavItem(string label, Button navBtn, Action openPanel, bool isMainScreen)
    {
        Debug.Log($"[导航] 点击 {label}");

        if (openPanel == null)
        {
            Debug.LogError($"[导航] {label} 没有绑定打开方法");
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.audioManager != null)
        {
            GameManager.Instance.audioManager.PlaySoundEffect(SoundId.SFX_UIButton);
        }

        openPanel.Invoke();
        ShowBGCanvasGroup(isMainScreen);
        functinBar.SetActive(isMainScreen);

        NavBarItem navItem = navBtn != null ? navBtn.GetComponent<NavBarItem>() : null;
        if (navItem != null)
        {
            navItem.ButtonOnClick();
        }
        else
        {
            Debug.LogWarning($"[导航] {label} 的按钮上找不到 NavBarItem，导航条选中态不会更新");
        }
    }

    Coroutine bgFadeRoutine;

    /// <summary>
    /// 背景 / 功能栏淡入淡出。
    /// 原来用 DOTween 的 CanvasGroup.DOFade，但在抖音小游戏 wasm 包里会踩到
    /// TweenSettingsExtensions_SetTarget&lt;T&gt;_gshared 的空函数指针
    /// （报 null function or function signature mismatch，主循环直接 halting，
    /// 之后所有按钮点击都失效，包括「前往侧边栏」）。这里改成自写协程，绕开 DOTween 泛型路径。
    /// </summary>
    void ShowBGCanvasGroup(bool show)
    {
        if (bgFadeRoutine != null)
        {
            StopCoroutine(bgFadeRoutine);
            bgFadeRoutine = null;
        }

        if (!isActiveAndEnabled)
        {
            SetCanvasGroupAlpha(backGroundCG, show ? 1f : 0f);
            SetCanvasGroupAlpha(functionCG, show ? 1f : 0f);
            SetCanvasGroupAlpha(functionCG2, show ? 1f : 0f);
            return;
        }

        bgFadeRoutine = StartCoroutine(FadeCanvasGroupsRoutine(show));
    }

    IEnumerator FadeCanvasGroupsRoutine(bool show)
    {
        float bgDuration = show ? 0.1f : 0.5f;
        float fnDuration = 0.15f;

        float bgFrom = GetCanvasGroupAlpha(backGroundCG);
        float fnFrom = GetCanvasGroupAlpha(functionCG);
        float fn2From = GetCanvasGroupAlpha(functionCG2);
        float bgTo = show ? 1f : 0f;
        float fnTo = show ? 1f : 0f;

        float elapsed = 0f;
        float total = Mathf.Max(bgDuration, fnDuration);

        while (elapsed < total)
        {
            elapsed += Time.deltaTime;
            SetCanvasGroupAlpha(backGroundCG, Mathf.Lerp(bgFrom, bgTo, bgDuration <= 0f ? 1f : Mathf.Clamp01(elapsed / bgDuration)));
            float k = fnDuration <= 0f ? 1f : Mathf.Clamp01(elapsed / fnDuration);
            SetCanvasGroupAlpha(functionCG, Mathf.Lerp(fnFrom, fnTo, k));
            SetCanvasGroupAlpha(functionCG2, Mathf.Lerp(fn2From, fnTo, k));
            yield return null;
        }

        SetCanvasGroupAlpha(backGroundCG, bgTo);
        SetCanvasGroupAlpha(functionCG, fnTo);
        SetCanvasGroupAlpha(functionCG2, fnTo);
        bgFadeRoutine = null;
    }

    static float GetCanvasGroupAlpha(CanvasGroup group)
    {
        return group != null ? group.alpha : 0f;
    }

    static void SetCanvasGroupAlpha(CanvasGroup group, float alpha)
    {
        if (group != null)
        {
            group.alpha = alpha;
        }
    }

    public void ShowMainSceneContent(bool show)
    {
        mainSceneContent.gameObject.SetActive(show);
        RefreshFloatingButtons();
    }

    /// <summary>
    /// 同步「侧边栏」和「看广告领奖励」两个悬浮按钮的显隐。
    /// 这两个按钮是 Canvas 的直接子物体，不属于 PanelTotal 预制体，
    /// 所以这里按名字在自己的父节点（Canvas）上查找并缓存引用，避免拖拽引用。
    /// </summary>
    public void RefreshFloatingButtons()
    {
        // 只在主菜单的主界面（蛋糕 + 开始按钮这一屏）显示：
        // 进入游戏（playing=true）、或切到面包店/商店/装饰/充值标签（mainSceneContent 关闭）时都隐藏
        bool show = GameManager.Instance != null
                    && !GameManager.Instance.playing
                    && (mainSceneContent == null || mainSceneContent.activeSelf);

        SetFloatingButtonsVisible(show);
    }

    void SetFloatingButtonsVisible(bool show)
    {
        CacheFloatingButtons();

        if (cebianBtn != null && cebianBtn.activeSelf != show)
        {
            cebianBtn.SetActive(show);
        }

        if (jiliBtn != null && jiliBtn.activeSelf != show)
        {
            jiliBtn.SetActive(show);
        }
    }

    void CacheFloatingButtons()
    {
        if (cebianBtn == null)
        {
            cebianBtn = FindFloatingButton("cebianBtn");
        }

        if (jiliBtn == null)
        {
            jiliBtn = FindFloatingButton("jiliBtn");
        }
    }

    GameObject FindFloatingButton(string childName)
    {
        // 先在自己的父节点（主 Canvas）上找，能找到未激活的物体
        Transform canvas = transform.parent;
        if (canvas != null)
        {
            Transform child = canvas.Find(childName);
            if (child != null)
            {
                return child.gameObject;
            }
        }

        // 兜底：层级被调整过时按名字全局找（只能找到激活中的物体）
        return GameObject.Find(childName);
    }

    void PlayGame()
    {
        GameManager.Instance.audioManager.PlaySoundEffect(SoundId.SFX_UIButton);
        GameManager.Instance.cameraManager.FirstCamera();
        GameManager.Instance.cameraManager.OpenMainCamera();
        //GameManager.Instance.PlayGame();
        navBarContent.SetActive(false);
        mainMenuContent.SetActive(false);
        backGround.SetActive(false);
        functinBar.SetActive(false);
        CheckNoti();
        UIManager.instance.ShowPanelLoading();
        DOVirtual.DelayedCall(2.5f, GameManager.Instance.PlayGame);

        // 进入游戏后这两个悬浮按钮不再显示（playing 要到 2.5 秒后才置 true，这里直接隐藏）
        SetFloatingButtonsVisible(false);
    }

    public void BackToMenu()
    {
        navBarContent.SetActive(true);
        mainMenuContent.SetActive(true);
        backGround.SetActive(true);
        functinBar.SetActive(true);
        ShowBGCanvasGroup(true);

        // 从面包店/商店等子页面返回时，把导航条高亮切回「主界面」，
        // 否则主界面内容回来了、高亮还停在别的页签上，看着像切不过去。
        NavBar navBar = navBarContent.GetComponentInChildren<NavBar>(true);
        if (navBar != null)
        {
            navBar.SelectIndex(NavBar.MainScreenIndex);
        }

        RefreshFloatingButtons();
    }

    void ShowPanelSetting()
    {
        GameManager.Instance.audioManager.PlaySoundEffect(SoundId.SFX_UIButton);
        UIAnimationController.BtnAnimZoomBasic(settingBtn.transform, .1f, UIManager.instance.ShowPanelSetting);
    }

    void ShowPanelDailyReward()
    {
        GameManager.Instance.audioManager.PlaySoundEffect(SoundId.SFX_UIButton);
        UIAnimationController.BtnAnimZoomBasic(dailyBtn.transform, .1f, UIManager.instance.ShowPanelDailyReward);
    }
    
    void ShowPanelDailyQuest()
    {
        GameManager.Instance.audioManager.PlaySoundEffect(SoundId.SFX_UIButton);
        UIAnimationController.BtnAnimZoomBasic(dailyQuestBtn.transform, .1f, UIManager.instance.ShowPanelDailyQuest);
    }

    void ShowPanelSpin()
    {
        GameManager.Instance.audioManager.PlaySoundEffect(SoundId.SFX_UIButton);
        UIAnimationController.BtnAnimZoomBasic(spinBtn.transform, .1f, UIManager.instance.ShowPanelSpin);
    }
    void ShowPanelTest()
    {
        GameManager.Instance.audioManager.PlaySoundEffect(SoundId.SFX_UIButton);
        UIAnimationController.BtnAnimZoomBasic(decorBtn.transform, .1f, UIManager.instance.ShowPanelCakeReward);
    }

    public Transform GetPointSlider() {
        return sliderLevelExp.handleRect.transform;
    }

    public Transform GetCoinTrs() {
        return trsCoin;
    }

    public void OpenObjBlockAll() { objBlockAll.SetActive(true); }
    public void CloseObjBlockAll() { objBlockAll.SetActive(false); }

    public void UsingItemMode()
    {
        for (int i = 0; i < transitionUIList.Count; i++)
        {
            transitionUIList[i].OnShow(false);
        }
    }

    public void OutItemMode()
    {
        for (int i = 0; i < transitionUIList.Count; i++)
        {
            transitionUIList[i].OnShow(true);
        }
    }
    private void Update()
    {
        showCakeCounter += Time.deltaTime;
        if (showCakeCounter > showCakeCoolDown)
        {
            showCakeCounter = 0;
            InitCakeDecor();
        }

        if (onQuickTimeEvent) UpdateTime();
    }

    float showCakeCoolDown = 3 * 60;
    [SerializeField] float showCakeCounter = 0;
    void InitCakeDecor()
    {
        if (GameManager.Instance.playing) return;
        int newShow = ProfileManager.Instance.playerData.cakeSaveData.GetRandomOwnedCake();
        while (newShow == showingCake)
        {
            newShow = ProfileManager.Instance.playerData.cakeSaveData.GetRandomOwnedCake();
        }
        showingCake = newShow;
        GameManager.Instance.cakeManager.cakeShowComponent.ShowSelectetCake(showingCake);
    }

    #region Ads
    [SerializeField] GameObject confirmObj;
    [SerializeField] CanvasGroup confirmCG;
    [SerializeField] Button confirmBuyBtn;
    [SerializeField] Button confirmCloseBtn;
    [SerializeField] TextMeshProUGUI desText;
    //[SerializeField] Image iconImg;
    UnityAction adsConfirmCallBack;
    public void ShowConfirm(UnityAction unityAction, string des)
    {
        adsConfirmCallBack = unityAction;

        if (confirmObj == null || confirmCG == null)
        {
            // 弹窗引用丢了就直接执行回调，避免「点了没反应」
            Debug.LogError("[广告] 确认弹窗引用为空，跳过确认直接执行");
            adsConfirmCallBack = null;
            unityAction?.Invoke();
            return;
        }

        confirmObj.SetActive(true);
        confirmCG.DOFade(1, 0.15f);
        if (desText != null) desText.text = des;
        Debug.Log($"[广告] 打开激励视频确认框：{des}");
    }

    public void CloseConfirmShowAds()
    {
        GameManager.Instance.audioManager.PlaySoundEffect(SoundId.SFX_UIButton);
        confirmCG.DOFade(0, 0.15f).OnComplete(CloseConfirmInstant);
    }

    void CloseConfirmInstant()
    {
        confirmObj.SetActive(false);
    }

    void OnConfirmShowAds()
    {
        // 先把弹窗关掉再拉起广告：广告播放期间 Time.timeScale 会被置 0，
        // 如果先播广告再关弹窗，淡出动画会卡住，广告结束后确认框会一直盖在界面上，
        // 玩家就看不到发奖结果了。
        var callback = adsConfirmCallBack;
        adsConfirmCallBack = null;

        CloseConfirmShowAds();

        if (callback != null)
        {
            callback();
        }
    }
    #endregion

    #region Quick Time Event
    public float currentCakeDone;
    float currentTime;
    bool onQuickTimeEvent;

    public void ShowQuickTimeEvent(float cakeNeedDoneOnEvent, float timeMaxEvent) {
        objQuickTimeEvents.SetActive(true);
        quickEventCanvasGroup.DOFade(1, .25f).From(0).SetEase(Ease.InOutSine);
        objQuickTimeEvents.transform.DOScale(1, .25f).From(0).SetEase(Ease.OutBack);
        sliderQuickTimeEvent.maxValue = cakeNeedDoneOnEvent;
        sliderQuickTimeEvent.value = 0;
        currentCakeDone = 0;
        onQuickTimeEvent = true;
        currentTime = timeMaxEvent;
        txtCountCake.text = "0/" + cakeNeedDoneOnEvent;
        txtTime.text = TimeUtil.ConvertFloatToString(timeMaxEvent);
    }

    public void OutTimeEvent() {
        objQuickTimeEvents.SetActive(false);
        currentCakeDone = 0;
        currentTime = 0;
        onQuickTimeEvent = false;
        GameManager.Instance.quickTimeEventManager.EndQuickTimeEvent();
    }

    public void UpdateQuickTimeEvent()
    {
        if (sliderQuickTimeEvent.maxValue == 0)
            return;
        currentCakeDone++;
        txtCountCake.text = currentCakeDone + "/" + sliderQuickTimeEvent.maxValue;
        sliderQuickTimeEvent.value = currentCakeDone;
        if (currentCakeDone >= sliderQuickTimeEvent.maxValue &&
            GameManager.Instance.quickTimeEventManager.onQuickTimeEvent)
        { 
            UIManager.instance.panelTotal.OutTimeEvent();
            GameManager.Instance.RandonReward();
            UIManager.instance.ShowPanelSelectReward();
        }
    }

    void UpdateTime() {
        currentTime -= Time.deltaTime;
        if (currentTime >= 0f) txtTime.text = TimeUtil.TimeToString(currentTime, TimeFommat.Keyword);
        if (currentTime <= 0f)
            OutTimeEvent();
    }
    #endregion
}
