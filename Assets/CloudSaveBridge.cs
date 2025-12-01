using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.CloudSave;

public static class CloudSaveBridge
{
    // Cloud Save tarafındaki dosya anahtarı (nokta yok!)
    private const string CloudFileKey = "player_save";

    /// <summary>
    /// Mevcut GameData'yı önce local JSON'a yazar,
    /// sonra aynı dosyayı Cloud Save'e upload eder.
    /// </summary>
    public static async Task SaveGameToCloudAsync(GameData gameData)
    {
        if (gameData == null)
        {
            Debug.LogWarning("SaveGameToCloudAsync: gameData is null.");
            return;
        }

        // 1) Eski sisteminle local'e kaydet
        SaveLoad.Save(gameData);

        string path = SaveLoad.SaveFilePath;
        if (!File.Exists(path))
        {
            Debug.LogWarning($"SaveGameToCloudAsync: local save file not found: {path}");
            return;
        }

        try
        {
            using (var stream = File.OpenRead(path))
            {
                await CloudSaveService.Instance.Files.Player.SaveAsync(CloudFileKey, stream);
            }

            Debug.Log("Cloud save OK (file uploaded).");
        }
        catch (Exception e)
        {
            Debug.LogError($"Cloud save upload failed: {e}");
        }
    }

    /// <summary>
    /// CloudSave'den dosyayı indirir, local save.json'a yazar,
    /// sonra SaveLoad.Load ile GameData'ya uygular.
    /// Returns: true = cloud'dan veri geldi, false = cloud'da kayıt yok veya hata.
    /// </summary>
    public static async Task<bool> LoadGameFromCloudAsync(GameData gameData)
    {
        if (gameData == null)
        {
            Debug.LogWarning("LoadGameFromCloudAsync: gameData is null.");
            return false;
        }

        try
        {
            byte[] bytes = await CloudSaveService.Instance.Files.Player.LoadBytesAsync(CloudFileKey);
            string path = SaveLoad.SaveFilePath;

            // local dosyayı overwrite et
            File.WriteAllBytes(path, bytes);

            // Eski Load sistemini kullan
            SaveLoad.Load(gameData);

            Debug.Log("Cloud save OK (file downloaded + applied).");
            return true;
        }
        catch (Unity.Services.CloudSave.CloudSaveException cse)
        {
            // Örneğin dosya yoksa veya yetki problemi varsa buraya düşer
            Debug.LogWarning($"Cloud save load failed: {cse.Reason}");
            return false;
        }
        catch (Exception e)
        {
            Debug.LogError($"Cloud save load failed (unexpected): {e}");
            return false;
        }
    }
}