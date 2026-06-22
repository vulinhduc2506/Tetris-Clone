using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Board : MonoBehaviour
{
    public Tilemap tilemap { get; private set; }
    public Pieces activatePiece { get; private set; }
    public Pieces nextPiece { get; private set; }  // <-- new property
    public Pieces savedPiece { get; private set; } // <-- new property
    public int score { get; private set; }
    public int level { get; private set; } = 1;
    public int linesCleared { get; private set; }
    public event Action<int, int> OnScoreChanged;


    public TetrominoData[] tetrominos;
    public Vector2Int boardSize = new Vector2Int(10, 20);

    public Vector3Int spawnPosition = new Vector3Int(-1, 8, 0);
    public Vector3Int previewPosition = new Vector3Int(13, 6, 0); // <-- new property
    public Vector3Int holdPosition = new Vector3Int(-13, 6, 0);    // <-- new property

    public RectInt Bounds
    {
        get
        {
            Vector2Int position = new Vector2Int(-boardSize.x / 2, -boardSize.y / 2);
            return new RectInt(position, boardSize);
        }
    }

    private void Awake()
    {
        this.tilemap = GetComponentInChildren<Tilemap>();
        this.activatePiece = GetComponentInChildren<Pieces>();

        nextPiece = gameObject.AddComponent<Pieces>();
        nextPiece.enabled = false;

        savedPiece = gameObject.AddComponent<Pieces>();
        savedPiece.enabled = false;

        for (int i = 0; i < this.tetrominos.Length; i++)
        {
            this.tetrominos[i].Initialize();
        }
    }

    private void Start()
    {
        SetNextPiece();
        SpawnPiece();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            SwapPiece();
        }
    }

    private void SetNextPiece()
    {
        // Clear the existing piece from the board
        if (nextPiece.cells != null)
        {
            Clear(nextPiece);
        }

        // Pick a random tetromino to use
        int random = UnityEngine.Random.Range(0, tetrominos.Length);
        TetrominoData data = tetrominos[random];

        // Initialize the next piece with the random data
        // Draw it at the "preview" position on the board
        nextPiece.Initialize(this, previewPosition, data);
        Set(nextPiece);
    }

    public void SpawnPiece()
    {
        activatePiece.Initialize(this, spawnPosition, nextPiece.data);
        if (IsValidPosition(activatePiece, spawnPosition))
        {
            Set(activatePiece);
        }
        else
        {
            GameOver();
        }
        SetNextPiece();
    }

    public void SwapPiece()
    {
        // 1. Tạm nhớ dữ liệu trong rương (Nếu rương trống thì nó sẽ là mảng rỗng)
        TetrominoData savedData = savedPiece.data;

        // 2. NGAY LẬP TỨC tẩy cục gạch đang rơi trên bàn cờ đi!
        Clear(activatePiece);

        // 3. Tẩy hình ảnh gạch cũ trong rương (nếu có)
        if (savedData.cells != null)
        {
            Clear(savedPiece);
        }

        // 4. Nhét cục gạch ĐANG RƠI vào rương Hold và vẽ nó lên
        savedPiece.Initialize(this, holdPosition, activatePiece.data);
        Set(savedPiece);

        // 5. Rút gạch mới ra sân
        if (savedData.cells != null)
        {
            // Kịch bản A: Nếu rương CÓ gạch cũ -> Lôi gạch cũ ra làm gạch rơi
            activatePiece.Initialize(this, spawnPosition, savedData);
            Set(activatePiece); // Đừng quên vẽ nó ra sân
        }
        else
        {
            // Kịch bản B: Nếu rương TRỐNG (Mới ấn Hold lần đầu) -> Gọi gạch Next ra sân
            SpawnPiece();
        }
    }

    public void Set(Pieces pieces)
    {
        for (int i = 0; i < pieces.cells.Length; i++)
        {
            Vector3Int tilePosition = pieces.cells[i] + pieces.position;
            this.tilemap.SetTile(tilePosition, pieces.data.tile);
        }
    }

    public void Clear(Pieces pieces)
    {
        for (int i = 0; i < pieces.cells.Length; i++)
        {
            Vector3Int tilePosition = pieces.cells[i] + pieces.position;
            tilemap.SetTile(tilePosition, null);
        }
    }

    public bool IsValidPosition(Pieces piece, Vector3Int position)
    {
        RectInt bounds = Bounds;

        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + position;

            if (!bounds.Contains((Vector2Int)tilePosition))
            {
                return false;
            }
            if (tilemap.HasTile(tilePosition))
            {
                return false;
            }
        }

        return true;

    }

    internal void ClearLines()
    {
        RectInt bounds = Bounds;
        int row = bounds.yMin;
        int currentLinesCleared = 0;

        while (row < bounds.yMax)
        {
            if (IsLineFull(row))
            {
                LineClear(row);
                currentLinesCleared++;
                AudioManager.Instance.PlayClearLine();
            }
            else
            {
                row++;
            }
        }

        if (currentLinesCleared > 0)
        {
            CalculateScore(currentLinesCleared);
        }
    }

    private void CalculateScore(int lines)
    {
        int basePoints = 0;

        // Hệ thống điểm chuẩn Nintendo
        if (lines == 1) basePoints = 100;
        else if (lines == 2) basePoints = 300;
        else if (lines == 3) basePoints = 500;
        else if (lines == 4) basePoints = 800;

        // Cộng vào tổng điểm
        score += basePoints * level;

        // Tích lũy số hàng để lên cấp (Cứ 10 hàng thì lên 1 Level)
        linesCleared += lines;
        if (linesCleared >= level * 10)
        {
            level++;
            this.activatePiece.stepDelay = Mathf.Max(0.05f, this.activatePiece.stepDelay * 0.85f);
        }

        // DÙNG CÁI LOA PHƯỜNG HÉT LÊN: "TỔNG ĐIỂM VÀ LEVEL MỚI ĐÂY NÀY!"
        OnScoreChanged?.Invoke(score, level);

    }

    private void LineClear(int row)
    {
        RectInt bounds = Bounds;

        // Clear all tiles in the row
        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            Vector3Int position = new Vector3Int(col, row, 0);
            tilemap.SetTile(position, null);
        }

        // Shift every row above down one
        while (row < bounds.yMax)
        {
            for (int col = bounds.xMin; col < bounds.xMax; col++)
            {
                Vector3Int position = new Vector3Int(col, row + 1, 0);
                TileBase above = tilemap.GetTile(position);

                position = new Vector3Int(col, row, 0);
                tilemap.SetTile(position, above);
            }

            row++;
        }
    }

    private bool IsLineFull(int row)
    {
        RectInt bounds = Bounds;
        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            Vector3Int position = new Vector3Int(col, row, 0);
            if (!tilemap.HasTile(position))
            {
                return false;
            }
        }

        return true;
    }

    public void GameOver()
    {
        tilemap.ClearAllTiles();
        
        // BÁO CÁO CHO SẾP TỔNG: "Game over rồi anh ơi!"
        GameManager.Instance.TriggerGameOver();
        AudioManager.Instance.PlayGameOver();
    }

    // ĐẺ THÊM HÀM NÀY ĐỂ GAMEMANAGER GỌI KHI ẤN "START" HOẶC "RESTART"
    public void NewGame()
    {
        tilemap.ClearAllTiles();
        score = 0;
        level = 1;
        linesCleared = 0;
        this.activatePiece.stepDelay = 1f; 
        OnScoreChanged?.Invoke(score, level); // Reset số trên UI

        // // Xóa gạch cũ trong Hold và Next (nếu đang lưu từ ván trước)
        // if (savedPiece.cells != null) Clear(savedPiece);
        // if (nextPiece.cells != null) Clear(nextPiece);
        
        // Khởi động lại vòng luân hồi
        SetNextPiece();
        SpawnPiece();
    }
}
