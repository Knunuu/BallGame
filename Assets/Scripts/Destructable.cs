using UnityEngine;

public class Destructable : MonoBehaviour
{
    [SerializeField] private float health = 10f;

    private float currentHealth;

    private void Start()
    {
        currentHealth = health;
    }

    private void OnEnable()
    {
        currentHealth = health;
    }

    public void TakeDamage(float damage, Transform damageSource = null)
    {
        currentHealth -= damage;

        if (currentHealth <= 0f)
        {
            Explode(damageSource);
        }
    }

    private void Explode(Transform explodeLocation = null)
    {
        gameObject.SetActive(false);
        RoomManager.Instance.SpawnBreakableCube(transform.position, transform.rotation, explodeLocation);
    }
}
