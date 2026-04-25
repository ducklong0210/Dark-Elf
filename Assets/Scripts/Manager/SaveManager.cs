using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class SaveManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerPrefs.SetInt("age",8);
       Debug.Log( PlayerPrefs.GetInt("age") );
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
