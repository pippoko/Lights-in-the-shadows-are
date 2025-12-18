using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

//ローディング画面付きのシーン移動処理
public class SceneLoader_withLoading : MonoBehaviour
{
    [SerializeField] private string sceneName; // 移動先のシーン名
    [SerializeField] private GameObject loadingPanel; // ローディング画面の
    [SerializeField] private Slider loadingBar; // ローディングバーのUI要素

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        loadingPanel.SetActive(false); // ローディング画面を非表示にする
    }

    public void LoadScene()
    {
        loadingPanel.SetActive(true); // ローディング画面を表示する
        StartCoroutine(LoadSceneAsync());
    }

    IEnumerator LoadSceneAsync()
    {
        yield return new WaitForSeconds(0.5f); // 少し待機してからローディング画面を表示
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false; // シーンの自動切り替えを無効にする

        // ローディングバーの初期化
        loadingBar.value = 0f;

        while (asyncLoad.progress < 0.9f)
        {
            // ローディングバーの進捗を更新
            loadingBar.value = asyncLoad.progress;
            yield return null; // 次のフレームまで待機
        }

        loadingBar.value = 1f; // 完了時にローディングバーを100%に設定
        yield return new WaitForSeconds(0.3f); // ローディング完了後、少し待機
        asyncLoad.allowSceneActivation = true; // シーンの自動切り替えを有効にする

    }
}
