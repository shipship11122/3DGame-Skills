using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerStateManager : MonoBehaviour
{
    public int HP { get; internal set; }

    public int MaxHP;

    private Coroutine healthCoroutine;

    public GameObject currentHealthEffect;

    private GameObject healthEffect;

    public Text LostUI;

    // Start is called before the mfirst frame update
    private void Awake()
    {
        MaxHP = 100;

        HP = 30;
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (HP < 1)
        { 
            LostUI.gameObject.SetActive(true);

            LostUI.text = "You lost. Press the screen to return to the start interface";

            LostUI.gameObject.transform.GetComponent<Button>().onClick.AddListener(() =>
            {
                SceneManager.LoadSceneAsync("GamePlay");
            });

            gameObject.SetActive(false);
        }
    }

    public void ApplyHealth(int responseVolume, float recoveryTime, SkillJsonData skillData)
    {
        if (healthCoroutine != null)
        {
            StopCoroutine(healthCoroutine);
        }

        if (healthEffect == null)
        {
            healthEffect = currentHealthEffect;

            GameObject healPrefab = Instantiate(Resources.Load<GameObject>("FX/DigitalCircle01"));

            healPrefab.transform.SetParent(gameObject.transform);

            healPrefab.transform.localPosition = Vector3.zero;

            healPrefab.transform.localScale = Vector3.one;
        }

        healthCoroutine = StartCoroutine(Health(responseVolume,recoveryTime,skillData));
    }

    public IEnumerator Health(int responseVolume,float recoveryTime, SkillJsonData skillData)
    {
        float timer = 0f;

        while (timer < recoveryTime)
        {
            HP += responseVolume;

            timer += 1f;

            yield return new WaitForSeconds(1F);
        }

        healthEffect = null;

        Destroy(transform.Find("DigitalCircle01(Clone)").gameObject);

        healthCoroutine = null;
        
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Sphere")
        {
            HP -= 1;
        }
    }

}
