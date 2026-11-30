using UnityEngine;

public class Room : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPointsTeam1;
    [SerializeField] private Transform[] spawnPointsTeam2;
    [SerializeField] private Transform ballSpawnPoint;
    [SerializeField] private Transform cameraStartLocation;

    public Transform[] GetSpawnPointsTeam1() => spawnPointsTeam1;
    public Transform[] GetSpawnPointsTeam2() => spawnPointsTeam2;
    public Transform GetBallSpawnPoint() => ballSpawnPoint;
    public Transform GetCameraStartLocation() => cameraStartLocation;

    private Destructable[] destrutableObjs;

    private void Start()
    {
        destrutableObjs = GetComponentsInChildren<Destructable>(true);
    }

    private void OnDisable()
    {
        if (destrutableObjs != null)
        {
            foreach (Destructable obj in destrutableObjs)
            {
                obj.gameObject.SetActive(true);
            }
        }
    }
}
