using System;
using UnityEngine;
using UnityEngine.UIElements;

public class MenuController : MonoBehaviour
{
    [SerializeField] private UIDocument menuUI;
    private VisualElement _rootElement;

    [SerializeField] private NetworkManager networkManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rootElement = menuUI.rootVisualElement;
        Button HelloBtn = _rootElement.Q<Button>("HelloBtn");
        Button JsonBtn = _rootElement.Q<Button>("JsonBtn");
        Label debug = _rootElement.Q<Label>("Debug");
        
        HelloBtn.clicked += () => {
            Debug.Log("HelloBtn Button Clicked");
            debug.text = "HelloBtn Button Clicked";

            networkManager.RunHelloRequest(
                onSuccess: (responsetText) => {
                    debug.text = $"Resposta del servidor: {responsetText}";
                },
                onError: (errorText) => {
                    debug.text = $"Error del servidor: {errorText}";
                }
            );
        };

        JsonBtn.clicked += () => {
            Debug.Log("JsonBtn Button Clicked");
            debug.text = "JsonBtn Button Clicked";
        };
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
