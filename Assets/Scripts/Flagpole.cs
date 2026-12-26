using UnityEngine;

public class Flagpole : MonoBehaviour
{
    private bool triggered;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!triggered && other.CompareTag("Player"))
        {
            triggered = true;
            GameManager.Instance?.LevelComplete(other.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!triggered && collision.gameObject.CompareTag("Player"))
        {
            triggered = true;
            GameManager.Instance?.LevelComplete(collision.gameObject);
        }
    }
}
