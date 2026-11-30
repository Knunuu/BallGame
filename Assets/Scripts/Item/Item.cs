using UnityEngine;

public class Item : MonoBehaviour
{
    protected Rigidbody rb;

    public virtual void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public virtual void OnHit(Vector3 direction, float force)
    {
        Debug.Log(gameObject.name + " was hit with force: " + force);
        rb.linearVelocity = direction * force;
    }

    public virtual void Activate(Vector3 direction)
    {
        // Default behavior for activation can be defined here
        Debug.Log(gameObject.name + " was activated in direction: " + direction);
    }
}
