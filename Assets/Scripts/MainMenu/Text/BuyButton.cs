using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuyButton : ButtonBase
{
    //private PowerUpBase powerUp;
    [SerializeField] private PowerupItemSO _powerupItemSO;

    [SerializeField] private ShopManager _shopManager;


    private void OnEnable()
    {
        this._shopManager = GetComponentInParent<ShopManager>(true);
    }
    public void SetPowerupSO(PowerupItemSO powerupItemSO)
    {
        this._powerupItemSO = powerupItemSO;
    }

    protected override void OnClick()
    {
        // powerUp.AddQuantity();
        this._shopManager.Buy(_powerupItemSO);
    }


}
