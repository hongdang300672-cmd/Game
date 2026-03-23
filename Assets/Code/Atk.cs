using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.WSA;

public class Atk : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    private PlayerCombo playerCombo;//goi tham chieu
    private void Start()
    {
        playerCombo = GetComponent<PlayerCombo>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();        
                if (enemy != null)
                {
                enemy.NhanST(damage);
                }
        }
    }
}
