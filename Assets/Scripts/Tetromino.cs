using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public enum Tetromino
{
    I,O,T,J,L,S,Z
}

[System.Serializable]
public struct TetrominoData
{
    public Tetromino tetromino;
    public Tile tile;

    // Tọa độ cấu tạo nên hình khối
    public Vector2Int[] cells { get; private set; }
    // Tọa độ dùng để thuật toán "đá tường" (Wall Kick) khi xoay bị vướng
    public Vector2Int[,] wallKicks { get; private set; }

    // Móc nối dữ liệu từ file Data tĩnh vào struct này
    public void Initialize()
    {
        this.cells = Data.Cells[this.tetromino];
        this.wallKicks = Data.WallKicks[this.tetromino];
    }
}
