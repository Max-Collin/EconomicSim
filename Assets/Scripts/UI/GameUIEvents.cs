using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
public class GameUIEvents : MonoBehaviour
{
    private UIDocument document;
    private Button priceButton;
    private VisualElement priceMenu;
    private ScrollView _priceScrollView;

    [SerializeField] private List<Products> productList;

    private void Awake()
    {
        document = GetComponent<UIDocument>();
        priceButton = document.rootVisualElement.Q<Button>("PriceButton");
        priceMenu = document.rootVisualElement.Q<VisualElement>("PriceMenu");
        _priceScrollView = document.rootVisualElement.Q<ScrollView>("PriceScrollView");
        priceButton.RegisterCallback<ClickEvent>(OnPriceButtonClicked);
    }

    private void Start()
    {
        SetProductTable(2 , true);
    }

    private void OnDisable()
    {
        priceButton.UnregisterCallback<ClickEvent>(OnPriceButtonClicked);
    }

    private void OnPriceButtonClicked(ClickEvent clickEvent){
        Debug.Log("OnPriceButtonClicked");
        bool isHidden = priceMenu.resolvedStyle.display == DisplayStyle.None;
        priceMenu.style.display = isHidden ? DisplayStyle.Flex : DisplayStyle.None;
    }

    private void SetProductTable(int sortType, bool descending = false)
    {
        if(productList == null) return;
        
        int dir = descending ? -1 : 1;
        
        productList.Sort((a, b) =>
        {
            int result = sortType switch
            {
                0 => string.Compare(a.productName, b.productName, System.StringComparison.OrdinalIgnoreCase),
                1 => a.productPrice.CompareTo(b.productPrice),
                2 => a.supply.CompareTo(b.supply),
                3 => a.demand.CompareTo(b.demand),
                _ => string.Compare(a.productName, b.productName, System.StringComparison.OrdinalIgnoreCase)
            };

            return result * dir;
        });
        
        RebuildScrollViewRows();
    }
    
    
    
    private void RebuildScrollViewRows()
    {
        if (_priceScrollView == null)
            return;

        _priceScrollView.Clear();

        foreach (Products item in productList)
        {
            var row = new VisualElement();
            row.AddToClassList("price-row"); // Style in USS (flex-direction: row)

            var nameLabel = new Label(item.productName);
            nameLabel.AddToClassList("col-product");

            var priceField = new FloatField { value = item.productPrice };
            priceField.AddToClassList("col-price");
            priceField.RegisterValueChangedCallback(evt => item.productPrice = evt.newValue);

            var supplyLabel = new Label(item.supply.ToString("0.##"));
            supplyLabel.AddToClassList("col-stat");

            var demandLabel = new Label(item.demand.ToString("0.##"));
            demandLabel.AddToClassList("col-stat");

            row.Add(nameLabel);
            row.Add(priceField);
            row.Add(supplyLabel);
            row.Add(demandLabel);

            _priceScrollView.Add(row);
        }
    }
}
