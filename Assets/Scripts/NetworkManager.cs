using System;
using UnityEngine;
using System.Collections;
using UnityEngine.Networking;

public class NetworkManager : MonoBehaviour
{
    [SerializeField] private string helloUrl = "http://localhost:5001/hello";

    [SerializeField] private string userUrl = "http://localhost:5001/user";
    
    void Start()
    {
        //StartCoroutine(FetchHelloMessage());
    }

    public void RunHelloRequest(Action<string> onSuccess, Action<string> onError)
    {
        StartCoroutine(GetTextFromServer(onSuccess, onError));
    }

    private IEnumerator GetTextFromServer(Action<string> onSuccess, Action<string> onError)
    {
        Debug.Log($"Enviant petició GET a {helloUrl}");

        using (UnityWebRequest request = UnityWebRequest.Get(helloUrl))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError ||
                request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error fetching hello message: " + request.error);
                onError?.Invoke(request.error);
            }
            else
            {
                string responseText = request.downloadHandler.text;
                Debug.Log($"Received hello message: {responseText}");

                onSuccess?.Invoke(responseText);
            }
        }
    }

    public void GetUserData(Action<UserData> onSuccess, Action<string> onError)
    {
        StartCoroutine(GetUserDataCoroutine(onSuccess, onError));
    }

    private IEnumerator GetUserDataCoroutine(Action<UserData> onSuccess, Action<string> onError)
    {
        Debug.Log($"Enviant petició GET (JSON) a: {userUrl}");

        using (UnityWebRequest request = UnityWebRequest.Get(userUrl))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Error en la petició (JSON): {request.error}");
                onError?.Invoke(request.error);
            }
            else
            {
                string json = request.downloadHandler.text;
                Debug.Log($"JSON rebut: {json}");

                try
                {
                    UserData data = JsonUtility.FromJson<UserData>(json);
                    
                    if (data == null)
                    {
                        onError?.Invoke("El JSON es válido pero JsonUtility retornó null.");
                    }
                    else
                    {
                        onSuccess?.Invoke(data);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error deserialitzant JSON: {e.Message}");
                    onError?.Invoke("Error al procesar los datos JSON.");
                }
            }
        }
    }

    [ContextMenu("Test HTTP / GET Hello Message")]
    public void ContextTestHelloRequest()
    {
        StartCoroutine(GetTextFromServer(
            (data) => { Debug.Log("Test Éxito: " + data); },
            (error) => { Debug.LogError("Test Error: " + error); }
        ));
    }
}
