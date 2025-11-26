using System;
using UnityEngine;
using System.Collections;
using UnityEngine.Networking;

public class NetworkManager : MonoBehaviour
{
    [SerializeField] private string helloUrl = "http://localhost:5001/hello";
    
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

    [ContextMenu("Test HTTP / GET Hello Message")]
    public void ContextTestHelloRequest()
    {
        StartCoroutine(GetTextFromServer(
            (data) => { Debug.Log("Test Éxito: " + data); },
            (error) => { Debug.LogError("Test Error: " + error); }
        ));
    }
}
