using System.Collections;
using UnityEngine;

[System.Serializable]
public class BarrageSettings
{
    [Header("基础参数")]
    public GameObject bulletPrefab;        // 子弹预制体
    [Range(4, 64)] public int bullets = 24;// 子弹数量
    public float fireRate = 1f;            // 每秒发射波次
    public float bulletSpeed = 5f;         // 子弹速度
    public float bulletLifetime = 3f;      // 子弹存活时间

    [Header("高级参数")]
    public float spawnRadius = 0.5f;       // 生成半径
    public float spiralSpeed = 90f;        // 螺旋转速（度/秒）
    public float waveAmplitude = 30f;      // 波形幅度
    public float waveFrequency = 2f;       // 波形频率
    public PatternType pattern;             // 弹幕模式
}

public enum PatternType
{
    标准圆形,
    螺旋放射,
    正弦波形,
    随机散布
}

public class EnemyBarrageSystem : MonoBehaviour
{
    public BarrageSettings settings;

    private float _spiralAngle;    // 螺旋模式累积角度
    private float _waveOffset;     // 波形模式相位偏移
    private Transform _target;     // 可选追踪目标

    void Start()
    {
        Initialize();
        StartCoroutine(FiringCycle());
    }

    void Initialize()
    {
        // 自动获取玩家目标（需设置Player标签）
        _target = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    IEnumerator FiringCycle()
    {
        while (true)
        {
            FireBarrage();
            UpdatePatternParameters();
            yield return new WaitForSeconds(1f / settings.fireRate);
        }
    }

    void FireBarrage()
    {
        float angleStep = 360f / settings.bullets;

        for (int i = 0; i < settings.bullets; i++)
        {
            float baseAngle = i * angleStep;
            Vector3 direction = CalculateDirection(baseAngle);
            CreateBullet(direction);
        }
    }

    Vector3 CalculateDirection(float baseAngle)
    {
        switch (settings.pattern)
        {
            case PatternType.螺旋放射:
                return GetSpiralDirection(baseAngle);

            case PatternType.正弦波形:
                return GetWaveDirection(baseAngle);

            case PatternType.随机散布:
                return GetRandomDirection(baseAngle);

            default:
                return GetStandardDirection(baseAngle);
        }
    }

    Vector3 GetStandardDirection(float angle)
    {
        return AngleToVector3(angle);
    }

    Vector3 GetSpiralDirection(float angle)
    {
        return AngleToVector3(angle + _spiralAngle);
    }

    Vector3 GetWaveDirection(float angle)
    {
        float wave = Mathf.Sin(Time.time * settings.waveFrequency) * settings.waveAmplitude;
        return AngleToVector3(angle + wave);
    }

    Vector3 GetRandomDirection(float angle)
    {
        float randomOffset = Random.Range(-15f, 15f);
        return AngleToVector3(angle + randomOffset);
    }

    Vector3 AngleToVector3(float angle)
    {
        return new Vector3(
            Mathf.Cos(angle * Mathf.Deg2Rad),
            0,
            Mathf.Sin(angle * Mathf.Deg2Rad)
        ).normalized;
    }

    void CreateBullet(Vector3 direction)
    {
        Vector3 spawnPos = transform.position + direction * settings.spawnRadius;
        Quaternion rotation = Quaternion.LookRotation(direction);

        GameObject bullet = Instantiate(
            settings.bulletPrefab,
            spawnPos,
            rotation
        );

        ConfigureBullet(bullet, direction);
    }

    void ConfigureBullet(GameObject bullet, Vector3 direction)
    {
        // 添加自动追踪组件（可选）

 
            var mover = bullet.AddComponent<LinearMover>();
            mover.Initialize(direction, settings.bulletSpeed);
        

        // 自动销毁
        Destroy(bullet, settings.bulletLifetime);
    }

    void UpdatePatternParameters()
    {
        // 更新螺旋模式角度
        if (settings.pattern == PatternType.螺旋放射)
        {
            _spiralAngle += settings.spiralSpeed * Time.deltaTime;
            _spiralAngle %= 360f;
        }
    }



}