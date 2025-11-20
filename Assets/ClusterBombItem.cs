using UnityEngine;
using System.Collections;

public class ClusterBombItem : ItemBase
{
    [SerializeField]
    private Explosion explosionPrefab_;

    [SerializeField]
    private float respawnDelay_ = 5f;

    bool isGet = false;
    float explosionEmmitionTimer_ = 3f;
    float explosionInterval_ = 0.2f;
    float explosionTimer_ = 0.0f;
    float defaultExplosionEmmitionTimer_;

    SpriteRenderer renderer_;

    public Vector2 moveDir = Vector2.right;
    public float moveSpeed = 3f;
    public float margin = 0.5f;

    float minX, maxX, minY, maxY;

    void Start()
    {
        renderer_ = GetComponent<SpriteRenderer>();
        defaultExplosionEmmitionTimer_ = explosionEmmitionTimer_;

        float halfH = camera_.orthographicSize;
        float halfW = halfH * camera_.aspect;
        Vector3 camPos = camera_.transform.position;

        minX = camPos.x - halfW + margin;
        maxX = camPos.x + halfW - margin;
        minY = camPos.y - halfH + margin;
        maxY = camPos.y + halfH - margin;
    }

    protected override void Update()
    {
        if (!isGet)
        {
            MoveInsideScreen();
            return;
        }

        explosionTimer_ -= Time.deltaTime;
        if (explosionEmmitionTimer_ <= 0f) return;

        UpdateClusterExplosion();
    }

    public override void Get()
    {
        if (isGet) return;
        isGet = true;

        if (renderer_ != null) renderer_.enabled = false;
        if (transform.childCount > 0) transform.GetChild(0).gameObject.SetActive(false);
        collider_.enabled = false;

        StartCoroutine(Respawn());
    }

    void UpdateClusterExplosion()
    {
        explosionEmmitionTimer_ -= Time.deltaTime;
        if (explosionTimer_ > 0f) return;

        float randomWidth = 2f;
        Vector3 offset = new Vector3(
            Random.Range(-randomWidth, randomWidth),
            Random.Range(-randomWidth, randomWidth),
            0f
        );

        Instantiate(
            explosionPrefab_,
            transform.position + offset,
            Quaternion.identity
        );

        explosionTimer_ = explosionInterval_;
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnDelay_);

        explosionEmmitionTimer_ = defaultExplosionEmmitionTimer_;
        explosionTimer_ = 0f;
        isGet = false;

        if (renderer_ != null) renderer_.enabled = true;
        if (transform.childCount > 0) transform.GetChild(0).gameObject.SetActive(true);
        collider_.enabled = true;
    }

    void MoveInsideScreen()
    {
        Vector3 pos = transform.position;
        pos += (Vector3)(moveDir.normalized * moveSpeed * Time.deltaTime);

        if (pos.x < minX || pos.x > maxX)
        {
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            moveDir.x *= -1;
        }

        if (pos.y < minY || pos.y > maxY)
        {
            pos.y = Mathf.Clamp(pos.y, minY, maxY);
            moveDir.y *= -1;
        }

        transform.position = pos;
    }
}