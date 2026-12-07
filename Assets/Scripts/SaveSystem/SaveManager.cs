using UnityEngine;

public class SaveManager : MonoBehaviour
{
    private static SaveManager _instance;
    public static SaveManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<SaveManager>();

                if (_instance == null)
                {
                    GameObject newGo = new GameObject();
                    _instance = newGo.AddComponent<SaveManager>();
                    newGo.name = "DataManager";
                    DontDestroyOnLoad(newGo);
                }
            }

            return _instance;
        }
    }

    public SaveData ActiveSaveData { get; private set; } = new SaveData();

    public void Save()
    {
        SaveSystem.SaveToFile(ActiveSaveData);
    }

    public void Load()
    {
        ActiveSaveData = SaveSystem.LoadFromFile();
    }

    public void ResetSave()
    {
        ActiveSaveData = SaveSystem.CreateNewSaveFile();
    }
}
       
   
