
using UnityEngine;

public class BigE : Enemy
{
    [SerializeField] private float TamDanh = 2f;
    [SerializeField] private float CDDanh = 2f;
    private float LastAtk;
    //Damage
    [SerializeField] float Damage = 5f;
    private Animator animator;
    private Rigidbody2D rb;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    protected override void Update()
    {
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
        bool dangDiChuyen = (waitTimer <= 0 && distanceToPlayer > TamDanh);
        animator.SetBool("Chay", dangDiChuyen);

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            player.NhanST(Damage);
        }
    }
    //Dieu kien tancong
    private void TanCong()
    {
        if (LastAtk <= 0) {
            animator.SetBool("Chay", false);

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
        animator.SetTrigger("Die");
        Destroy(gameObject, 0.6f);
    }
    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, TamDanh);
    }
}