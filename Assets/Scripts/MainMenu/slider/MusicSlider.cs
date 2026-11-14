using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicSlider : SliderBase
{
    protected override void Onchange(float amount)
    {
        deafaultMusic = SoundManager.Instance.SetMusicGame(amount);
        _slider.value = deafaultMusic;
    }

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        _slider.value = SoundManager.Instance.SetMusicGame(deafaultMusic);
    }


    // Update is called once per frame
    void Update()
    {

    }
}
