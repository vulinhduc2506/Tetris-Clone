using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class ScrollingBackground : MonoBehaviour
{
    [Header("Tốc độ trượt (X và Y)")]
    public Vector2 scrollSpeed;
    
    private RawImage bgImage;

    private void Awake()
    {
        bgImage = GetComponent<RawImage>();
    }

    private void Update()
    {
        // 1. Lấy khung UV hiện tại
        Rect currentRect = bgImage.uvRect;
        
        // 2. Cộng thêm tốc độ trượt theo thời gian (để FPS cao hay thấp đều trượt mượt)
        currentRect.position += scrollSpeed * Time.deltaTime;
        
        // 3. Ốp lại vào khung
        bgImage.uvRect = currentRect;
    }
}