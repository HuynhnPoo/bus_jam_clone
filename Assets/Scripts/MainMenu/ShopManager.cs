using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{

    [SerializeField] public GameObject MyPanel;
    [SerializeField] public GameObject OtherPanel;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ChangePanel(bool isItemPanel)
    {
        MyPanel.SetActive(isItemPanel);
        OtherPanel.SetActive(!isItemPanel);
    }

    public void Buy(PowerupItemSO item)
    {
        int currentQuantity = PlayerPrefs.GetInt(item.BoostType.ToString(), 0); //lấy sô lượng hiện tại
        if (currentQuantity > 5 || GameManager.Instance.totalCoin < item.price)
        {
            Debug.LogWarning("<color=yellow> lỗi có thể số lượng đầy hoặc không đủ tiền " + currentQuantity + "</color>"); return;
        }// nếu mà quấ  5 thì sẽ dung lại

        GameManager.Instance.totalCoin -= item.price;
        PlayerPrefs.SetInt(Constans.coinSaveKey, GameManager.Instance.totalCoin);

        PlayerPrefs.SetInt(item.BoostType.ToString(), currentQuantity + item.amount); //tăng số lượng
        PlayerPrefs.Save();

        Debug.Log("mua vat pham thanh cong");
    }

    void Watch()
    {

    }
}
