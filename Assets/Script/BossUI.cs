using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossUI : MonoBehaviour
{
    public BossStateManager BossStateManager;

    public Slider Slider;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (BossStateManager.maxHP > 1)
        {
            Slider.maxValue = BossStateManager.maxHP;
        }


        if (BossStateManager.HP > 0)
        {
            Slider.value = BossStateManager.HP;
        }



    }
}
