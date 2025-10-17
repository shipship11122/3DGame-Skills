using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartUI : MonoBehaviour
{
    public Button btn1;

    public Button btn2;
    // Start is called before the first frame update
    void Start()
    {
        btn1.onClick.AddListener(() =>
        {
            SceneManager.LoadSceneAsync("S1");
        });

        btn2.onClick.AddListener(() =>
        {
            SceneManager.LoadSceneAsync("S2");
        });

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
