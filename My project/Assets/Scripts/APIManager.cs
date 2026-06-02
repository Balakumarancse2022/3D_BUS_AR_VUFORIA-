using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class APIManager : MonoBehaviour
{
    public DataHandler dataHandler;
    [SerializeField] private string apiUrl = "http://vimal-pc:3001/api/last-click";
    [SerializeField] private float fetchInterval = 0.5f; // Time in seconds

    void Start()
    {
        StartCoroutine(FetchColorDataAtIntervals());
    }

    IEnumerator FetchColorDataAtIntervals()
    {
        while (true)
        {
            yield return StartCoroutine(GetColorData());
            yield return new WaitForSeconds(fetchInterval); // Wait for interval before next fetch
        }
    }

    IEnumerator GetColorData()
    {
        UnityWebRequest request = UnityWebRequest.Get(apiUrl);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string json = request.downloadHandler.text;
            Debug.Log("Received JSON: " + json);

            ColorData data = JsonUtility.FromJson<ColorData>(json);

            // switch (data.color.ToLower())
            // {
            //     case "red":
            //         dataHandler.RedHandler();
            //         break;
            //     case "green":
            //         dataHandler.GreenHandler();
            //         break;
            //     case "blue":
            //         dataHandler.YellowHandler();
            //         break;
            //     default:
            //         Debug.LogWarning("Unknown color: " + data.color);
            //         break;
            // }
          if (!string.IsNullOrEmpty(data.colors))
{
    string[] wires = data.colors.ToLower().Split(',');

    foreach (string wire in wires)
    {
        string trimmedWire = wire.Trim();

        switch (trimmedWire)
        {
            case "red":
                dataHandler.RedHandler();
                break;
            case "green":
                dataHandler.GreenHandler();
                break;
            case "blue":
                dataHandler.YellowHandler();
                break;
            default:
                Debug.LogWarning("Unknown color: " + data.colors);
                break;
        }
    }
}
else
{
    Debug.LogWarning("Color data is null or empty.");
}
        }
        else
        {
            Debug.LogError("API Request Error: " + request.error);
        }
    }

    [System.Serializable]
    public class ColorData
    {
        public int id;
        public string colors;
        public string timestamp;
    }
}
