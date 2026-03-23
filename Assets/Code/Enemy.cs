using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public abstract class Enemy : MonoBehaviour
{
    [Header("Cài đặt di chuyển")]
    [SerializeField] protected float TocDoDuoi = 2f;
    [SerializeField] protected float TocDoDiTuan = 1.5f;
    [SerializeField] protected float TamNhin = 10f;//Khoảng cách phát hiện Player
    [SerializeField] protected float TGCho = 1f;
    //HP 
    [SerializeField] protected float MaxHp = 100f;
    protected float HPHienTai;
    protected bool isDie = false;
    [SerializeField] private Image ThanhHP;

    private Vector2 _startPos;
    protected PlayerController player;

    private int direction = -1; //Hướng đi ban đầu 
    protected float waitTimer;

    protected virtual void Start()
    {
        HPHienTai = MaxHp;
        CapNhatHp();
        player = FindAnyObjectByType<PlayerController>();
        // Gắn point tại nơi đặt 
        _startPos = transform.position;
    }

    protected virtual void Update()
    {
        float distanceToPlayer = (player != null) ? Vector2.Distance(_startPos, player.transform.position) : float.MaxValue;

        if (distanceToPlayer <= TamNhin)
        {
            TruyDuoiPlayer();
        }
        else
        {
            TuanTraTrongVung();
        }
    }

    protected void TuanTraTrongVung()
    {
        if (waitTimer > 0)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        // 1. Tính toán vị trí X tiếp theo
        float nextX = transform.position.x + (direction * TocDoDiTuan * Time.deltaTime);

        // 2. Kiểm tra biên
        float leftLimit = _startPos.x - TamNhin;
        float rightLimit = _startPos.x + TamNhin;
        // đổi chiều đi khi đến giới hạn 
        if (nextX <= leftLimit)
        {
            nextX = leftLimit;
            direction = 1; 
            waitTimer = TGCho;
        }
        else if (nextX >= rightLimit)
        {
            nextX = rightLimit;
            direction = -1; 
            waitTimer = TGCho;
        }

       
        transform.position = new Vector2(nextX, transform.position.y);
        LatEnemy(direction > 0 ? _startPos.x + 10 : _startPos.x - 10);
    }

    protected void TruyDuoiPlayer()
    {
        // Di chuyển tới Player nhưng bị "kẹp" trong vùng gioiws hạn 
        Vector2 targetPos = player.transform.position;

        float leftLimit = _startPos.x - TamNhin;
        float rightLimit = _startPos.x + TamNhin;

        // Kẹp tọa độ X của quái luôn nằm trong giới hạn
        float clampedX = Mathf.Clamp(Vector2.MoveTowards(transform.position, targetPos, TocDoDuoi * Time.deltaTime).x, leftLimit, rightLimit);

        transform.position = new Vector2(clampedX, transform.position.y);
        LatEnemy(player.transform.position.x);

        //Đảo hướng đi 
        direction = (transform.position.x > _startPos.x) ? -1 : 1;
        waitTimer = 0;
    }

    protected void LatEnemy(float targetX)
    {
        if (Mathf.Abs(targetX - transform.position.x) > 0.01f)
        {
            transform.localScale = new Vector3(targetX < transform.position.x ? -1 : 1, 1, 1);
        }
    }

    protected virtual void OnDrawGizmos()
    {
        //vẽ vòng tròn trực quan 
        Vector2 center = Application.isPlaying ? _startPos : (Vector2)transform.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(center, TamNhin);
        Gizmos.color = Color.red;
        Gizmos.DrawLine(center + Vector2.left * TamNhin, center + Vector2.right * TamNhin);
    }
    public virtual void NhanST(float damage)
    {
        if (isDie) return;
        HPHienTai -= damage;
        HPHienTai=Mathf.Max(HPHienTai, 0);
        CapNhatHp();
        if (HPHienTai == 0)
        {
            Die();
        }
    }
    protected virtual void Die()
    {
        Destroy(gameObject);
    }
    protected void CapNhatHp()
    {
        if(ThanhHP!=null)
        {
            ThanhHP.fillAmount=HPHienTai/MaxHp;
        }
    }
} 