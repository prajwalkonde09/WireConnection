using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Eduzo.Games.Wires.UI;
using Eduzo.Games.Wires.Data;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using Microsoft.VisualBasic;

namespace Eduzo.Games.Wires
{
    public class WiresGameManager : MonoBehaviour
    {
        public static WiresGameManager Instance;

        [Header("References")]
        public Transform LeftParent;
        public Transform RightParent;
        public WiresNode NodePrefab;
        public WiresLineController LinePrefab;
        public TMP_Text QuestionText;
        public GameObject LiveParent;
        public GameObject WinPanel;
        public WiresWinPanelController WinPanelController;
        public GameObject timerGameObject;


        [Header("Sprites")]
        public Sprite[] NodeColorSprites;   // 4
        public Sprite[] LineColorSprites;   // 4
        public Image[] LifeSprites;
        public Image[] LightIndicators;

        [Header("Test Mode")]
        public TMP_Text TimerText;
        public TMP_Text LivesText;
        public RectTransform LineParent;

        [Header("FX")]
        public ParticleSystem ConfettiFX;

        private int currentQuestionIndex;
        private List<WiresNode> spawnedNodes = new List<WiresNode>();

        private int correctMatches;
        private int wrongMatches;
        private int lives = 3;
        private float timer = 60f;

        public bool testMode;
        private bool isDragging;
        private Vector2 startPointLocal;
        private WiresLineController currentLine;
        private WiresNode startNode;
        private HashSet<int> matchedPairs = new HashSet<int>();
        private List<WiresLineController> spawnedLines = new List<WiresLineController>();
        private WiresMenuController menu;
        public bool CurrentModeIsTest { get; private set; }
        public bool isRestarting = false;
        public bool currentMode;
        
        

        private void Awake()
        {
            Instance = this;
            
            menu = FindObjectOfType<Eduzo.Games.Wires.UI.WiresMenuController>();
        }

        public void StartGame(bool isTestMode)
        {
            isRestarting = false;
            WiresDatabaseManager.Load();
            testMode = isTestMode;
            currentMode = isTestMode;
            timerGameObject.SetActive(testMode);
            WinPanel.SetActive(false);
            currentQuestionIndex = 0;
            correctMatches = 0;
            wrongMatches = 0;

            if (testMode)
            {
                lives = 3;
                timer = 60f;
                UpdateLifeSprites();
                TimerText.gameObject.SetActive(true);
                foreach (var lifeSprite in LifeSprites)
                {
                    if (lifeSprite != null)
                        lifeSprite.gameObject.SetActive(true);
                }
            }
            else
            {
                TimerText.gameObject.SetActive(false);
                LiveParent.SetActive(false);
            }

            LoadQuestion();
        }

        private void Update()
        {
            if (!testMode)
                return;

            timer -= Time.deltaTime;
            TimerText.text = Mathf.Ceil(timer).ToString();

            if (timer <= 0)
            {
                EndGame();
            }
        }

        public void openHomePanelReturning()
        {
            if (menu != null)
            {
                menu.ShowHomeFromGame();
            }
        }

        private void LoadQuestion()
        {
            ClearBoard();
            ClearLines();
            ResetLightIndicators();

            matchedPairs.Clear();

            var db = WiresDatabaseManager.Database;

            if (currentQuestionIndex >= db.Questions.Count)
            {
                EndGame();
                return;
            }

            var question = db.Questions[currentQuestionIndex];
            QuestionText.text = question.QuestionText;

            correctMatches = 0;

            for (int i = 0; i < question.PairCount; i++)
            {
                SpawnPair(i + 1, question.LeftOptions[i], question.RightOptions[i]);
            }

            ShufflePositions();
        }

        private void ResetLightIndicators()
        {
            foreach (var light in LightIndicators)
            {
                if (light != null)
                    light.gameObject.SetActive(false);
            }
        }

        private void ClearLines()
        {
            foreach (var line in spawnedLines)
            {
                if (line != null)
                    Destroy(line.gameObject);
            }

            spawnedLines.Clear();
        }

        private void SpawnPair(int pairId, string leftText, string rightText)
        {
            var left = Instantiate(NodePrefab, LeftParent);
            var right = Instantiate(NodePrefab, RightParent);

            left.Initialize(pairId, leftText, NodeColorSprites[pairId - 1], true, this);
            right.Initialize(pairId, rightText, NodeColorSprites[pairId - 1], false, this);
            
            // Ensure left node is normal
            Vector3 leftScale = left.transform.localScale;
            leftScale.x = Mathf.Abs(leftScale.x);
            left.transform.localScale = leftScale;

            // Flip entire right node horizontally
            Vector3 rightScale = right.transform.localScale;
            rightScale.x = -Mathf.Abs(rightScale.x);
            right.transform.localScale = rightScale;

            right.NodeText.transform.localScale = new Vector3(
                -right.NodeText.transform.localScale.x,
                right.NodeText.transform.localScale.y,
                right.NodeText.transform.localScale.z
            );

            spawnedNodes.Add(left);
            spawnedNodes.Add(right);
        }

        private void ShufflePositions()
        {
            foreach (Transform parent in new[] { LeftParent, RightParent })
            {
                for (int i = 0; i < parent.childCount; i++)
                {
                    int randomIndex = Random.Range(0, parent.childCount);
                    parent.GetChild(i).SetSiblingIndex(randomIndex);
                }
            }
        }

