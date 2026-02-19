using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class UpgradeButtonUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Button button;

    private Upgrade upgrade;
    private UpgradeSystem system;
    private TooltipUI tooltip;

    private void Awake()
    {
        button = GetComponent<Button>();
    }


    public void Setup(Upgrade up, UpgradeSystem sys, TooltipUI tip)
    {
        upgrade = up;
        system = sys;
        tooltip = tip;

        GetComponent<Image>().sprite = up.icon;

        button.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        system.BuyUpgrade(upgrade, gameObject);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        tooltip.Show(upgrade, transform as RectTransform);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        tooltip.Hide();
    }
}