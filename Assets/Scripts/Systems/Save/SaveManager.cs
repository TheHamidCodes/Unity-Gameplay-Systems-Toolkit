using System.IO;
using UnityEngine;
using UnityEngine.Events;

public class SaveManager : MonoBehaviour
{
    [SerializeField] private string saveFileName = "save.json";

    public UnityEvent OnSaved;
    public UnityEvent OnSaveDeleted;
    public UnityEvent<string> OnSaveError;

    private string SavePath => Path.Combine(Application.persistentDataPath, saveFileName);

    public void SaveGame(GameData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data);
            File.WriteAllText(SavePath, json);
            OnSaved?.Invoke();
        }
        catch (IOException ex)
        {
            Debug.LogError(ex.Message);
            OnSaveError?.Invoke(ex.Message);
        }
    }

    public GameData LoadGame()
    {
        try
        {
            if (!File.Exists(SavePath))
                return new GameData { Level = 1, Score = 0 };

            string json = File.ReadAllText(SavePath);
            return JsonUtility.FromJson<GameData>(json);
        }
        catch (IOException ex)
        {
            Debug.LogError(ex.Message);
            OnSaveError?.Invoke(ex.Message);
            return new GameData { Level = 1, Score = 0 };
        }
    }

    public void DeleteSave()
    {
        try
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
                OnSaveDeleted?.Invoke();
            }
        }
        catch (IOException ex)
        {
            Debug.LogError(ex.Message);
            OnSaveError?.Invoke(ex.Message);
        }
    }
}
