using UnityEngine;

public class LevelTestSaver : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            SaveManager.Instance.Save();
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            SaveManager.Instance.Load();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            SaveManager.Instance.ResetSave();
            Debug.Log("Score Reset");
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Current Score: " + SaveManager.Instance.ActiveSaveData.Score);
        }
    }
}
