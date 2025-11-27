using UnityEngine;

public class Bullet : MonoBehaviour
{

    [SerializeField]
    private float speed;
    private bool right;
    private bool isGround;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (isGround)
        {
            GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;
            if (right)
                transform.position += Vector3.right * speed * Time.deltaTime;
            else
                transform.position += Vector3.left * speed * Time.deltaTime;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {   
            isGround = true;
            if (collision.gameObject.transform.rotation.z > 0)
            {
                right = false;
            }
            if (collision.gameObject.transform.rotation.z <= 0)
            {
                right = true;
            }
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {

        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            isGround = false;
        }
    }
}
