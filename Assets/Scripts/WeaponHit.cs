using UnityEngine;

public class WeaponHit : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyManager.Instance.EnemyDestroyed();
            Destroy(other.gameObject);
        }
    }
}
