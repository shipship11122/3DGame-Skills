using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerSkillManager : MonoBehaviour
{
    public ISkillInterface currentSkill;
    public List<SkillJsonData> ExistingSkills = new List<SkillJsonData>();
    public List<float> SkillCoolDown = new List<float>();
    public PlayerUI PlayerUI;
    public int currentSkillCount;
    public GameObject Boss;

   

    void Start()
    {
        currentSkillCount = 0;
    }

    void Update()
    {
        UpdateCooldowns();
        HandleInput();
        UpdateSkillUI();
    }

    void UpdateCooldowns()
    {
        for (int i = 0; i < SkillCoolDown.Count; i++)
        {
            if (SkillCoolDown[i] > 0)
            {
                SkillCoolDown[i] = Mathf.Max(SkillCoolDown[i] - Time.deltaTime, 0);
            }
        }
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            ExistingSkills.Add(SkillData.AllSkills["治疗术"]);
            SkillCoolDown.Add(0f); // 初始冷却时间为0

            ExistingSkills.Add(SkillData.AllSkills["火球术"]);
            SkillCoolDown.Add(0f); // 初始冷却时间为0

            ExistingSkills.Add(SkillData.AllSkills["冰冻新星"]);
            SkillCoolDown.Add(0f); // 初始冷却时间为0


        }

        if (Input.GetKeyDown(KeyCode.Alpha1)) HandleSkillSelection(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) HandleSkillSelection(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) HandleSkillSelection(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) HandleSkillSelection(3);

        if (Input.GetMouseButtonDown(0))
        {
            TryCastSkill();
        }
    }

    void HandleSkillSelection(int index)
    {
        if (index < ExistingSkills.Count && ExistingSkills[index] != null)
        {
            currentSkillCount = index;
            for (int i = 0; i < PlayerUI.skillSlots.Length; i++)
            {
                PlayerUI.SkillUI[i].transform.GetChild(0).GetComponent<Image>().color = Color.white;
                if (i == index)
                {
                    PlayerUI.SkillUI[i].transform.GetChild(0).GetComponent<Image>().color = Color.red;
                }
            }
            SetCurrentSkill(ExistingSkills[index].skillName);
        }
    }

    void SetCurrentSkill(string skillName)
    {
        switch (skillName)
        {
            case "治疗术":
                currentSkill = new Heal();
                break;
            case "火球术":
                currentSkill = new FireBall();
                break;
            case "冰冻新星":
                currentSkill = new Frost();
                break;
        }
    }

    void TryCastSkill()
    {
        if (currentSkill == null) return;
        if (SkillCoolDown[currentSkillCount] > 0) return;

        currentSkill.Extend(ExistingSkills[currentSkillCount], gameObject);
        SkillCoolDown[currentSkillCount] = ExistingSkills[currentSkillCount].cooldown;
    }

    void UpdateSkillUI()
    {
        if (PlayerUI == null) return;

        for (int i = 0; i < ExistingSkills.Count; i++)
        {
            PlayerUI.UpdateSkillUI();
            if (i < PlayerUI.skillSlots.Length)
            {

                float remaining = SkillCoolDown[i];
                float total = ExistingSkills[i].cooldown;
                PlayerUI.UpdateSkillCooldown(i, remaining, total);
            }
        }
    }
}

public interface ISkillInterface
{
    void Extend(SkillJsonData skillJsonData,GameObject target);
}

public class Heal : ISkillInterface
{
    public void Extend(SkillJsonData skillJsonData,GameObject target)
    {
        target.transform.GetComponent<PlayerStateManager>().ApplyHealth(skillJsonData.cooldown,skillJsonData.skillValue,skillJsonData);
    }
}

public class FireBall : ISkillInterface
{
    public void Extend(SkillJsonData skillJsonData, GameObject caster)
    {
        // 获取主摄像头
        Camera mainCamera = GameObject.Find("Main").transform.GetComponent<Camera>();
        if (mainCamera == null)
        {
            Debug.LogError("未找到主摄像头！");
            return;
        }

        // 创建射线（从屏幕中心发射）
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        int groundLayerMask = 1 << LayerMask.NameToLayer("Ground"); // 假设地面层为"Ground"

        // 射线检测（最大距离100，仅检测地面层）
        if (Physics.Raycast(ray, out hit, 100f, groundLayerMask))
        {
            // 在碰撞点上方10米位置生成火球效果
            Vector3 spawnPosition = hit.point + Vector3.up * 12f;

            // 加载火球预设体（需要提前创建Resources/FX/FireBall.prefab）
            GameObject fireBallPrefab = Resources.Load<GameObject>("FX/FireStorm01");
            if (fireBallPrefab != null)
            {
                // 实例化并设置位置
                GameObject fireBallInstance = GameObject.Instantiate(
                    fireBallPrefab,
                    spawnPosition,
                    Quaternion.identity
                );
                
                GameObject fireBoxColinder = Resources.Load<GameObject>("FX/FireStormColinder");

                GameObject fireInstantiate = GameObject.Instantiate(fireBoxColinder);

                fireInstantiate.GetComponent<ColinderManager>().skillData = skillJsonData;

                fireInstantiate.transform.SetParent(fireBallInstance.transform);

                fireInstantiate.transform.localPosition = Vector3.zero;

                fireInstantiate.transform.localScale = Vector3.one;
                

                // 添加自动销毁组件（5秒后销毁）
                SelfDestructor selfDestruct = fireBallInstance.AddComponent<SelfDestructor>();
                selfDestruct.destroyDelay = 3f;
            }
            else
            {
                Debug.LogError("火球特效预制体加载失败！路径：Resources/FX/FireBall");
            }
        }
        else
        {
            Debug.Log("未检测到地面碰撞");
        }
    }
}



public class Frost : ISkillInterface
{
    public void Extend(SkillJsonData skillJsonData, GameObject target)
    {
       

        GameObject IceNova = Resources.Load<GameObject>("IceNova");

        GameObject IceNovaPrefab = GameObject.Instantiate(IceNova);

        IceNovaPrefab.GetComponent<ColinderManager>().skillData = skillJsonData;

        GameObject CreatePoint = GameObject.Find("PlayerPoint");

        IceNovaPrefab.transform.SetParent(CreatePoint.transform);

        IceNovaPrefab.transform.localPosition = Vector3.zero;

        IceNovaPrefab.transform.localScale = Vector3.one;

    }
}



