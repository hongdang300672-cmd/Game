using System.Collections;
using UnityEngine;


public class PlayerCombo : MonoBehaviour
{
    PlayerController ViTri;
    Animator ani;
    Rigidbody2D rb;
    //Skill
    [SerializeField] private GameObject[] skillPrefabs;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float tamQuet = 10f;    // Bán kính tìm quái xung quanh Player
    [SerializeField] private LayerMask layerQuai;    // Chọn Layer "Enemy" trong Inspector
    [SerializeField] private Vector2 offsetSkill = new Vector2(0, 3f); // Vi tri Skill xuat hien
    [SerializeField] private float skillDamage = 20f; //Damage cua chieu
    //Combo danh thuong
    public int combo;
    public bool atk;
    public float ComboTiming;
    public float ComboCD;
    //Day cua don so 2
    [SerializeField] private float LucDay = 10f;
    [SerializeField] private float TGDay = 0.2f;
    [SerializeField] private float Delay = 0.2f;
    public bool isDay = false;

    //Damage cua Player
    [SerializeField] private float Damage = 10f;
    void Start()
    {
        ani = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>(); 
        combo = 1;
        ComboTiming = 1f;
        ComboCD = ComboTiming;

        ViTri = GetComponent<PlayerController>();
        ani = GetComponent<Animator>();
        rb.GetComponent<Rigidbody2D>();//tham chieeus       
    }
    void Update()
    {
        ComboAtk();
        Skill();
    }
    public float GayDamage()
    {
        return Damage + (combo - 1) * 5;
    }
    public void ComboAtk()
    {
        ComboCD -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Q) && ViTri.isMatDat)
        {
           
            if (ComboCD > 0)// Van dang danh tiep
            {
                combo++;
                if (combo > 4) combo = 1;
            }
            else//Neu khong ve lai don 1
            {
               
                combo = 1;
            }
            // Kích hoạt đẩy cho đòn 2
            if (combo == 2)
            {
                StopAllCoroutines(); // Dừng các lệnh đẩy cũ để tránh chồng chéo
                StartCoroutine(LDay());
            }
            // Thực hiện đòn đánh
            atk = true;
            ani.SetTrigger("Atk" + combo);
           
            ComboCD = ComboTiming;
        }
        
        if (ComboCD < -1f)
        {
            combo = 0;
            atk = false;
        }
    }
    private IEnumerator LDay()
    {
        yield return new WaitForSeconds(Delay);
        isDay = true;
        float LucBanDau = rb.gravityScale;
        rb.gravityScale = 0f;
        float HuongDay = -transform.localScale.x;
        rb.linearVelocity = new Vector2(HuongDay * LucDay, 0f);
        yield return new WaitForSeconds(TGDay);
        rb.gravityScale = LucBanDau;
        isDay = false;
    }
    private void Skill()
    {
        if (Input.GetKeyDown(KeyCode.E) && ViTri.isMatDat)
        {
            StartCoroutine(SpawnSkill());
        }
    }

    private IEnumerator SpawnSkill()
    {
        // Xasc định vị trí Enemy 
        Collider2D[] danhSachQuai = Physics2D.OverlapCircleAll(transform.position, tamQuet, layerQuai);
        if (danhSachQuai.Length == 0) yield break;

        int soLuongSkill = Mathf.Min(danhSachQuai.Length, 5);//Số lượng đòn gọi ra 

        for (int i = 0; i < soLuongSkill; i++)
        {
            if (danhSachQuai[i] == null) continue;

            //Xác định vị trí skill cắm xuống
            RaycastHit2D hit = Physics2D.Raycast(danhSachQuai[i].transform.position, Vector2.down, 5f, LayerMask.GetMask("MatDat"));

            Vector3 viTriDatSkill;
            if (hit.collider != null)
            {
                
                viTriDatSkill = hit.point;//Đặt điểm rơi của skill 
            }
            else
            {
                // Nếu không thấy (quái đang bay?), lấy tạm vị trí chân quái theo Collider
                viTriDatSkill = new Vector3(danhSachQuai[i].transform.position.x, danhSachQuai[i].bounds.min.y, 0);
            }

            int index = Random.Range(0, skillPrefabs.Length);

            
            GameObject skillObj = Instantiate(skillPrefabs[index], viTriDatSkill, Quaternion.identity);

            // Gây sát thương
            Enemy en = danhSachQuai[i].GetComponent<Enemy>();
            if (en != null) en.NhanST(skillDamage);

            Destroy(skillObj, 4f);
            yield return new WaitForSeconds(0.1f);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, tamQuet);
    }
}