using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillData : MonoBehaviour
{
    public static Dictionary<string, SkillJsonData> AllSkills = new Dictionary<string, SkillJsonData>();

    void Start()
    {
        LoadSkillData();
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

        // 清空字典并填充数据
        AllSkills.Clear();
        foreach (SkillJsonData skill in wrapper.skills)
        {
            // 使用skillName作为字典的key
            if (!AllSkills.ContainsKey(skill.skillName))
            {
                AllSkills.Add(skill.skillName, skill);
            }
            else
            {
                Debug.LogWarning($"重复的技能名称: {skill.skillName}");
            }
        }

    }
}
[System.Serializable]
public class SkillJsonData
{
    public string skillName;
    public string skillType;
    public int skillID;
    public int skillValue;
    public int cooldown;
    public string skillIcon;
    public int price;
    public float range;
}

[System.Serializable]
public class SkillJsonWrapper
{
    public List<SkillJsonData> skills;
}
