using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BossStateManager : MonoBehaviour
{
   /* [Header("基础属性")]*/
    public int maxHP = 500;
    public float moveSpeed = 10f;
    public int HP { get; internal set; }

   /* [Header("技能状态")]*/
    public List<SkillJsonData> AllState = new List<SkillJsonData>();

    /*[Header("特效设置")]*/
    public GameObject burnEffectPrefab;
    public GameObject freezeEffectPrefab;
    public GameObject hitEffectPrefab;

   /* [Header("移动设置")]*/
    public float wanderRadius = 15f;
    public float minWanderDelay = 2f;
    public float maxWanderDelay = 5f;

    private Coroutine burnCoroutine;
    private Coroutine freezeCoroutine;
    private GameObject currentBurnEffect;
    private GameObject currentFreezeEffect;
    private Vector3 wanderCenter;
    private Vector3 targetPosition;
    private bool isMoving = true;
    private float currentDelay;
    public Text win;

    void Start()
    {
        maxHP = 500;
        HP = 300;
        wanderCenter = transform.position;
        GetNewDestination();
    }

    void Update()
    {
        HandleMovement();

        if (HP < 1)
        {
            win.gameObject.SetActive(true);

            win.text = "You won, press the screen to return to the start interface";

            win.gameObject.transform.GetComponent<Button>().onClick.AddListener(() =>
            {
                SceneManager.LoadSceneAsync("GamePlay");
            });

            gameObject.SetActive(false);



           
        }
    }

    private void HandleMovement()
    {
        if (!isMoving)
        {
            currentDelay -= Time.deltaTime;
            if (currentDelay <= 0)
            {
                isMoving = true;
                GetNewDestination();
            }
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        RotateTowardsTarget();

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            StartWaiting();
        }
    }

    private void GetNewDestination()
    {
        Vector2 randomCircle = Random.insideUnitCircle * wanderRadius;
        targetPosition = wanderCenter + new Vector3(randomCircle.x, 0, randomCircle.y);
    }

    private void StartWaiting()
    {
        isMoving = false;
        currentDelay = Random.Range(minWanderDelay, maxWanderDelay);
    }

    private void RotateTowardsTarget()
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                lookRotation,
                Time.deltaTime * 5f
            );
        }
    }

    private IEnumerator Burn(int damagePerSecond, float duration, SkillJsonData skillData)
    {
        if (burnEffectPrefab != null)
        {
            currentBurnEffect = Instantiate(burnEffectPrefab, transform);
            currentBurnEffect.transform.localPosition = Vector3.up;
        }

        float timer = 0;
        while (timer < duration)
        {
            HP -= damagePerSecond;
            timer += 1f;
            yield return new WaitForSeconds(1f);
        }

        AllState.Remove(skillData);
        if (currentBurnEffect != null) Destroy(currentBurnEffect);
        burnCoroutine = null;
    }

    private IEnumerator Freeze(float speedMultiplier, float duration, SkillJsonData skillData)
    {
        if (freezeEffectPrefab != null)
        {
            currentFreezeEffect = Instantiate(freezeEffectPrefab, transform);
            currentFreezeEffect.transform.localPosition = Vector3.zero;
        }

        float originalSpeed = moveSpeed;
        moveSpeed *= speedMultiplier;

        yield return new WaitForSeconds(duration);

        moveSpeed = originalSpeed;
        AllState.Remove(skillData);
        if (currentFreezeEffect != null) Destroy(currentFreezeEffect);
        freezeCoroutine = null;
    }

    public void ApplyBurn(int damagePerSecond, float duration, SkillJsonData skillData)
    {
        if (burnCoroutine != null)
        {
            AllState.Remove(AllState.Find(s => s.skillID == 1));
            StopCoroutine(burnCoroutine);
        }
        burnCoroutine = StartCoroutine(Burn(damagePerSecond, duration, skillData));
    }

    public void ApplyFreeze(float speedMultiplier, float duration, SkillJsonData skillData)
    {
        if (freezeCoroutine != null)
        {
            AllState.Remove(AllState.Find(s => s.skillID == 2));
            StopCoroutine(freezeCoroutine);
        }
        freezeCoroutine = StartCoroutine(Freeze(speedMultiplier, duration, skillData));
    }

    public void DetectionStatus()
    {
        List<SkillJsonData> tempList = new List<SkillJsonData>(AllState);
        foreach (var skillData in tempList)
        {
            if (skillData.skillType == "伤害型" && skillData.skillID == 1)
            {
                ApplyBurn(10, skillData.cooldown, skillData);
            }
            else if (skillData.skillType == "控制型" && skillData.skillID == 2)
            {
                ApplyFreeze(0.5f, skillData.cooldown, skillData);
            }
        }
    }


    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Box"))
        {
            ColinderManager cm = other.gameObject.GetComponent<ColinderManager>();
            if (cm == null) return;

            SkillJsonData skilldata = cm.skillData;
            GenerateHitEffect(other.GetContact(0).point);

            switch (skilldata.skillName)
            {
                case "火球术":
                    HandleFireballHit(skilldata);
                    break;
                case "冰冻新星":
                    HandleFrostHit(skilldata);
                    break;
            }

            Destroy(other.gameObject);
        }
    }

    void GenerateHitEffect(Vector3 position)
    {
        if (hitEffectPrefab != null)
        {
            GameObject effect = Instantiate(hitEffectPrefab, position, Quaternion.identity);
            Destroy(effect, 2f);
        }
    }

    void HandleFireballHit(SkillJsonData skilldata)
    {
        AllState.RemoveAll(s => s.skillID == skilldata.skillID);
        AllState.Add(skilldata);
        HP -= skilldata.skillValue;
        DetectionStatus();
    }

    void HandleFrostHit(SkillJsonData skilldata)
    {
        AllState.RemoveAll(s => s.skillID == skilldata.skillID);
        AllState.Add(skilldata);
        HP -= skilldata.skillValue;
        DetectionStatus();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(wanderCenter, wanderRadius);
    }

}