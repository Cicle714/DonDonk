using UnityEngine;

public class Bullet : MonoBehaviour
{

    Rigidbody2D rb;

    [SerializeField]
    private float speed; //弾のスピード
    private bool right; //弾の動く方向
    private bool isGround; //地面についているか

    public bool attack2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();


        if (attack2)
        {
            rb.linearVelocity = new Vector2(12, 10);　//攻撃の2種類目
        }
        else
        {
            rb.constraints = RigidbodyConstraints2D.FreezePositionX; //横の移動に物理を使わない
            rb.freezeRotation = true; //回転しない
        }
    }

    // Update is called once per frame
    void Update()
    {
        //地面にいる場合、物理を使わずに移動する
        if (isGround && !attack2)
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
        //地面の角度で動く方向を変える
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
        //地面から離れたらisGroundをfalseにする
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            isGround = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //はしごに触れたら、確率で下に行く
        if(collision.gameObject.layer == LayerMask.NameToLayer("FallPoint"))
        {
            if(Random.Range(0,2) == 0)
            {
                transform.position += Vector3.down;
            }
        }
    }
}
