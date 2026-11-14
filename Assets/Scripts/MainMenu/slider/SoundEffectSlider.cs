using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEffectSlider : SliderBase
{
    protected override void Onchange(float amount)
    {
        deafaultMusic = SoundManager.Instance.SetSFXGame(amount);
        _slider.value = deafaultMusic;
    }


    protected override void Start()
    {
        base.Start();   

        _slider.value = SoundManager.Instance.SetSFXGame(deafaultMusic);
    }
}
