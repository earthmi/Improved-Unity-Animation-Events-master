using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnStartBite()
    {
        Debug.Log($"开始咬拉");
    }
    
    public void OnBite()
    {
        Debug.Log($"咬拉");
    }
    public void OnEndBite()
    {
        Debug.Log($"咬人结束拉");
    }
}
