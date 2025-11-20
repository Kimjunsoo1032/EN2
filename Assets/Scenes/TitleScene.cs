using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    [SerializeField]
    string gameScene = "GameScene";

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(gameScene);
        }
    }

    public void OnClickStart()
    {
        SceneManager.LoadScene(gameScene);
    }
}