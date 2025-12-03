using System;
using UnityEngine;
using UnityEngine.UIElements;

public class MenuController : MonoBehaviour
{
    [SerializeField] private UIDocument menuUI;
    private VisualElement _rootElement;

    [SerializeField] private NetworkManager networkManager;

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
            debug.text = "Cargando datos de usuario..."; 

            networkManager.GetUserData(
                onSuccess: (userData) => {
                    debug.text = $"Usuari rebut:\nNom: {userData.name}\nEdat: {userData.age}";
                },
                onError: (errorText) => {
                    debug.text = $"Error JSON: {errorText}";
                }
            );
        };
    }

    void Update()
    {
        
    }
}
