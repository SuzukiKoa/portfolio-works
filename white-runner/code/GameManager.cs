using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using unityroom.Api;

public class GameManager : MonoBehaviour
{
    [Header("Resources パス（Roads/Easy など）")]
    [SerializeField] private string roadsRootPath = "Roads";

    [Header("生成・削除・スクロール")]
    [SerializeField] private float scrollSpeed = 25f;
    [SerializeField] private float aheadDistance = 500f;  // 常に確保しておきたい前方距離
    [SerializeField] private float despawnBuffer = 20f;

    [Header("難易度切り替え（距離）")]
    [SerializeField] private float phase1Score = 500f;
    [SerializeField] private float phase2Score = 1500f;
    [SerializeField] private float phase3Score = 3000f;
    [SerializeField] private float phase4Score = 5000f;
    [SerializeField] private float phase5Score = 10000f;

    [Header("UI")]
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverScoreText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button titleButton;
    [SerializeField] private string titleSceneName = "TitleScene";

    [Header("参照")]
    [SerializeField] private Transform player;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("演出")]
    [SerializeField] private float gameOverDelay = 1.5f; // 演出待ち時間
    [SerializeField] private ConfettiBurst confetti;
    [SerializeField] private PulseOnce scoreTextPulse; // ScoreTextにアタッチする新規スクリプト

    [Header("ハイスコア")]
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text newRecordText; // 「New Record !」表示用、通常は非表示

    [Header("W/S 速度操作")]
    [SerializeField] private float fastSpeedMultiplier = 2f;
    [SerializeField] private float fastScoreMultiplier = 2.5f;
    [SerializeField] private float slowSpeedMultiplier = 0.5f;
    [SerializeField] private float slowScoreMultiplier = 0.25f;
    [SerializeField] private PlayerController playerController; // ハンドリング速度も連動させる

    [Header("速度演出")]
    [SerializeField] private TMP_Text scoreArrowLeft;
    [SerializeField] private TMP_Text scoreArrowRight;

    float gameSpeedMultiplier = 1f;
    float scoreMultiplier = 1f;

    const string HighScoreKey = "HighScore";

    // 難易度別プレハブ
    readonly List<RoadSegment> easyRoads = new List<RoadSegment>();
    readonly List<RoadSegment> normalRoads = new List<RoadSegment>();
    readonly List<RoadSegment> hardRoads = new List<RoadSegment>();
    readonly List<RoadSegment> expertRoads = new List<RoadSegment>();

    RoadSegment roadStraightPrefab;

    readonly List<RoadSegment> activeRoads = new List<RoadSegment>();
    float score;
    bool isPlaying;
    Transform lastEndPoint;

    float cumulativeLength; // これまで生成した道の累積距離

    int lastMilestone = 0;

    void Awake()
    {
        LoadRoadPrefabs();
    }

    void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (retryButton != null) retryButton.onClick.AddListener(Retry);
        if (titleButton != null) titleButton.onClick.AddListener(GoToTitle);

        if (playerHealth != null)
            PlayerHealth.OnDeath += HandleGameOver;

        if (roadStraightPrefab == null && FirstAvailable() == null)
        {
            Debug.LogError("道プレハブが1つも読み込めませんでした。Resources/Roads 以下を確認してください。");
            return;
        }

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameBgm();

        GenerateInitialCourse();
        StartCoroutine(CountdownAndStart());
    }

    void OnDestroy()
    {
        PlayerHealth.OnDeath -= HandleGameOver;
    }

    void Update()
    {
        //if (Time.deltaTime > 0.05f) // 20fps以下に落ちた瞬間だけ記録
        //    Debug.LogWarning($"重いフレーム deltaTime={Time.deltaTime:F3} activeRoads={activeRoads.Count}");

        if (!isPlaying) return;

        UpdateSpeedInput(); // ← 追加

        // Debug.Log($"activeRoads={activeRoads.Count} 残距離={cumulativeLength - score:F1}");
        ScrollRoads();
        DespawnOldRoads();
        UpdateNextRoadHighlight();
        //Debug.Log($"EnsureRoadAhead呼び出し前 cumulativeLength={cumulativeLength:F1} score={score:F1} 差={cumulativeLength - score:F1} aheadDistance={aheadDistance}");
        EnsureRoadAhead();
        UpdateScore();
    }

    // ========== 読み込み ==========
    void LoadRoadPrefabs()
    {
        easyRoads.Clear();
        normalRoads.Clear();
        hardRoads.Clear();
        expertRoads.Clear();

        easyRoads.AddRange(LoadRoadFolder($"{roadsRootPath}/Easy"));
        normalRoads.AddRange(LoadRoadFolder($"{roadsRootPath}/Normal"));
        hardRoads.AddRange(LoadRoadFolder($"{roadsRootPath}/Hard"));
        expertRoads.AddRange(LoadRoadFolder($"{roadsRootPath}/Expert"));
        // botu は読み込まない

        roadStraightPrefab = FindStraight(easyRoads)
                          ?? FindStraight(normalRoads)
                          ?? FindStraight(hardRoads)
                          ?? FindStraight(expertRoads);

        if (roadStraightPrefab == null)
            roadStraightPrefab = FirstAvailable();

        // Debug.Log($"Roads loaded  Easy:{easyRoads.Count} Normal:{normalRoads.Count} Hard:{hardRoads.Count} Expert:{expertRoads.Count}");
    }

    List<RoadSegment> LoadRoadFolder(string path)
    {
        var list = new List<RoadSegment>();
        GameObject[] loaded = Resources.LoadAll<GameObject>(path);

        foreach (var go in loaded)
        {
            var seg = go.GetComponent<RoadSegment>();
            if (seg != null)
                list.Add(seg);
        }
        return list;
    }

    RoadSegment FindStraight(List<RoadSegment> list)
    {
        foreach (var seg in list)
        {
            if (seg != null && (seg.name == "Road_straight" || seg.name.Contains("straight")))
                return seg;
        }
        return null;
    }

    RoadSegment FirstAvailable()
    {
        if (easyRoads.Count > 0) return easyRoads[0];
        if (normalRoads.Count > 0) return normalRoads[0];
        if (hardRoads.Count > 0) return hardRoads[0];
        if (expertRoads.Count > 0) return expertRoads[0];
        return null;
    }

    // ========== 難易度に応じた抽選 ==========
    RoadSegment GetRandomRoadForCurrentPhase()
    {
        var pool = new List<RoadSegment>();

        if (score < phase1Score)
        {
            AddWeighted(pool, easyRoads, 10);
        }
        else if (score < phase2Score)
        {
            AddWeighted(pool, easyRoads, 3);
            AddWeighted(pool, normalRoads, 7);
        }
        else if (score < phase3Score)
        {
            AddWeighted(pool, easyRoads, 1);
            AddWeighted(pool, normalRoads, 6);
            AddWeighted(pool, hardRoads, 3);
        }
        else if (score < phase4Score)
        {
            AddWeighted(pool, normalRoads, 3);
            AddWeighted(pool, hardRoads, 7);
        }
        else if (score < phase5Score)
        {
            AddWeighted(pool, hardRoads, 6);
            AddWeighted(pool, expertRoads, 4);
        }
        else
        {
            AddWeighted(pool, expertRoads, 10);
        }

        if (pool.Count == 0)
            return FirstAvailable();

        return pool[Random.Range(0, pool.Count)];
    }

    void AddWeighted(List<RoadSegment> pool, List<RoadSegment> source, int weight)
    {
        if (source == null || source.Count == 0 || weight <= 0) return;

        for (int w = 0; w < weight; w++)
            pool.AddRange(source);
    }

    // ========== 初期コース ==========
    void GenerateInitialCourse()
    {
        // Debug.Log($"GenerateInitialCourse開始 roadStraightPrefab={roadStraightPrefab?.name}");


        if (roadStraightPrefab == null)
        {
            Debug.LogError("直線プレハブがありません");
            return;
        }

        // 最初の1本
        RoadSegment first = Instantiate(roadStraightPrefab, new Vector3(0f, 0f, 5f), Quaternion.identity);
        activeRoads.Add(first);
        lastEndPoint = first.endPoint;

        cumulativeLength += first.Length;
        first.endScore = cumulativeLength;

        // 直線あと4本
        for (int i = 0; i < 4; i++)
            SpawnRoad(roadStraightPrefab, lastEndPoint);

        // ランダム5本（序盤なので主に Easy）
        for (int i = 0; i < 5; i++)
        {
            RoadSegment prefab = GetRandomRoadForCurrentPhase();
            if (prefab == null) break;
            SpawnRoad(prefab, lastEndPoint);
        }
    }

    // ========== 連結生成 ==========
    void SpawnRoad(RoadSegment prefab, Transform connectToEndPoint)
    {
        if (prefab == null || connectToEndPoint == null)
        {
            Debug.LogError("SpawnRoad: prefab または connectToEndPoint が null");
            return;
        }

        RoadSegment seg = Instantiate(prefab);
        Transform start = seg.startPoint;

        if (start == null || seg.endPoint == null)
        {
            Debug.LogError($"SpawnRoad: {prefab.name} の startPoint / endPoint が未設定");
            Destroy(seg.gameObject);
            return;
        }

        // 回転合わせ
        Quaternion deltaRot = connectToEndPoint.rotation * Quaternion.Inverse(start.rotation);
        seg.transform.rotation = deltaRot * seg.transform.rotation;

        // 位置合わせ（回転後の start を使用）
        seg.transform.position += connectToEndPoint.position - start.position;

        float error = Vector3.Distance(start.position, connectToEndPoint.position);
        if (error > 0.01f)
            Debug.LogWarning($"接続ずれ: {error:F4} m  prefab={prefab.name}");

        seg.endScore = score;
        activeRoads.Add(seg);
        lastEndPoint = seg.endPoint;

        cumulativeLength += seg.Length;
        seg.endScore = cumulativeLength;
        // Debug.Log($"Spawn: {prefab.name} Length={seg.Length:F1} cumulativeLength={cumulativeLength:F1} score={score:F1}");
    }

    // ========== スクロール ==========
    void ScrollRoads()
    {
        if (player == null) return;

        float delta = scrollSpeed * gameSpeedMultiplier * Time.deltaTime;
        Vector3 move = -player.forward * delta;

        for (int i = 0; i < activeRoads.Count; i++)
        {
            if (activeRoads[i] != null)
                activeRoads[i].transform.position += move;
        }

        score += delta * scoreMultiplier;
    }

    // ========== 削除（プレイヤー後方） ==========
    void DespawnOldRoads()
    {
        while (activeRoads.Count > 0)
        {
            RoadSegment old = activeRoads[0];
            if (old == null) { activeRoads.RemoveAt(0); continue; }

            // 実際の距離で安全確認（理論値scoreに頼らない）
            float distToPlayer = Vector3.Distance(old.endPoint.position, player.position);
            bool tooClose = distToPlayer < 30f; // 30m以内ならまだ危険、消さない

            if (tooClose) break;

            if (score < old.endScore + despawnBuffer) break;

            if (lastEndPoint == old.endPoint)
                lastEndPoint = activeRoads.Count > 1 ? activeRoads[1].endPoint : null;

            Destroy(old.gameObject);
            activeRoads.RemoveAt(0);
        }
    }

    void UpdateNextRoadHighlight()
    {
        for (int i = 0; i < activeRoads.Count; i++)
        {
            if (activeRoads[i] != null)
                activeRoads[i].SetHighlight(i == 0 || i == 1 || i == 2);
        }
    }

    // ========== 前方生成 ==========
    void EnsureRoadAhead()
    {
        if (lastEndPoint == null)
        {
            Debug.LogWarning("EnsureRoadAhead: lastEndPointがnull");
            return;
        }

        int guard = 0;
        while (cumulativeLength - score < aheadDistance && guard < 20)
        {
            RoadSegment prefab = GetRandomRoadForCurrentPhase();
            if (prefab == null)
            {
                Debug.LogWarning("EnsureRoadAhead: prefabがnull(抽選失敗)");
                break;
            }

            SpawnRoad(prefab, lastEndPoint);
            guard++;
        }

        if (guard >= 20)
            Debug.LogWarning("EnsureRoadAhead: guard上限到達");
    }

    // ========== UI・進行 ==========
    void UpdateScore()
    {
        if (scoreText != null)
            scoreText.text = $"{score:F0} ";

        int currentMilestone = Mathf.FloorToInt(score / 1000f);
        if (currentMilestone > lastMilestone)
        {
            lastMilestone = currentMilestone;
            if (scoreTextPulse != null)
                scoreTextPulse.Play();
        }
    }

    IEnumerator CountdownAndStart()
    {
        isPlaying = false;
        if (countdownText != null) countdownText.gameObject.SetActive(true);

        string[] counts = { "3", "2", "1", "GO" };
        foreach (var c in counts)
        {
            if (countdownText != null) countdownText.text = c;
            yield return new WaitForSeconds(1f);
        }

        if (countdownText != null) countdownText.gameObject.SetActive(false);
        isPlaying = true;
    }

    void HandleGameOver()
    {
        if (!isPlaying) return;
        isPlaying = false;

        StartCoroutine(GameOverSequence());
    }

    IEnumerator GameOverSequence()
    {
        yield return new WaitForSeconds(gameOverDelay);

        float previousHighScore = PlayerPrefs.GetFloat(HighScoreKey, 0f);
        bool isNewRecord = score > previousHighScore;
        float displayHighScore = previousHighScore;

        if (isNewRecord)
        {
            PlayerPrefs.SetFloat(HighScoreKey, score);
            PlayerPrefs.Save();
            UnityroomApiClient.Instance.SendScore(1, Mathf.RoundToInt(score), ScoreboardWriteMode.HighScoreDesc);
            displayHighScore = score; // 表示用は新記録に更新
        }

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (gameOverScoreText != null)
            gameOverScoreText.text = $"NOW score : {score:F0} ";

        if (highScoreText != null)
        {
            highScoreText.text = isNewRecord
                ? $"HIGH score : {displayHighScore:F0} (before : {previousHighScore:F0})"
                : $"HIGH score : {displayHighScore:F0}";
        }

        if (newRecordText != null)
            newRecordText.gameObject.SetActive(isNewRecord);

        if (confetti != null)
            confetti.Play();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameOverBgm();
    }

    void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void GoToTitle()
    {
        if (SceneFader.Instance != null)
            SceneFader.Instance.LoadScene(titleSceneName);
        else
            SceneManager.LoadScene(titleSceneName);
    }

    void UpdateSpeedInput()
    {
        if (Input.GetKey(KeyBindings.GetKey(GameAction.Faster)))
        {
            gameSpeedMultiplier = fastSpeedMultiplier;
            scoreMultiplier = fastScoreMultiplier;
        }
        else if (Input.GetKey(KeyBindings.GetKey(GameAction.Slower)))
        {
            gameSpeedMultiplier = slowSpeedMultiplier;
            scoreMultiplier = slowScoreMultiplier;
        }
        else
        {
            gameSpeedMultiplier = 1f;
            scoreMultiplier = 1f;
        }

        if (playerController != null)
            playerController.SetSpeedMultiplier(gameSpeedMultiplier);

        if (playerHealth != null)
            playerHealth.SetSpeedMultiplier(gameSpeedMultiplier);

        UpdateSpeedArrows();
    }

    void UpdateSpeedArrows()
    {
        string arrow = "";

        if (gameSpeedMultiplier > 1f)
            arrow = "↑";
        else if (gameSpeedMultiplier < 1f)
            arrow = "↓";

        if (scoreArrowLeft != null) scoreArrowLeft.text = arrow;
        if (scoreArrowRight != null) scoreArrowRight.text = arrow;
    }
}