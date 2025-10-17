using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("移动设置")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float stoppingDistance = 0.5f;
    [SerializeField] private float groundCheckDistance = 1f; // 新增地面检测距离

    [Header("指示器")]
    [SerializeField] private GameObject indicatorPrefab;
    [SerializeField] private float indicatorYOffset = 0.1f;

    [Header("物理设置")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private bool usePhysicsMovement = false;
    [SerializeField] private float groundSnapHeight = 0.5f; // 新增地面吸附高度

    private Vector3 targetPosition;
    private GameObject currentIndicator;
    private bool isMoving;
    private bool isGrounded;

    void Update()
    {
        HandleMouseInput();
        UpdateGroundStatus(); // 新增地面状态检测
        UpdateMovement();
        UpdateIndicator();
    }

    void FixedUpdate()
    {
        if (usePhysicsMovement && isMoving)
        {
            Vector3 direction = (targetPosition - rb.position).normalized;
            direction.y = 0; // 锁定Y轴移动

            // 物理移动时保持地面吸附
            if (isGrounded)
            {
                rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
                RotateTowards(direction);
            }
        }
    }

    // 新增地面状态检测方法
    void UpdateGroundStatus()
    {
        Vector3 startPoint = transform.position + Vector3.up * 0.1f;
        isGrounded = Physics.Raycast(
            startPoint,
            Vector3.down,
            groundCheckDistance,
            LayerMask.GetMask("Ground")
        );

        // 地面吸附逻辑
        if (!usePhysicsMovement && isGrounded)
        {
            if (Physics.Raycast(
                transform.position + Vector3.up * groundSnapHeight,
                Vector3.down,
                out RaycastHit hit,
                groundSnapHeight * 2,
                LayerMask.GetMask("Ground")))
            {
                transform.position = new Vector3(
                    transform.position.x,
                    hit.point.y + groundSnapHeight,
                    transform.position.z
                );
            }
        }
    }

    void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(1))
        {
            if (Physics.Raycast(
                playerCamera.ScreenPointToRay(Input.mousePosition),
                out RaycastHit hit,
                1000,
                LayerMask.GetMask("Ground")))
            {
                // 确保目标点高度正确
                SetNewDestination(new Vector3(
                    hit.point.x,
                    hit.point.y + groundSnapHeight,
                    hit.point.z
                ));
                CreateIndicator(hit.point);
            }
        }
    }

    void SetNewDestination(Vector3 position)
    {
        targetPosition = position;
        isMoving = true;
    }

    void UpdateMovement()
    {
        if (!isMoving || usePhysicsMovement) return;

        Vector3 direction = (targetPosition - transform.position).normalized;
        direction.y = 0; // 锁定水平移动

        transform.position = Vector3.MoveTowards(
            transform.position,
            new Vector3(targetPosition.x, transform.position.y, targetPosition.z), // 保持当前Y轴
            moveSpeed * Time.deltaTime
        );

        RotateTowards(direction);

        if (Vector3.Distance(transform.position, targetPosition) <= stoppingDistance)
        {
            isMoving = false;
        }
    }

    void RotateTowards(Vector3 direction)
    {
        if (direction == Vector3.zero) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    void CreateIndicator(Vector3 position)
    {
        if (currentIndicator != null)
            Destroy(currentIndicator);

        Vector3 spawnPos = position + Vector3.up * indicatorYOffset;
        currentIndicator = Instantiate(indicatorPrefab, spawnPos, Quaternion.identity);
    }

    void UpdateIndicator()
    {
        if (currentIndicator != null && !isMoving)
        {
            Destroy(currentIndicator);
            currentIndicator = null;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (usePhysicsMovement && collision.impulse.magnitude > 1f)
        {
            isMoving = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        // 绘制地面检测线
        Gizmos.color = Color.cyan;
        Vector3 start = transform.position + Vector3.up * 0.1f;
        Gizmos.DrawLine(start, start + Vector3.down * groundCheckDistance);

        // 绘制地面吸附范围
        Gizmos.color = Color.yellow;
        Vector3 snapStart = transform.position + Vector3.up * groundSnapHeight;
        Gizmos.DrawLine(snapStart, snapStart + Vector3.down * groundSnapHeight * 2);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Money")
        {
           
            ShopManager.money += 1;

            GameObject m = GameObject.Instantiate(Resources.Load<GameObject>("Money"));

            m.transform.position = new Vector3(Random.Range(-20, 20), 0.7f, Random.Range(-20,20));
            
            Destroy(other.gameObject, 0.2f);

        }

    }
}