using UnityEngine;
using System.Collections;

public class GiganticBombItem : ItemBase
{
    [SerializeField]
    Explosion giganticExplosionPrefab_;

    [SerializeField]
    float respawnDelay_ = 5f;

    public Vector2 moveDir = Vector2.right;
    public float moveSpeed = 3f;
    public float margin = 0.5f;

    bool isActive_ = true;
    float minX, maxX, minY, maxY;
    SpriteRenderer renderer_;

    void Start()
    {
        renderer_ = GetComponent<SpriteRenderer>();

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
        if (!isActive_) return;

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

    public override void Get()
    {
        if (!isActive_) return;
        isActive_ = false;

        Instantiate(
            giganticExplosionPrefab_,
            transform.position,
            Quaternion.identity
        );

        if (renderer_ != null) renderer_.enabled = false;
        if (transform.childCount > 0) transform.GetChild(0).gameObject.SetActive(false);
        collider_.enabled = false;

        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnDelay_);

        if (renderer_ != null) renderer_.enabled = true;
        if (transform.childCount > 0) transform.GetChild(0).gameObject.SetActive(true);
        collider_.enabled = true;
        isActive_ = true;
    }
}