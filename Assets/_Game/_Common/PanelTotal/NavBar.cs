using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NavBar : MonoBehaviour
{
    RectTransform rect;
    [SerializeField] List<NavBarItem> navBarItems;
    [SerializeField] Transform selector;
    [SerializeField] RectTransform selectorRect;
    NavBarItem selectedItem;
    float selectedWidth;
    float nonSelectedWidth;

    void Start()
    {
        SetUp();
        FirstSelect();
    }

    void SetUp()
    {
        SetUpSelector();
        SetUpButton();
    }

    void SetUpSelector()
    {
        rect = GetComponent<RectTransform>();
        selectedWidth = (rect.rect.width / 5) + 100;
        nonSelectedWidth = (rect.rect.width / 5) - 25;
        selectorRect.sizeDelta = new Vector2(selectedWidth, selectorRect.sizeDelta.y);
    }

    void SetUpButton()
    {
        for (int i = 0; i < navBarItems.Count; i++)
        {
            int index = i;
            navBarItems[i].SetupButton(() => { SelectNavItem(index); });
        }
    }

    void FirstSelect()
    {
        SelectNavItem(2);
    }

    void SelectNavItem(int index)
    {
        if (index < 0 || index >= navBarItems.Count || navBarItems[index] == null) return;
        if (selectedItem == navBarItems[index]) return;
        if(selectedItem != null)
        {
            selectedItem.OnDeselect();
        }
        selectedItem = navBarItems[index];
        selectedItem.OnSelect();
        for (int i = 0; i < navBarItems.Count; i++)
        {
            if(i != index)
            {
                navBarItems[i].rectTransform.sizeDelta = new Vector2(nonSelectedWidth, selectedItem.rectTransform.sizeDelta.y);
            }
        }
        selectedItem.rectTransform.sizeDelta = new Vector2(selectedWidth, selectedItem.rectTransform.sizeDelta.y);
    }

    // Update is called once per frame
    void Update()
    {
        if (selectedItem == null || selectedItem.position == null) return;
        selector.position = selectedItem.position.position;
    }

    /// <summary>
    /// 外部（比如从面包店/商店返回主界面）强制把导航条选中态切回某一项。
    /// 默认主界面是第 3 个（索引 2，FirstSelect 用的也是它）。
    /// </summary>
    public void SelectIndex(int index)
    {
        SelectNavItem(index);
    }

    public const int MainScreenIndex = 2;
}
