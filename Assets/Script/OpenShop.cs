using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OpenShop : MonoBehaviour
{
    public Button Open;

    public GameObject Shop;
    // Start is called before the first frame update
    void Start()
    {
        Open.onClick.AddListener(() =>
        {
            Shop.SetActive(true);
        });
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
