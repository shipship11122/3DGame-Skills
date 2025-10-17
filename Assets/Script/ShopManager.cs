using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    public static int money;

    public PlayerSkillManager skillManager;

    public List<SkillJsonData> ShopList = new List<SkillJsonData>();

    public List<GameObject> prefabObj = new List<GameObject>(); 

    public PlayerUI playerUI;

    public Button CloseUI;

    public GameObject Prefab;

    public GameObject SV;

    public Text Money;

    // Start is called before the first frame update
    void Start()
    {

    }

    private void OnEnable()
    {



        LoadSkillData();

        CloseUI.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });

        UpdateShopUI();

        Money.text = money.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        Money.text = money.ToString();
    }

    public void UpdateShopUI()
    {
        // 清空旧对象
        foreach (var item in prefabObj)
        {
            Destroy(item.gameObject);
        }
        prefabObj.Clear();

        for (int i = 0; i < ShopList.Count; i++)
        {
            // 必须创建局部变量解决闭包问题
            int currentIndex = i; // 关键修复

            if (!skillManager.ExistingSkills.Contains(ShopList[currentIndex]))
            {
                GameObject prefab = Instantiate(Prefab, SV.transform);
                prefabObj.Add(prefab);

                // 重置变换参数
                RectTransform rt = prefab.GetComponent<RectTransform>();
                rt.localPosition = Vector3.zero;
                rt.localScale = Vector3.one;

                // 设置UI内容
                prefab.transform.GetChild(0).GetComponent<Image>().sprite =
                    Resources.Load<Sprite>("Image/" + ShopList[currentIndex].skillIcon);
      

                // 配置按钮事件
                Button buyBtn = prefab.transform.GetChild(1).GetComponent<Button>();
                buyBtn.onClick.RemoveAllListeners();
                buyBtn.onClick.AddListener(() =>
                {
                    HandlePurchase(currentIndex); // 使用局部变量
                });
            }
        }
    }

    // 新增独立处理购买的方法
    private void HandlePurchase(int index)
    {
        if (index >= ShopList.Count || index < 0) return;

        SkillJsonData selectedSkill = ShopList[index];
        if (money >= selectedSkill.price)
        {
            money -= selectedSkill.price;

            Money.text = money.ToString();
            skillManager.ExistingSkills.Add(selectedSkill);
            skillManager.SkillCoolDown.Add(0f);

            
            UpdateShopUI(); // 刷新商店
        }
    }

    private void LoadSkillData()
    {
        // 加载JSON文件
        TextAsset jsonFile = Resources.Load<TextAsset>("SkillData");
        if (jsonFile == null)
        {
            Debug.LogError("JSON文件未找到");
            return;
        }

        // 解析JSON数据
        SkillJsonWrapper wrapper = JsonUtility.FromJson<SkillJsonWrapper>(jsonFile.text);

        ShopList = wrapper.skills;
    }
}
