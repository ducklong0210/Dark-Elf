using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEditorInternal;

public class AutoSpriteSlicer : Editor
{
    // Tạo một nút bấm trên thanh công cụ của Unity (Tools -> Auto Slice Sprites)
    [MenuItem("Tools/Auto Slice Selected Sprites")]
    public static void SliceSprites()
    {
        // Lấy tất cả các đối tượng đang được bôi đen chọn trong cửa sổ Project
        Object[] selectedObjects = Selection.objects;
        int processedCount = 0;

        foreach (Object obj in selectedObjects)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            TextureImporter textureImporter = AssetImporter.GetAtPath(path) as TextureImporter;

            // Kiểm tra nếu đối tượng được chọn đúng là file ảnh
            if (textureImporter != null)
            {
                // 1. Ép file ảnh chuyển sang chế độ Multiple
                textureImporter.spriteImportMode = SpriteImportMode.Multiple;
                
                // 2. Cấu hình độ mượt, nén ảnh nếu cần (giữ nguyên cấu hình cũ)
                TextureImporterSettings tiSettings = new TextureImporterSettings();
                textureImporter.ReadTextureSettings(tiSettings);
                textureImporter.SetTextureSettings(tiSettings);

                // 3. Đọc dữ liệu pixel của ảnh để chuẩn bị chạy thuật toán Auto Slice
                Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (texture != null)
                {
                    // Thuật toán tự tìm vùng biên ẩn (chứa pixel màu) của Unity
                    Rect[] rects = InternalSpriteUtility.GenerateAutomaticSpriteRectangles(texture, 0, 0);
                    
                    List<SpriteMetaData> metaDataList = new List<SpriteMetaData>();

                    for (int i = 0; i < rects.Length; i++)
                    {
                        SpriteMetaData metaData = new SpriteMetaData();
                        metaData.rect = rects[i];
                        metaData.name = texture.name + "_" + i;
                        
                        // Đặt tâm Pivot ở CHÍNH GIỮA DƯỚI CHÂN (Bottom = 0.5f, 0f) 
                        // Nếu muốn để giữa rốn nhân vật thì đổi thành (0.5f, 0.5f)
                        metaData.alignment = (int)SpriteAlignment.Center;
                        metaData.pivot = new Vector2(0.5f, 0f); 

                        metaDataList.Add(metaData);
                    }

                    // 4. Ghi đè dữ liệu khung cắt mới vào file ảnh
                    textureImporter.spritesheet = metaDataList.ToArray();
                    
                    // Lưu lại và Re-import file ảnh
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                    processedCount++;
                }
            }
        }

        // Báo cáo kết quả
        Debug.Log($"[Auto Slice] Đã xử lý tự động thành công {processedCount} file ảnh!");
    }
}