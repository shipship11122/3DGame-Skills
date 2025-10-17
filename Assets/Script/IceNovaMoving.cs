using UnityEngine;

public class IceNovaMoving : MonoBehaviour
{
    [Header("运动参数")]
    [SerializeField] private float moveSpeed = 10f;    // 子弹飞行速度
    [SerializeField] private float lifeTime = 3f;      // 存活时间（秒）

    [Header("方向参考")]
    [SerializeField] private Transform owner;           // 发射者（主角）的transform
    private Vector3 moveDirection;                      // 运动方向
    private bool isInitialized;

    void Start()
    {
        // 自动获取父对象作为发射者（如果未手动指定）
        if (!owner && transform.parent)
        {
            owner = transform.parent;
        }

        InitializeMovement();
        DetachFromParent();
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        if (isInitialized)
        {
            MoveProjectile();
        }
    }

    // 初始化运动参数
    private void InitializeMovement()
    {
        if (owner)
        {
            // 使用主角的正前方方向（世界坐标系）
            moveDirection = owner.forward;
        }
        else
        {
            // 如果没有指定发射者，使用子弹自身的正前方
            moveDirection = transform.forward;
        }

        isInitialized = true;
    }

    // 脱离父对象
    private void DetachFromParent()
    {
        transform.SetParent(null);
    }

    // 子弹移动逻辑
    private void MoveProjectile()
    {
        // 在世界坐标系中移动
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);
    }

    // 碰撞检测（可选）
    private void OnTriggerEnter(Collider other)
    {
        // 添加碰撞处理逻辑，例如：
        // if (other.CompareTag("Enemy")) {...}

        // 碰撞后销毁自身
        Destroy(gameObject);
    }
}