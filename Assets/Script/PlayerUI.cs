using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    public Slider PlayerHPSlider;

    public PlayerStateManager PlayerStateManager;

    public PlayerSkillManager PlayerSkillManager;

    public List<GameObject> SkillUI = new List<GameObject>();


    public Image[] skillSlots; // UI中对应的技能槽位

    void Start()
    {
        PlayerHPSlider.maxValue = PlayerStateManager.MaxHP;

        ShopManager.money = 1;
    }

    public void UpdateSkillCooldown(int slotIndex, float remaining, float total)
    {
        if (slotIndex >= skillSlots.Length) return;

        Image cooldownOverlay = skillSlots[slotIndex].transform.GetChild(0).GetComponent<Image>();
        cooldownOverlay.fillAmount = total > 0 ? remaining / total : 0;

        Text cooldownText = skillSlots[slotIndex].transform.GetChild(1).GetComponent<Text>();
        cooldownText.text = remaining > 0 ? Mathf.Ceil(remaining).ToString() : "";
    }


    // Start is called before the first frame update


    // Update is called once per frame
    void Update()
    {
        PlayerHPSlider.value = PlayerStateManager.HP;
    }

    public void UpdateSkillUI()
    {
        if (PlayerSkillManager.ExistingSkills.Count > 0)
        {
            for (int i = 0; i < PlayerSkillManager.ExistingSkills.Count ; i++)
            {
                if (PlayerSkillManager.ExistingSkills[i] != null && i < SkillUI.Count)
                {
                    SkillUI[i].transform.GetChild(1).GetComponent<Image>().sprite = Resources.Load<Sprite>("Image/"+PlayerSkillManager.ExistingSkills[i].skillIcon);
                }
            }
        }
    } 
}
