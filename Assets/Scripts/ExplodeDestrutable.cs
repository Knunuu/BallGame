using UnityEngine;

public class ExplodeDestructible : MonoBehaviour
{
    [SerializeField] private float explosionForce = 5000f;
    [SerializeField] private float explosionRadius = 2f;
    [SerializeField] private float PieceFadeSpeed= 0.25f;
    [SerializeField] private float PieceFadeDelay = 5f;
    [SerializeField] private float PieceSleepCheckDelay = 0.5f;

    private Rigidbody[] rigidbodies;
    private Vector3[] initialLocalPositions;
    private Quaternion[] initialLocalRotations;

    private void Awake()
    {
        rigidbodies = GetComponentsInChildren<Rigidbody>();
        initialLocalPositions = new Vector3[rigidbodies.Length];
        initialLocalRotations = new Quaternion[rigidbodies.Length];
        for (int i = 0; i < rigidbodies.Length; i++)
        {
            initialLocalPositions[i] = rigidbodies[i].transform.localPosition;
            initialLocalRotations[i] = rigidbodies[i].transform.localRotation;
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        ToggleRigidbodyColliders(true);
        ResetPieces();
    }

    public void Explode(Transform explodeLocation = null)
    {
        foreach (Rigidbody rb in rigidbodies)
        {
            rb.AddExplosionForce(explosionForce, explodeLocation != null ? explodeLocation.position : transform.position, explosionRadius);
        }

        StartCoroutine(FadeOutRigidbodies());
    }

    private System.Collections.IEnumerator FadeOutRigidbodies()
    {
        int activeRigidbodies = rigidbodies.Length;

        while (activeRigidbodies > 0)
        {
            yield return new WaitForSeconds(PieceSleepCheckDelay);

            foreach (Rigidbody rb in rigidbodies)
            {
                if (rb.IsSleeping())
                {
                    activeRigidbodies--;
                }
            }
        }

        yield return new WaitForSeconds(PieceFadeDelay);

        float time = 0f;
        
        ToggleRigidbodyColliders(false);

        while (time < 1) //makes pieces fall downwards out of level
        {
            float step = PieceFadeSpeed * Time.deltaTime;
            foreach (Rigidbody rb in rigidbodies)
            {
                if (rb != null)
                {
                    rb.transform.position += Vector3.down * step;
                }
            }

            time += step;
            yield return null;
        }

        gameObject.SetActive(false); //disables parent object after pieces have fallen out of level
    }
    
    private void ToggleRigidbodyColliders(bool enable)
    {
        foreach (Rigidbody rb in rigidbodies)
        {
            Collider collider = rb.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = enable;
            }

            rb.isKinematic = !enable;
        }
    }

    private void ResetPieces()
    {
        for (int i = 0; i < rigidbodies.Length; i++)
        {
            Rigidbody rb = rigidbodies[i];
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.transform.localPosition = initialLocalPositions[i];
            rb.transform.localRotation = initialLocalRotations[i];
        }
    }
}
