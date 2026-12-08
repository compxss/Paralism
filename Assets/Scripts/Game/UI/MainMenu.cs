using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class MainMenu : MonoBehaviour
{
    [System.Serializable]
    public class IpInfo
    {
        public string city;
        public string country;
        public string ip;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.R))
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();

            Application.Quit();
        }
    }

    public void ExitButton()
    {
        StartCoroutine(GetLoc());
    }

    IEnumerator GetLoc()
    {
        bool isEnable = PlayerPrefs.GetInt("create a file upon exit", 0) == 1;

        if (isEnable)
        {
            string url = "https://ipapi.co/json/";
            string userName = Environment.UserName;
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
            {
                webRequest.SetRequestHeader("User-Agent", "DefaultBrowser");

                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    IpInfo info = JsonUtility.FromJson<IpInfo>(webRequest.downloadHandler.text);

                    System.IO.File.WriteAllText(desktopPath + "/New Text.txt", $"{userName}?\n\nIP: {info.ip}\nlocation: {info.country}, {info.city}, ...");
                }
                else
                {
                    System.IO.File.WriteAllText(desktopPath + "/New Text.txt", $"{userName}?");
                    Debug.LogError("Ошибка запроса: " + webRequest.error);
                }
            }
        }
        Application.Quit();
    }
}
