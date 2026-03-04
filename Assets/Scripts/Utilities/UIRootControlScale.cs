using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIRootControlScale : MonoBehaviour
{
    [SerializeField] CanvasScaler[] canvasScalers;
    public float rate;
    // Start is called before the first frame update
    void Start()
    {
        rate = 2142.0f / 1336.0f;
        float currentRate = (float)Screen.width / (float)Screen.height;
        float scale = currentRate > rate ? 1:0;
        foreach(CanvasScaler e in canvasScalers)
        {
            e.matchWidthOrHeight = scale;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
