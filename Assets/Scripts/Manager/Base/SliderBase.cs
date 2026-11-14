using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class SliderBase : MonoBehaviour
{
    protected Slider _slider;
    protected float deafaultMusic = 0.7f;

    protected virtual void Awake()
    {
       _slider = GetComponent<Slider>();
    }

    // Start is called before the first frame update
   protected virtual void Start()
    {
        this.OnChangedEvent();
    }

    void OnChangedEvent() 
    {
        _slider.onValueChanged.AddListener(this.Onchange);
    }

    protected abstract void Onchange(float amount);

}
