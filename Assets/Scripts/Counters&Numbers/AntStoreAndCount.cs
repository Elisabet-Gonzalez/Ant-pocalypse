using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AntStoreAndCount : MonoBehaviour
{
    [SerializeField]  private int antPrice;
    [SerializeField] private int basePrice;
    [SerializeField] private int antCount;
    [SerializeField] private float growth;
    [SerializeField] private LarvaeCount larvae;
    [SerializeField] private Button button;
    
    public TextMeshProUGUI priceText;
    private void Start()
    {
        UpdatePrice();
        UpdateButton();
    }

    private void Update()
    {
        UpdateButton();
    }
    public void UpdatePrice()
    {
        antPrice = Mathf.RoundToInt(basePrice * Mathf.Pow(growth, antCount));
        priceText.text = antPrice.ToString();
    }

    public void BuyAnt()
    {
        if (!larvae.EnoughLarvae(antPrice))
            return;
        larvae.SpendLarvae(antPrice);
        priceText.text = antPrice.ToString();
        antCount++;
        UpdatePrice();
        Debug.Log(antCount);

    }
    
    public int WorkerAmount()
    {
        return antCount;
    }

    public int AntAmount()
    {

    return antCount; }

    public void UpdateButton()
    {
        button.interactable = larvae.EnoughLarvae(antPrice);
    }
}
