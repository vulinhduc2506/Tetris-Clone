using System;
using UnityEngine;

// 1. ĐỊNH NGHĨA CÁC TRẠNG THÁI (STATE MACHINE)
public enum GameState
{
    MainMenu,
    Playing,
    Paused,
    GameOver,
    Quit
}

public class GameManager : MonoBehaviour
{
    // 2. SINGLETON PATTERN: Đảm bảo trên đời chỉ có 1 thằng GameManager
    public static GameManager Instance { get; private set; }

    public GameState State { get; private set; }

    // Cái loa phường để báo cho thằng UIManager biết mà bật/tắt các Panel
    public event Action<GameState> OnStateChanged;

    private void Awake()
    {
        // GÓC KHUẤT SINGLETON: Nhỡ có 2 thằng GameManager trong Scene thì sao? Giết thằng mới đẻ!
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // Vừa vào game là tống thẳng ra Main Menu
        ChangeState(GameState.MainMenu);
    }

    // 3. HÀM CHUYỂN TRẠNG THÁI CỐT LÕI
    private void ChangeState(GameState newState)
    {
        State = newState;
        
        // Quản lý dòng thời gian dựa trên State
        if (newState == GameState.Paused || newState == GameState.MainMenu || newState == GameState.GameOver)
        {
            Time.timeScale = 0f; // Đóng băng thời gian
        }
        else if (newState == GameState.Playing)
        {
            Time.timeScale = 1f; // Chảy thời gian bình thường
        }

        // Hét lên cho thằng UIManager nghe thấy để nó đổi giao diện
        OnStateChanged?.Invoke(newState);
    }

    // --- CÁC NÚT BẤM DÀNH CHO UI GỌI VÀO ---

    public void StartGame()
    {
        ChangeState(GameState.Playing);
        // Tí nữa thằng Board sẽ phải viết hàm NewGame() để set điểm về 0 và dọn bàn cờ
        FindObjectOfType<Board>().NewGame(); 
    }

    public void PauseGame()
    {
        if (State == GameState.Playing) {
            ChangeState(GameState.Paused);
        }
    }

    public void ResumeGame()
    {
        if (State == GameState.Paused) {
            ChangeState(GameState.Playing);
        }
    }

    public void TriggerGameOver()
    {
        ChangeState(GameState.GameOver);
    }

    public void ReturnToMenu()
    {
        ChangeState(GameState.MainMenu);
    }

    public void QuitGame()
    {
        ChangeState(GameState.Quit);
    }
}