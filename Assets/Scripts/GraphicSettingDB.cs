using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class GraphicSettingDB : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown _dropdown;
    // Start is called before the first frame update
    private void Awake()
    {
        _dropdown = GetComponent<TMP_Dropdown>();
    }
    void Start()
    {

        _dropdown.onValueChanged.AddListener(OnSelectGraphic);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnSelectGraphic(int index)
    {
     
        QualitySettings.SetQualityLevel(index, true);
        _dropdown.value = index;

        var currentPipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (currentPipeline)
        {
            switch (index)
            {
                case 0:

                    currentPipeline.renderScale = 0.25f;
                    Debug.Log("dang chon low");
                    break;
                case 1:
                    currentPipeline.renderScale = 0.5f;
                    Debug.Log("dang chon normal");
                    break;
                case 2:
                    currentPipeline.renderScale = 1;
                    Debug.Log("dang chon high");
                    break;
            }
        }
    }
}
