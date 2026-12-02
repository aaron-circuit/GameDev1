using UnityEngine;

public class GameSaver : MonoBehaviour
{

    public static GameSaver instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }


    public static void SaveGame(string saveName, Player gameData)
    {
        
        // string json = gameData.ToJSON();
        // Debug.Log("Saving game: " + saveName);
        // Debug.Log(json);

        // SavePropertyToPrefs(saveName, json);
    }

    public static Player LoadGame(string saveName)
    {
        string saveData = PlayerPrefs.GetString(saveName, "");
        Player newPlayer = new Player("LoadedPlayer");
        newPlayer.PopulatePlayerFromJSON(saveData);

        return newPlayer;
    }


    public static void SavePropertyToPrefs(string key, string value)
    {
        PlayerPrefs.SetString(key, value);
        PlayerPrefs.Save();
    }

        public static void SavePropertyToPrefs(string key, float value)
    {
        PlayerPrefs.SetFloat(key, value);
        PlayerPrefs.Save();
    }




}
