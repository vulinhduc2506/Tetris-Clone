using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Panels Của Game")]
    public GameObject mainMenuPanel;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject hudPanel; // Cái Panel chứa Khung Next, Hold và Điểm số

    [Header("Chữ Hiển Thị")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI levelText;

    private Board board;

    private void Awake()
    {
        board = FindObjectOfType<Board>();
    }

    // private void OnEnable()
    // {
    //     // 1. Cắm mic nghe lén Trùm cuối (GameManager)
    //     GameManager.Instance.OnStateChanged += UpdateUIState;

    //     // 2. Cắm mic nghe lén Trọng tài (Board)
    //     board.OnScoreChanged += UpdateScoreUI;
    // }

    private void Start()
    {
        // 1. Chắc chắn 100% lúc này GameManager đã ra đời
        GameManager.Instance.OnStateChanged += UpdateUIState;

        // 2. Chắc chắn Board đã được FindObjectOfType ở Awake
        board.OnScoreChanged += UpdateScoreUI;

        // 3. Cập nhật giao diện lần đầu tiên cho chuẩn State hiện tại
        UpdateUIState(GameManager.Instance.State);

        // Reset chữ trên UI lúc mới vào
        UpdateScoreUI(0, 1);
    }

    private void OnDisable()
    {
        // RÚT MIC KHI CHẾT! Rất quan trọng!
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged -= UpdateUIState;
        }
        if (board != null)
        {
            board.OnScoreChanged -= UpdateScoreUI;
        }
    }

    // --- XỬ LÝ LÝ LUỒNG BẬT/TẮT GIAO DIỆN ---
    private void UpdateUIState(GameState newState)
    {
        // GÓC KHUẤT 1: Chém chết tất cả trước khi cho phép thằng nào đó sống
        mainMenuPanel.SetActive(false);
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        hudPanel.SetActive(false);

        // Bật đúng cái cần bật
        switch (newState)
        {
            case GameState.MainMenu:
                mainMenuPanel.SetActive(true);
                break;
            case GameState.Playing:
                hudPanel.SetActive(true);
                break;
            case GameState.Paused:
                pausePanel.SetActive(true);
                hudPanel.SetActive(true); // Bật cả HUD để lúc Pause vẫn nhìn thấy điểm
                break;
            case GameState.GameOver:
                gameOverPanel.SetActive(true);
                hudPanel.SetActive(true); // Chết rồi vẫn phải khoe điểm chứ!
                break;
        }
    }

    private void UpdateScoreUI(int currentScore, int currentLevel)
    {
        scoreText.text = "SCORE\n" + currentScore.ToString("D6");
        levelText.text = "LEVEL\n" + currentLevel.ToString();
    }

    // ==========================================================
    // CÁC HÀM NÀY CHỈ ĐỂ DÙNG CHO CÁC NÚT BẤM (BUTTON) NGOÀI UI
    // Bọn nó không có não, chỉ biết chọc ngoáy gọi thằng GameManager
    // ==========================================================

    public void Btn_StartGame()
    {
        AudioManager.Instance.PlayClick();
        GameManager.Instance.StartGame();
    }
    public void Btn_PauseGame()
    {
        AudioManager.Instance.PlayClick();
        GameManager.Instance.PauseGame();
    }
    public void Btn_ResumeGame()
    {
        AudioManager.Instance.PlayClick();
        GameManager.Instance.ResumeGame();
    }
    public void Btn_RestartGame()
    {
        AudioManager.Instance.PlayClick();
        GameManager.Instance.StartGame();
    }
    public void Btn_ReturnToMenu()
    {
        AudioManager.Instance.PlayClick();
        GameManager.Instance.ReturnToMenu();
    }

    public void Btn_QuitGame()
    {
        AudioManager.Instance.PlayClick();
        GameManager.Instance.QuitGame();
    }
}