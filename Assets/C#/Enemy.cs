using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private float BulletInterval; //’e‚ªo‚éŠÔŠu
    [SerializeField]
    private float BulletCount; //’e‚ÌƒJƒEƒ“ƒg
    [SerializeField]
    private GameObject[] BulletPos; //’e‚ª‚Å‚éêŠ
    [SerializeField]
    private GameObject BulletObj; //’e‚Ìİ’è

    public bool Attack2; //“ñ‚Â–Ú‚ÌUŒ‚‚ğ‚·‚é‚©
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        BulletCount -= Time.deltaTime; //’e‚Ì•b”ƒJƒEƒ“ƒg

        //ƒJƒEƒ“ƒg‚ªƒ[ƒ‚É‚È‚Á‚½‚çUŒ‚
        if (BulletCount <= 0)
        {
            BulletCount = Random.Range(BulletInterval -1,BulletInterval + 1);
            GameObject clone = Instantiate(BulletObj, BulletPos[0].transform.position, Quaternion.identity);
        }
        //UŒ‚t’n“_‚ÉƒvƒŒƒCƒ„[‚ªG‚ê‚½‚ç
        if (Attack2)
        {
            Attack2 = false;
            GameObject clone = Instantiate(BulletObj, BulletPos[1].transform.position, Quaternion.identity);
            clone.GetComponent<Bullet>().attack2 = true;
            clone.GetComponent<BoxCollider2D>().isTrigger = true;
        }
    }
}
