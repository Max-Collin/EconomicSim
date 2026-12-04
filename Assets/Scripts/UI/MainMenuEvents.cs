using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class MainMenuEvents : MonoBehaviour
{
    private UIDocument document;
    private Button startButton;

    private void Awake()
    {
        document = GetComponent<UIDocument>();
        startButton = document.rootVisualElement.Q<Button>("StartButton") as Button;
        startButton.RegisterCallback<ClickEvent>(OnStartButtonClicked);
    }

    private void OnDisable()
    {
        startButton.UnregisterCallback<ClickEvent>(OnStartButtonClicked);
    }

    private void OnStartButtonClicked(ClickEvent clickEvent){
        Debug.Log("OnStartButtonClicked");
    }
}

