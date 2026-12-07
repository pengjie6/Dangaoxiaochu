using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Btn_Side : MonoBehaviour
{
    public void Btn_SliderOnClick()
    {
        Debug.Log("[侧边栏] 打开侧边栏引导弹窗");
        AdSliderBar.Show();
    }
}
