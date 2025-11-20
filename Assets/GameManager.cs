using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [SerializeField] AudioClip bgmClip_;
    AudioSource audioSource_;

    [SerializeField, Header("Prefabs")]
    private Explosion explosionPrefab_;
    private Camera mainCamera_;
    [SerializeField]
    private GameObject reticlePrefab_;
    [SerializeField]
    private Missile missilePrefab_;
    [SerializeField]
    private Meteor meteorPrefab_;
    [SerializeField, Header("MeteorSpawner")]
    private BoxCollider2D ground_;
    [SerializeField]
    private float meteorInterval_ = 1f;

    private float meteorTimer_;

    [SerializeField]
    private List<Transform> spawnPositions_;

    [SerializeField, Header("ScoreUISettings")]
    private ScoreText scoreText_;
    private int score_;

    [SerializeField, Header("LifeUISettings")]
    private LifeBar lifeBar_;
    [SerializeField]
    private float maxLife_ = 10f;
    private float life_;

    [SerializeField, Header("GameOverUI")]
    private GameObject gameOverUI_;
    [SerializeField]
    private GameObject spaceTextUI_;

    [SerializeField]
    private string titleSceneName = "TitleScene";

    private bool isGameOver_ = false;

    public void AddScore(int point)
    {
        score_ += point;
        scoreText_.SetScore(score_);
    }

    public void Damage(int point)
    {
        if (isGameOver_) return;

        life_ -= point;
        UpdateLifeBar();

        if (life_ <= 0f)
        {
            life_ = 0f;
            UpdateLifeBar();
            GameOver();
        }
    }

    void Start()
    {
        audioSource_ = GetComponent<AudioSource>();
        if (bgmClip_ != null)
        {
            audioSource_.clip = bgmClip_;
            audioSource_.loop = true;
            audioSource_.Play();
        }

        GameObject mainCameraObject = GameObject.FindGameObjectWithTag("MainCamera");
        mainCameraObject.TryGetComponent(out mainCamera_);

        ResetLife();

        if (gameOverUI_ != null) gameOverUI_.SetActive(false);
        if (spaceTextUI_ != null) spaceTextUI_.SetActive(false);
    }

    void Update()
    {
        if (isGameOver_)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ReturnToTitle();
            }
            return;
        }

        if (Input.GetMouseButtonDown(0))
            GenerateMissle();

        UpdateMeteorTimer();
    }

    private void GenerateMissle()
    {
        Vector3 clickPosition = mainCamera_.ScreenToWorldPoint(Input.mousePosition);
        clickPosition.z = 0f;

        GameObject reticle = Instantiate(reticlePrefab_, clickPosition, Quaternion.identity);
        Vector3 launchPosition = new Vector3(0f, -3f, 0f);
        Missile missile = Instantiate(missilePrefab_, launchPosition, Quaternion.identity);
        missile.Setup(reticle);
    }

    private void UpdateMeteorTimer()
    {
        meteorTimer_ -= Time.deltaTime;
        if (meteorTimer_ > 0f) return;
        meteorTimer_ += meteorInterval_;
        GenerateMeteor();
    }

    private void GenerateMeteor()
    {
        int max = spawnPositions_.Count;
        int posIndex = Random.Range(0, max);
        Vector3 spawnPosition = spawnPositions_[posIndex].position;

        Meteor meteor = Instantiate(
            meteorPrefab_,
            spawnPosition,
            Quaternion.identity);
        meteor.Setup(ground_, this, explosionPrefab_);
    }

    private void ResetLife()
    {
        life_ = maxLife_;
        UpdateLifeBar();
    }

    private void UpdateLifeBar()
    {
        float lifeRatio = Mathf.Clamp01(life_ / maxLife_);
        lifeBar_.SetGaugeRatio(lifeRatio);
    }

    private void GameOver()
    {
        isGameOver_ = true;

        if (gameOverUI_ != null)
            gameOverUI_.SetActive(true);

        if (spaceTextUI_ != null)
            spaceTextUI_.SetActive(true);
    }

    private void ReturnToTitle()
    {
        SceneManager.LoadScene(titleSceneName);
    }
}