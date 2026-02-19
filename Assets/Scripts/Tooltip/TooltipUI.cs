using TMPro;
using UnityEngine;

public class TooltipUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI insideText;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void Show(Upgrade upgrade, RectTransform buttonTransform)
    {
        gameObject.SetActive(true);

        insideText.text =upgrade.name +"\n" + upgrade.description +"\nCost: " + upgrade.cost;

        RectTransform tooltipRect = GetComponent<RectTransform>();

        Vector3[] corners = new Vector3[4];
        buttonTransform.GetWorldCorners(corners);

        Vector3 topRight = corners[2];

        tooltipRect.position = topRight + new Vector3(-440f, -20f, 0f);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
