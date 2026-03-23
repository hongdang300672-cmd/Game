using UnityEngine;

public class Witch : Enemy
{
    [SerializeField] private float TamDanh = 2f;
    [SerializeField] private float CDDanh = 1f;
    private float LastAtk;
    //Damage
    [SerializeField] float Damage = 10f;
    private Animator animator;

    private Rigidbody2D rb;
    private void Awake()

    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    protected override void Update()

    {
        if (isDie) return;
        float KhoangCachVoiPlayer = (player != null) ? Vector2.Distance(transform.position, player.transform.position) : float.MaxValue;
        if (player != null && KhoangCachVoiPlayer < TamDanh)
        {
            TanCong();
        }
        else
        {
            base.Update();
        }
        UpdateA();
    }
    private void UpdateA()

    {
        if (LastAtk > 0) LastAtk -= Time.deltaTime;

        float distanceToPlayer = (player != null) ? Vector2.Distance(transform.position, player.transform.position) : float.MaxValue;

        // QUAN TRỌNG: Chỉ chạy khi không chờ tuần tra VÀ ở ngoài tầm đánh
        bool dangDiChuyen = (waitTimer <= 0 && distanceToPlayer > TamDanh);

        animator.SetBool("Chay", dangDiChuyen);
    }
    //Su ly va tram vowis player
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            player.NhanST(Damage);
        }

    }
    //dieu kiem tan cong
    private void TanCong()
    {
        if (LastAtk <= 0)
        {
            // Xóa các lệnh cũ để tránh ghi đè
            animator.SetBool("Chay", false);

            // Kích hoạt đánh
            animator.SetTrigger("Atk");

            LastAtk = CDDanh;
            LatEnemy(player.transform.position.x);
        }
    }
    public override void NhanST(float damage)
    {
        base.NhanST(damage);
        if (HPHienTai > 0)
        {
            animator.SetTrigger("Hit");
        }
    }
    protected override void Die()
    {
        if (isDie) return;
        isDie = true;

        if (GetComponent<Collider2D>()) GetComponent<Collider2D>().enabled = false;
        if (rb) rb.simulated = false;

        animator.SetTrigger("Die");
        animator.SetBool("Chay", false);
        Destroy(gameObject, 1f);
    }
    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, TamDanh);
    }
}
