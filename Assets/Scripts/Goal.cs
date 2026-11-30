using UnityEngine;

public class Goal : MonoBehaviour
{
    [Range(1, 2)][SerializeField] private int teamNumber = 1; // The team number that this goal belongs to
    private int health = 1;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            health--;
            if (health > 0)
            {
                Debug.Log("Goal for Team " + teamNumber + " hit! Remaining health: " + health);
            }
            else
            {
                health = 1;
                GameManager.Instance.OnGoalScored(teamNumber);
            }
        }
    }
}
