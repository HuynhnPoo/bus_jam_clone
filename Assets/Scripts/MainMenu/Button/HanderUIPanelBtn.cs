using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HanderUIPanelBtn : ButtonBase
{
    public enum PanelType { Setting, Shop,Daily_Login }
    public PanelType panel;
    private GameObject panelGO;
    private RectTransform panelRectTrans;

    protected override void OnClick()
    {
        switch (panel)
        {
            case PanelType.Shop:
                StatusButton(UIManager.Instance.Second_UIGO);
                break;
            case PanelType.Setting:
                StatusButton(UIManager.Instance.ThirdUI_GO);
                break; 
            case PanelType.Daily_Login:
                StatusButton(UIManager.Instance.FourUI_GO);
                break;
        }
    }

    void StatusButton(GameObject GO)
    {
        panelGO = GO;
        panelRectTrans = panelGO.transform.GetChild(0).GetComponent<RectTransform>();
        if (panelGO.activeSelf)
        {
            panelRectTrans.HidePopup(0.5f, Ease.Flash, () =>
            {
                panelGO.SetActive(false);
            });
        }
        else
        {
            panelGO.SetActive(true);
            panelRectTrans.ShowPopup(0.5f); // thực hiện bật popup
        }
    }

}
