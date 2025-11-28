using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private int Hp;
    [SerializeField]
    private int MaxHp;
    public int GetHp
    {
        get { return Hp; }
    }

    private bool walk; //歩いているか
    private bool Jump; //ジャンプしたか
    [SerializeField]
    private bool isGround; //地面にいるか
    [SerializeField]
    private float WalkSpeed; //移動の速さ
    [SerializeField]
    private float JumpPow; //ジャンプ力
    private bool fall;

    private bool Hit; //攻撃に当たったか


    private Camera camera; //カメラ取得
    private SpriteRenderer sr; //プレイヤーの画像
    private Animator anim;
    private Rigidbody2D rb;
    private BoxCollider2D col;
    private float offsetX;
    private float offsetY;

    private bool isLadder;

    private bool gameClear;

    RigidbodyConstraints2D originalConstraints;

    void Start()
    {
        camera = FindObjectOfType<Camera>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();

        Hp = MaxHp; //Hpを最大値に
        offsetX = col.offset.x;　//当たり判定取得
        offsetY = col.offset.y;

        originalConstraints = rb.constraints;
    }

    // Update is called once per frame
    void Update()
    {

        if(Hp <= 0 || gameClear)
        {
            return;
        }

        if (isLadder)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            col.isTrigger = true;
        }
        else
        {

            rb.constraints = originalConstraints;
            col.isTrigger = false;
        }
        if (isGround)
        {
            col.offset = new Vector2(offsetX, offsetY);
            walk = false; //移動操作の有無


            float MoveSpeed = WalkSpeed; //動くスピードを代入


            //移動処理
            if ((Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) && !(Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)))
            {
                sr.flipX = false;
                walk = true;
                rb.linearVelocityX = MoveSpeed;
            }
            if ((Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) && !(Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)))
            {
                sr.flipX = true;
                walk = true;
                rb.linearVelocityX = -MoveSpeed;
            }

            //ジャンプの処理
            if (Input.GetKeyDown(KeyCode.Space) && isGround && !isLadder)
            {
                Jump = true;
                transform.position += Vector3.up * 0.1f;
                rb.linearVelocityY = JumpPow;
                isGround = false;
                anim.Play("Jump");
            }

            //ジャンプ後、落ちている時の処理

            //向きによる当たり判定の反転
            if (sr.flipX)
                col.offset = new Vector3(offsetX * -1, col.offset.y);
            else
                col.offset = new Vector3(offsetX * -1, col.offset.y);

            //移動してなかったら滑らず止まる
            if (!walk)
            {
                rb.linearVelocityX = 0;
            }

        }
        else
        {
            col.offset = new Vector2(offsetX, 0);
        }
        if (Jump && rb.linearVelocityY < 0)
        {
            fall = true;
        }
        //アニメーションの処理
        anim.SetBool("Walk", walk);
        anim.SetBool("Down", fall);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<Bullet>())
        {
            Bullet bullet = collision.gameObject.GetComponent<Bullet>();
            if (!Hit)
            {
                //敵の攻撃に当たったら
                anim.Play("Hit");
                Damage();

            }
        }
     
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //敵の弾に当たった時の処理
        if (collision.gameObject.GetComponent<Bullet>())
        {
            Bullet bullet = collision.gameObject.GetComponent<Bullet>();
            if (!Hit)
            {
                //敵の攻撃に当たったら
                anim.Play("Hit");
                Damage();
            }
        }
        if(collision.gameObject.layer == LayerMask.NameToLayer("Clear"))
        {
            gameClear = true;
            StartCoroutine(FindObjectOfType<UI>().Clear());
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ladder"))
        {
            if (Input.GetKey(KeyCode.W) && (isGround || isLadder))
            {
                isLadder = true;
                transform.position += Vector3.up * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.S) && (isGround || isLadder))
            {
                isLadder = true;
                transform.position += Vector3.down * Time.deltaTime;
            }
        }
        if (isLadder)
        {
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D))
            {
                isLadder = false;
            }

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Ladder") || collision.gameObject.layer == LayerMask.NameToLayer("Clear"))
        {
            isLadder = false;
        }
    }

    /// <summary>
    /// ダメージを受けたときの処理
    /// </summary>
    void Damage()
    {

        Hp--;
        if (Hp <= 0)
            StartCoroutine(Death());
        anim.Play("Hit");
        Hit = true;
    }

    /// <summary>
    /// 着地処理
    /// </summary>
    public void checkGround()
    {
        Jump = false;
        fall = false;
        isGround = true;
    }


    /// <summary>
    /// 死んだときの処理
    /// </summary>
    /// <returns></returns>
    
    IEnumerator Death()
    {
        Time.timeScale = 0;
        Vector3 StartPos = camera.transform.position;　//移動前の最初の位置
        Vector3 Target = new Vector3(transform.position.x, transform.position.y, camera.transform.position.z);//移動場所のターゲット
        float currentTime = 0; //移動するときのカウント
        float step = 1; //step秒後に移動完了
        float cameraZoom = 7f; //カメラのZoom距離
        float inertia = 0; //移動の慣性
        float cameraSize = camera.orthographicSize; //カメラの最初のサイズ
        //移動と拡大処理
        while (currentTime < step)
        {
            inertia += Time.unscaledDeltaTime;

            camera.orthographicSize = cameraSize - ((inertia * inertia) * cameraZoom);
            currentTime = inertia * inertia;

            camera.transform.position = Vector3.Lerp(StartPos, Target, currentTime / step);
            yield return null;
        }

        //移動後に一時停止処理
        float DelayCount = 0;
        float DelayTime = 1f;　//DelayTime秒待つ
        while (DelayCount < DelayTime)
        {
            DelayCount += Time.unscaledDeltaTime;
            yield return null;
        }
        rb.linearVelocity = Vector2.zero;
        Time.timeScale = 1f;
        rb.constraints = originalConstraints;
        rb.linearVelocityY = 5;
        col.isTrigger = true;

        yield return new WaitForSeconds(1.0f);
        StartCoroutine(FindObjectOfType<UI>().BlackOut2());
    }


}
