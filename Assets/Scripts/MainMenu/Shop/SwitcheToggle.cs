using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SwitcheToggle : MonoBehaviour
{
    private Toggle toggle;

    [SerializeField] private RectTransform posCheckMark;
    [SerializeField] private Image backgoundImg;
    //[SerializeField] private Toggle toggle;
    [SerializeField] private Sprite offSprite; // Hình nền khi tắt
    [SerializeField] private Sprite onSprite;  // Hình nền khi bật

    [Range(-50,50)]
    [SerializeField] private float offsetPositionX = 25f; // Tọa độ X khi tắt (bên trái)
   // [SerializeField] private float onPositionX = 25f;


    // Start is called before the first frame update
    void Start()
    {
        toggle = GetComponent<Toggle>();
        HanderVisual(toggle.isOn);

        toggle.onValueChanged.AddListener(OnToggleChanged);
    }

    public void OnToggleChanged(bool isOn)
    {
        HanderVisual(isOn);
#if UNITY_ANDROID || UNITY_IOS
       if (isOn)
            Handheld.Vibrate();  //bật rung 
#endif

    }

    void HanderVisual(bool isOn)
    {
        float targetX = isOn ? offsetPositionX : -offsetPositionX;
        Vector2 newPos = posCheckMark.anchoredPosition;
        newPos.x = targetX;
        posCheckMark.anchoredPosition = newPos;

        backgoundImg.sprite = isOn ? onSprite : offSprite;
    }
    
}
