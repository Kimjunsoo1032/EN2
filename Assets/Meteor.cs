using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Meteor : MonoBehaviour
{
    [SerializeField] private float fallSpeedMin_ = 1;
    [SerializeField] private float fallSpeedMax_ = 3;
    private Explosion explosionPrefab_;
    private BoxCollider2D groundCollider_;
    private Rigidbody2D rb_;
    private GameManager gameManager_;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb_ = GetComponent<Rigidbody2D>();
        SetUpVlocity();
    }
    public void Setup(BoxCollider2D ground, GameManager gameManager, Explosion explosionPrefab)
    {
        gameManager_ = gameManager;
        groundCollider_ = ground;
        explosionPrefab_ = explosionPrefab;
    }
    private void SetUpVlocity()
    {
        float left = groundCollider_.bounds.center.x - groundCollider_.bounds.size.x / 2;
        float right = groundCollider_.bounds.center.x + groundCollider_.bounds.size.x / 2;
        float top = groundCollider_.bounds.center.y + groundCollider_.bounds.size.y / 2;
        float bottom = groundCollider_.bounds.center.y - groundCollider_.bounds.size.y / 2;

        float targetX = Mathf.Lerp(left, right, Random.Range(0.0f, 1.0f));

        Vector3 target = new Vector3(targetX, top, 0);
        Vector3 direction = (target - transform.position).normalized;
        float fallSpeed = Random.Range(fallSpeedMin_, fallSpeedMax_);
        rb_.linearVelocity = direction * fallSpeed;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Explosion explosion;
        if (collision.gameObject.CompareTag("Explosion") &&
                collision.TryGetComponent(out explosion))
        {
            Explosion(explosion);
        }
        if (collision.gameObject.CompareTag("Ground"))
        {
            Fall();
        }
    }
    [SerializeField] ScoreEffect scoreEffectPrefab_;
    //private void Explosion()
    //{
    //    int score = 100;
    //    ScoreEffect scoreEffect = Instantiate(
    //        scoreEffectPrefab_,
    //        transform.position,
    //        Quaternion.identity
    //        );
    //    scoreEffect.SetScore(score);

    //    gameManager_.AddScore(score);

    //    Instantiate(explosionPrefab_, transform.position, Quaternion.identity);
    //    Destroy(gameObject);
    //}
    private void Fall()
    {
        gameManager_.Damage(1);
        Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void Explosion(Explosion otherExplosion)
    {
        int chainNum = otherExplosion.chainNum + 1;
        int score = chainNum * 100;
        gameManager_.AddScore(score);
        Explosion explosion = Instantiate(
            explosionPrefab_,
            transform.position,
            Quaternion.identity
            );
        ScoreEffect scoreEffect = Instantiate(
    scoreEffectPrefab_,
    transform.position,
    Quaternion.identity
    );
        scoreEffect.SetScore(score);
        explosion.chainNum = chainNum;
        Destroy(gameObject);
    }

}
