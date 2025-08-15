
using UnityEngine;
public class Gates : MonoBehaviour
{
    private int _score;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            _score++;
            Debug.Log($"Your Score: {_score}");

            Destroy(other.gameObject);
        }
    }
}
