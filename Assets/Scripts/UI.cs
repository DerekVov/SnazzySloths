using JetBrains.Annotations;
using UnityEngine;

public class UI : MonoBehaviour
{
    public CanvasGroup StartScreenCanvasGroup;
    public CanvasGroup WinScreenCanvasGroup;
    public CanvasGroup LoseScreenCanvasGroup;
    public CanvasGroup HudCanvasGroup;
    public Game Game;


    public void OnStartButtonClick()
    {
        HideStartScreen();
        ShowHudScreen();
        Game.StartGame();
    }

    public void OnPlayAgainButtonClick()
    {
        HideWinScreen();
        HideLoseScreen();
        ShowHudScreen();
        Game.StartGame();
    }
    
    public void Start()
    {
        ShowStartScreen();
        HideWinScreen();
        HideLoseScreen();
        HideHudScreen();
    }
    
    public void ShowStartScreen()
    {
        CanvasGroupDisplayer.Show(StartScreenCanvasGroup);
    }

    public void HideStartScreen()
    {
        CanvasGroupDisplayer.Hide(StartScreenCanvasGroup);
    }

    public void ShowWinScreen()
    {
        CanvasGroupDisplayer.Show(WinScreenCanvasGroup);
    }

    public void HideWinScreen()
    {
        CanvasGroupDisplayer.Hide(WinScreenCanvasGroup);
    }
    
    public void ShowLoseScreen()
    {
        CanvasGroupDisplayer.Show(LoseScreenCanvasGroup);
    }

    public void HideLoseScreen()
    {
        CanvasGroupDisplayer.Hide(LoseScreenCanvasGroup);
    }

    public void HideHudScreen()
    {
        CanvasGroupDisplayer.Hide(HudCanvasGroup);
    }

    public void ShowHudScreen()
    {
        CanvasGroupDisplayer.Show(HudCanvasGroup);
    }
}
