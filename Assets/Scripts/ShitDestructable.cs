using UnityEngine;

public class ShitDestructable : MonoBehaviour
{
     private float health = 1f;
    [SerializeField] private GameObject brokenCube;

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
        ExplodeDestructible instance = Instantiate(brokenCube, transform.position, transform.rotation).GetComponent<ExplodeDestructible>();
        instance.Explode(explodeLocation);
        gameObject.SetActive(false);
    }
}
