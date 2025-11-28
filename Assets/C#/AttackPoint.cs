using UnityEngine;

public class AttackPoint : MonoBehaviour
{
    Enemy enemy;

    private void Start()
    {
        enemy = FindObjectOfType<Enemy>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.gameObject.GetComponent<Player>()))
        {
            enemy.Attack2 = true;
        }
    }
}