        public void StartConnection(WiresNode node, Vector2 screenPosition)
        {
            if (matchedPairs.Contains(node.PairId))
                return;

            startNode = node;
            isDragging = true;

            currentLine = Instantiate(LinePrefab, LineParent);
            spawnedLines.Add(currentLine);

            currentLine.LineImage.sprite = LineColorSprites[node.PairId - 1];

            Vector2 startScreen = RectTransformUtility.WorldToScreenPoint(null, node.StartPoint.position);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                LineParent,
                startScreen,
                null,
                out startPointLocal
            );

            currentLine.UpdateLine(startPointLocal, startPointLocal);
        }

        public void UpdateConnection(Vector2 screenPosition)
        {
            if (!isDragging || currentLine == null)
                return;

            Vector2 currentLocal;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                LineParent,
                screenPosition,
                null,
                out currentLocal
            );

            currentLine.UpdateLine(startPointLocal, currentLocal);
        }

        public void EndConnection(PointerEventData eventData)
        {
            if (!isDragging || currentLine == null)
                return;

            isDragging = false;

            GameObject targetObj = eventData.pointerEnter;
            WiresNode endNode = null;

            if (targetObj != null)
                endNode = targetObj.GetComponentInParent<WiresNode>();

            if (endNode != null &&
                startNode.PairId == endNode.PairId &&
                startNode.IsLeft != endNode.IsLeft)
            {
                Vector2 endScreen = RectTransformUtility.WorldToScreenPoint(null, endNode.StartPoint.position);

                Vector2 endLocal;

                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    LineParent,
                    endScreen,
                    null,
                    out endLocal
                );

                currentLine.UpdateLine(startPointLocal, endLocal);

                matchedPairs.Add(startNode.PairId);
                GameAudioManager.Instance.PlayCorrect();
                startNode.GetComponent<Button>().interactable = false;
                endNode.GetComponent<Button>().interactable = false;

                startNode.PlayMatchEffect();
                endNode.PlayMatchEffect();

                if (LightIndicators != null && startNode.PairId - 1 < LightIndicators.Length)
                {
                    LightIndicators[startNode.PairId - 1].gameObject.SetActive(true);
                }

                correctMatches++;

                currentLine = null;

                if (correctMatches == WiresDatabaseManager.Database.Questions[currentQuestionIndex].PairCount)
                {
                    bool isLastQuestion = currentQuestionIndex >= WiresDatabaseManager.Database.Questions.Count - 1;

                    if (isLastQuestion && ConfettiFX != null)
                    {
                        ConfettiFX.Play();
                    }

                    StartCoroutine(NextQuestionDelay());
                }
            }
            else
            {
                GameAudioManager.Instance.PlayWrong();
                Destroy(currentLine.gameObject);
                currentLine = null;

                wrongMatches++;
                
                if (testMode)
                {
                    lives--;
                    UpdateLifeSprites();

                    if (lives <= 0)
                        EndGame();
                }
            }

            startNode = null;
        }

        private void UpdateLifeSprites()
        {
            for (int i = 0; i < LifeSprites.Length; i++)
            {
                if (LifeSprites[i] != null)
                {
                    LifeSprites[i].gameObject.SetActive(i < lives);
                }
            }
        }

        private IEnumerator NextQuestionDelay()
        {
            yield return new WaitForSeconds(2f);
            currentQuestionIndex++;
            LoadQuestion();
        }

        private void ClearBoard()
        {
            foreach (var node in spawnedNodes)
                Destroy(node.gameObject);

            spawnedNodes.Clear();
        }

        public void EndGame()
        {
            GameAudioManager.Instance.PlayWin();
            ClearLines();
            ClearBoard();
            WinPanel.SetActive(true);
            int totalAnswers = correctMatches + wrongMatches;
            float scorePercentage = totalAnswers == 0 ? 0 : ((float)correctMatches / totalAnswers) * 100f;
            bool isWin = false;
            if (testMode)
            {
                isWin = timer > 0 && lives > 0;
            }
            else
            {
                isWin = currentQuestionIndex >= WiresDatabaseManager.Database.Questions.Count;
            }
            
            if (WinPanel != null)
            {
                WinPanel.gameObject.SetActive(true);
                int starsEarned = 0;
                if (scorePercentage > 66)
                    starsEarned = 3;
                else if (scorePercentage > 33)
                    starsEarned = 2;
                else if (scorePercentage > 0)
                    starsEarned = 1;
                
                WinPanelController.ShowResults(scorePercentage, isWin, starsEarned);
            }
        }

        public void RestartGame()
        {
            StopAllCoroutines();

            WinPanel.SetActive(false);

            currentQuestionIndex = 0;
            correctMatches = 0;
            wrongMatches = 0;

            if (testMode)
            {
                lives = 3;
                timer = 60f;
                UpdateLifeSprites();
                TimerText.gameObject.SetActive(true);

                foreach (var lifeSprite in LifeSprites)
                {
                    if (lifeSprite != null)
                        lifeSprite.gameObject.SetActive(true);
                }
            }

            ClearLines();
            ClearBoard();
            matchedPairs.Clear();
            ResetLightIndicators();

            LoadQuestion();
        }
    }
}