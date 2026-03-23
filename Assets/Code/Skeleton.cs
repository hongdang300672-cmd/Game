using Unity.VisualScripting;
using UnityEngine;

public class Skeleton : Enemy

{   //Sử lý về các đòn đánh 
    [SerializeField] private float TamDanh = 1.5f;
    [SerializeField] private float CDDanh = 1f;
    private float LastAtk;
  private Animator animator;
    //Damage
    [SerializeField] float Damage = 5f;
    
    private Rigidbody2D rb;
    private void Awake()

    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    protected override void Update()
        
    {
        if (isDie) return;
        float KhoangCachVoiPlayer=(player!= null)? Vector2.Distance(transform.position, player.transform.position) : float.MaxValue;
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
    //Su ly va tram vowis player
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            player.NhanST(Damage); // Gửi sát thương sang Player
            Debug.Log("Skeleton da danh trung Player!");
        }

    }
    //dieu kiem tan cong
    private void TanCong()
    {
        if (LastAtk <= 0)
        {
          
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
        isDie=true;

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