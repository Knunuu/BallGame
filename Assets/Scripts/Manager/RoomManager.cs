using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public static RoomManager Instance { get; private set; }
    [SerializeField] private GameObject breakableCubePrefab;
    private ExplodeDestructible[] breakableCubePrefabs = new ExplodeDestructible[30];

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        LoadObjectPool();
    }

    private void LoadObjectPool()
    {
        for (int i = 0; i < breakableCubePrefabs.Length; i++)
        {
            breakableCubePrefabs[i] = Instantiate(breakableCubePrefab).GetComponent<ExplodeDestructible>();
            breakableCubePrefabs[i].gameObject.SetActive(false);
        }
    }

    public void SpawnBreakableCube(Vector3 position, Quaternion rotation, Transform explodeLocation = null)
    {
        for (int i = 0; i < breakableCubePrefabs.Length; i++)
        {
            if (!breakableCubePrefabs[i].gameObject.activeInHierarchy)
            {
                breakableCubePrefabs[i].transform.position = position;
                breakableCubePrefabs[i].transform.rotation = rotation;
                breakableCubePrefabs[i].gameObject.SetActive(true);

                breakableCubePrefabs[i].Explode(explodeLocation); // Call Explode on the newly spawned cube
                return;
            }
        }

        return;
    }
}
