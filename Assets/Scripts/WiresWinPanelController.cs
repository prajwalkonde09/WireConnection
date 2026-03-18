using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Eduzo.Games.Wires.Data;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace Eduzo.Games.Wires
{
    public class WiresWinPanelController : MonoBehaviour
    {
        [Header("Panels")]
        public GameObject WinBoard;
        public GameObject LostBoard;
        
        [Header("Text")]
        public TMP_Text ScoreText;
        public GameObject[] Stars;
        
        [Header("Buttons")]
        public Button HomeButton;
        public Button ReplayButton;
        public WiresGameManager gameManager;
        
        private void Start()
        {
            // Setup button listeners
            if (HomeButton != null)
                HomeButton.onClick.AddListener(OnHomeClicked);
                
            if (ReplayButton != null)
                ReplayButton.onClick.AddListener(OnReplayClicked);
        }
        
        public void ShowResults(float scorePercentage, bool isWin, int starsEarned)
        {
            // Update score text
            if (ScoreText != null)
                ScoreText.text = $"{Mathf.RoundToInt(scorePercentage)}";
            
            // Activate appropriate board
            if (WinBoard != null)
                WinBoard.SetActive(isWin);
                
            if (LostBoard != null)
                LostBoard.SetActive(!isWin);

            UpdateStars(starsEarned);
        }
        
        private void OnHomeClicked()
        {
            StartCoroutine(ReturnHomeRoutine());
        }

        private IEnumerator ReturnHomeRoutine()
        {
            if (gameManager != null)
            {
                gameManager.StopAllCoroutines();
                gameManager.WinPanel.SetActive(false);
            }

            var menu = FindObjectOfType<Eduzo.Games.Wires.UI.WiresMenuController>();
            if (menu != null)
                menu.ShowHomeFromGame();

            yield return null;
            menu.bubbleFlow.SetActive(true);
            AsyncOperation unload = SceneManager.UnloadSceneAsync("Wires_Game");

            while (unload != null && !unload.isDone)
                yield return null;

            
        }
        
        private void OnReplayClicked()
        {
            if (gameManager != null)
                gameManager.RestartGame();
        }

        private IEnumerator ReloadGameRoutine()
        {
            gameManager.isRestarting = true;
            gameManager.EndGame();
                yield return new WaitForSeconds(0.5f); // small delay to ensure cleanup
            if (gameManager != null)
                gameManager.StartGame(gameManager.currentMode); // reuse mode
        }

        private void UpdateStars(int starsEarned)
        {
                
            if(starsEarned == 3)
            {
                Stars[0].SetActive(true);
                Stars[1].SetActive(true);
                Stars[2].SetActive(true);
            }
            else if(starsEarned == 2)
            {
                Stars[0].SetActive(true);
                Stars[1].SetActive(true);
                Stars[2].SetActive(false);
            }
            else if(starsEarned == 1)
            {
                Stars[0].SetActive(true);
                Stars[1].SetActive(false);
                Stars[2].SetActive(false);
            }
            else
            {
                Stars[0].SetActive(false);
                Stars[1].SetActive(false);
                Stars[2].SetActive(false);
            }
        }
    }
}