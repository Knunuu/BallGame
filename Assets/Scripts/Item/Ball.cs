using UnityEngine;

public class Ball : Item
{
    [SerializeField] private float throwForce = 30f; // Force applied when the ball is thrown

    private GameManager subscribedGameManager;

    private void OnEnable()
    {
        SubscribeToRoomLoaded();
    }

    public override void Start()
    {
        rb = GetComponent<Rigidbody>();
        SubscribeToRoomLoaded();
        if (subscribedGameManager != null && subscribedGameManager.HasLoadedRoom)
        {
            OnRoomLoaded();
        }
    }

    public override void Activate(Vector3 direction)
    {
        Vector3 throwDirection = direction.normalized;
        rb.AddForce(throwDirection * throwForce, ForceMode.Impulse);
    }

    private void OnDisable()
    {
        if (subscribedGameManager != null)
        {
            subscribedGameManager.RoomLoaded -= OnRoomLoaded;
            subscribedGameManager = null;
        }
    }

    private void SubscribeToRoomLoaded()
    {
        if (GameManager.Instance == null || subscribedGameManager == GameManager.Instance)
        {
            return;
        }

        subscribedGameManager = GameManager.Instance;
        subscribedGameManager.RoomLoaded += OnRoomLoaded;
    }

    public void OnRoomLoaded()
    {
        Invoke(nameof(Respawn), 0.1f); // Delay the respawn to ensure the room is fully loaded
        // Additional logic for when a room is loaded can be added here
    }

    private void Respawn()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = GameManager.Instance.GetBallSpawnPoint().position;
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Destructable"))
        {
            collision.gameObject.GetComponent<Destructable>().TakeDamage(1, transform);
        }

        if (collision.gameObject.CompareTag("ShitDestructable"))
        {
            collision.gameObject.GetComponent<ShitDestructable>().TakeDamage(1, transform);
        }
    }
}
