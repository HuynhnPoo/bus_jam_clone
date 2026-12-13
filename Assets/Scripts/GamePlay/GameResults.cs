using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameResults : MonoBehaviour
{
    [SerializeField] private GameObject[] _wonParticles;
    //   private bool _isGameOverNotified = false;
    private bool _canUseFirst = true;
    //private void Awake()
    //{
    //    tre
    //}
    private void OnEnable()
    {
        EventManager.Subscribe(EventGameType.GameWon, OnActiveParticleWon);
    }

    private void OnDisable()
    {
        EventManager.UnSubscribe(EventGameType.GameWon, OnActiveParticleWon);
    }




    public void OnActiveParticleWon()
    {
        _wonParticles[0].SetActive(true);
        _wonParticles[1].SetActive(true);
    }
    // Start is called before the first frame update
    void Start()
    {
        //_canUseFirst = true;
    }


    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            // GameManager.isGameOver = true;
             GameManager.isWon = true;
        }

        Debug.Log("hien thi"+ GameManager.isGameOver +" "+GameManager.isWon+" "+_canUseFirst);
        if (GameManager.isGameOver && _canUseFirst)
        {
            _canUseFirst = false;
            EventManager.Notify(EventGameType.GameOver);
        }
        if (GameManager.isWon && _canUseFirst)
        {
            _canUseFirst = false;
            EventManager.Notify(EventGameType.GameWon);
        }

        //if (GameManager.Instance.LinePperson.Count == 0 && GameManager.Instance.CurrentVehicle.Count==0)
        //{
        //    GameManager.isWon = true;
        //}
    }
}
