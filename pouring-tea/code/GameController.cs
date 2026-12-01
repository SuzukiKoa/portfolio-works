using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ElegantDisplay_UI : MonoBehaviour
{
    [SerializeField] private Image elegantImage;   // Canvas 上の ELEGANT Image
    [SerializeField] private TeaCup[] teaCups;     // 全ティーカップ
    private float animationTime = 2f; // ポヨン拡大時間
    private float fadeTime = 0.5f;      // フェードイン時間
    [SerializeField] private int bgmType = 0;
    private bool elegantShown = false;

    void Start()
    {
        if (elegantImage != null)
        {
            elegantImage.gameObject.SetActive(true);
            Color c = elegantImage.color;
            c.a = 0f;   // 初期透明
            elegantImage.color = c;
        }

        if (teaCups == null || teaCups.Length == 0)
        {
            teaCups = FindObjectsOfType<TeaCup>();
        }

        if(BGMManager.instance != null)
        {
            BGMManager.instance.PlayNormalBGM(bgmType);
        }
        
        
    }

    void Update()
    {
        if (!elegantShown)
        {
            bool allFull = true;
            foreach (var cup in teaCups)
            {
                if (!cup.IsFull())
                {
                    allFull = false;
                    break;
                }
            }

            if (allFull)
            {
                elegantShown = true;
                // Canvas 内で最前面に
                elegantImage.transform.SetAsLastSibling();
                StartCoroutine(ShowElegant());
            }
        }
        
        // Rキーでリトライ
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        //Escキーで帰還
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("StageSelect");
        }
    }

    IEnumerator ShowElegant()
    {
        // 勝利のBGM
        if (BGMManager.instance != null)
        {
            BGMManager.instance.PlayClearBGM();
        }
        

        // フェードイン
        float t = 0f;
        Color c = elegantImage.color;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(0f, 1f, t / fadeTime);
            elegantImage.color = c;
            yield return null;
        }
        c.a = 1f;
        elegantImage.color = c;

        // ポヨン拡大演出
        Vector3 originalScale = elegantImage.transform.localScale;
        float tt = 0f;
        while (tt < animationTime)
        {
            tt += Time.deltaTime;
            float scale = 1f + 0.5f * Mathf.Sin(tt / animationTime * Mathf.PI);
            elegantImage.transform.localScale = originalScale * scale;
            yield return null;
        }

        elegantImage.transform.localScale = originalScale;

        // 少し待ってからステージ選択画面へ（任意の秒数）
        yield return new WaitForSeconds(1f);

        // ステージ選択シーンに遷移（"StageSelect" は実際のシーン名に置き換え）
        SceneManager.LoadScene("StageSelect");
    }
}
