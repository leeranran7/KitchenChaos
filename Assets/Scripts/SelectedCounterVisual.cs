using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectedCounterVisual : MonoBehaviour
{
    [SerializeField] private BaseCounter BaseCounter;
    [SerializeField] private GameObject[] visualGameObjectArray;
    private void Start()
    {
        Player.Instance.OnSeletedCounterChanged += Instance_OnSeletedCounterChanged; 

    }

    private void Instance_OnSeletedCounterChanged(object sender, Player.OnSeletedCounterChangedEventArgs e)
    {
        if (e.seletedCounter == BaseCounter)
        { Show(); }
        else { Hide(); }
    }
    private void Show()
    {
        foreach (GameObject visualGameObject in visualGameObjectArray) {
            visualGameObject.SetActive(true);
        }

    }

    private void Hide()
    {
        foreach (GameObject visualGameObject in visualGameObjectArray)
        {
            visualGameObject.SetActive(false);
        }
    }
}
