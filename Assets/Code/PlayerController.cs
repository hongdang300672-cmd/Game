using System.Collections;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    //PlayerCombo
    PlayerCombo comboScript;
    //
    [SerializeField] private float TocDo = 6f;
    [SerializeField] private float LucNhay = 15f;
    [SerializeField] private LayerMask MatDat;
    [SerializeField] private Transform KTMatDat;
    [SerializeField] private GameObject VFXNhay_1;
    [SerializeField] private GameObject VFXRoi;
    //Hp
    [SerializeField] private float MaxHP = 100f;
    private float HPHienTai;
    [SerializeField] private Image ThanhHP;
    //Heal
    [SerializeField] private float Heal = 20f;
    [SerializeField] private float CDHeal = 10f;
    private float LastHeal = -10f;
    //Hanh dong luot
    [SerializeField] private float LucLuot = 20f;
    [SerializeField] private float TGLuot = 0.2f;
    [SerializeField] private float CDLuot = 1f;
    private bool DcLuot = true;
    private bool isLuot;


    private bool wasMatDat;
    private Animator animator;
    public bool isMatDat { get; private set;}
    private Rigidbody2D rb;
    private void Awake()
    {
        animator=GetComponent<Animator>();
        rb=GetComponent<Rigidbody2D>();
    }
    void Start()
    {
      comboScript = GetComponent<PlayerCombo>();
        HPHienTai = MaxHP;
        CapNhatHP();
    }

    // Update is called once per frame
    void Update()
    {
        if (comboScript != null && comboScript.isDay) return;
        //
        if (isLuot) return;
        isMatDat = Physics2D.OverlapCircle(KTMatDat.position, 0.25f, MatDat);
        if (isMatDat && !wasMatDat)
        {
            TaoVFXRoi();
        }
        wasMatDat = isMatDat;
        DiChuyen();
        Nhay();
        UpdateAnimation();
        //Luot
       
        if (Input.GetKeyDown(KeyCode.LeftShift) && DcLuot&&isMatDat)
        {
            StartCoroutine(Luot());
        }
        //Heal
        if (Input.GetKeyDown(KeyCode.R) && Time.time >= LastHeal + CDHeal)
        {
            HoiMau();
        }

    }
    private void DiChuyen()
    {
        float DiChuyenInput = Input.GetAxis("Horizontal");
        rb.linearVelocity=new Vector2(DiChuyenInput*TocDo,rb.linearVelocity.y);
        if (DiChuyenInput > 0) transform.localScale = new Vector3(-1, 1, 1);
        else if (DiChuyenInput < 0) transform.localScale = new Vector3(1, 1, 1);
    }
    private void Nhay()
    {
        if (Input.GetButtonDown("Jump")&&isMatDat)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, LucNhay);
          
            GameObject XoaVFX=Instantiate(VFXNhay_1,KTMatDat.position,Quaternion.identity);
         
            Destroy(XoaVFX, 0.2f);
        }
     
    }
    private void TaoVFXRoi()
    {
        GameObject XoaVFX=Instantiate(VFXRoi,KTMatDat.position,Quaternion.identity);
        Destroy(XoaVFX, 0.2f);
    }
    //Ham hanh dong luot
    private IEnumerator Luot()
    {
        DcLuot = false;
        isLuot = true;
        animator.SetBool("Luot", true);
       
        float LucBanDau = rb.gravityScale;
        rb.gravityScale = 0f;
        //Huong luot
        float HuongLuot = -transform.localScale.x;
        rb.linearVelocity = new Vector2(HuongLuot * LucLuot, 0f);
        yield return new WaitForSeconds(TGLuot);
        rb.gravityScale=LucBanDau;
        isLuot = false;

        animator.SetBool("Luot", false);
        yield return new WaitForSeconds(CDLuot);
        DcLuot = true;
    }

    private void UpdateAnimation()
    {
        bool Chay = Mathf.Abs(rb.linearVelocity.x) > 0.1f;
        bool Nhay = !isMatDat;
        animator.SetBool("Chay",Chay);
        animator.SetBool("Nhay",Nhay);
    }
    public void NhanST(float Damage)
    {
        HPHienTai-=Damage;
        animator.SetTrigger("Hit");
        HPHienTai=Mathf.Max(HPHienTai,0);
        CapNhatHP();
        if (HPHienTai <= 0)
        {
            Die();
        }
    }
    private void Die()
    {
        if (rb == null || !rb.simulated) return;
        animator.SetTrigger("Die");
        animator.SetBool("Chay", false);
        rb.linearVelocity = Vector2.zero;
        if (GetComponent<Collider2D>()) GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject,1f);
    }
    private void CapNhatHP()
    {
        if (ThanhHP != null)
        {
            ThanhHP.fillAmount = HPHienTai / MaxHP;
        }
    }
    //Heal
    private void HoiMau()
    {
        animator.SetTrigger("Heal");
        HPHienTai += Heal;
        HPHienTai = Mathf.Min(HPHienTai, MaxHP);
        CapNhatHP();
        LastHeal = Time.time;
    }
}
