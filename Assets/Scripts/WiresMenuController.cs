using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Eduzo.Games.Wires.Data;
using UnityEngine.SceneManagement;

namespace Eduzo.Games.Wires.UI
{
    public class WiresMenuController : MonoBehaviour
    {
        [Header("Panels")]
        public GameObject HomePanel;
        public GameObject CustomizePanel;
        public GameObject bubbleFlow;

        [Header("Buttons")]
        public Button PracticeButton;
        public Button TestButton;
        public Button SaveButton;

        [Header("Form")]
        public TMP_InputField QuestionInput;
        public TMP_Dropdown PairCountDropdown;
        public TMP_InputField[] LeftInputs;
        public TMP_InputField[] RightInputs;
        public bool isItaTest = false;

        [Header("Question Navigation")]
        public Button PlusButton;
        public Button MinusButton;
        public Button[] QuestionNumberButtons; // size 10

        private int currentEditingIndex = -1; // -1 = new question
        private const int MaxQuestions = 10;

        private void Start()
        {
            WiresDatabaseManager.Load();
            CustomizePanel.SetActive(false);
            PairCountDropdown.onValueChanged.AddListener(OnPairCountChanged);
            for (int i = 0; i < QuestionNumberButtons.Length; i++)
            {
                int index = i;
                QuestionNumberButtons[i].onClick.AddListener(() => LoadQuestionIntoForm(index));
                QuestionNumberButtons[i].interactable = false;
                QuestionNumberButtons[i].gameObject.SetActive(false);
            }
            RefreshQuestionButtons();
            OnPairCountChanged(PairCountDropdown.value);
            UpdateButtons();
            ValidateForm();
        }

        public void ShowHomeFromGame()
        {
            HomePanel.SetActive(true);
            CustomizePanel.SetActive(false);
        }

        public void OpenCustomize()
        {
            CustomizePanel.SetActive(true);
            HomePanel.SetActive(false);

            RefreshQuestionButtons();

            if (WiresDatabaseManager.Database.Questions.Count > 0)
                LoadQuestionIntoForm(0);
            else
                ClearForm();
        }

        private void LoadQuestionIntoForm(int index)
        {
            var db = WiresDatabaseManager.Database;

            if (index < 0 || index >= db.Questions.Count)
                return;

            currentEditingIndex = index;

            var question = db.Questions[index];

            QuestionInput.text = question.QuestionText;
            PairCountDropdown.value = question.PairCount == 2 ? 0 : 1;

            for (int i = 0; i < 4; i++)
            {
                if (i < question.PairCount)
                {
                    LeftInputs[i].text = question.LeftOptions[i];
                    RightInputs[i].text = question.RightOptions[i];
                }
                else
                {
                    LeftInputs[i].text = "";
                    RightInputs[i].text = "";
                }
            }

            OnPairCountChanged(PairCountDropdown.value);
            ValidateForm();
        }

        private void ClearForm()
        {
            currentEditingIndex = -1;

            QuestionInput.text = "";
            PairCountDropdown.value = 0;

            for (int i = 0; i < LeftInputs.Length; i++)
            {
                LeftInputs[i].text = "";
                RightInputs[i].text = "";
            }

            OnPairCountChanged(PairCountDropdown.value);
            ValidateForm();
        }

        private void RefreshQuestionButtons()
        {
            int count = WiresDatabaseManager.Database.Questions.Count;

            for (int i = 0; i < QuestionNumberButtons.Length; i++)
            {
                if (i < count)
                {
                    QuestionNumberButtons[i].gameObject.SetActive(true);
                    QuestionNumberButtons[i].interactable = true;
                }
                else
                {
                    QuestionNumberButtons[i].gameObject.SetActive(false);
                }
            }

            PlusButton.interactable = count < MaxQuestions;
            MinusButton.interactable = count > 0;
        }

        private void OnPairCountChanged(int index)
        {
            bool isFour = index == 1;

            if (!isFour)
            {
                LeftInputs[2].gameObject.SetActive(false);
                LeftInputs[3].gameObject.SetActive(false);
                RightInputs[2].gameObject.SetActive(false);
                RightInputs[3].gameObject.SetActive(false);
            }

            // Last 2 toggle
            if (isFour)
            {
                LeftInputs[2].gameObject.SetActive(true);
                LeftInputs[3].gameObject.SetActive(true);
                RightInputs[2].gameObject.SetActive(true);
                RightInputs[3].gameObject.SetActive(true);
            }

            ValidateForm();
        }

        public void OnInputChanged()
        {
            ValidateForm();
        }

        private void ValidateForm()
        {
            int requiredPairs = PairCountDropdown.value == 0 ? 2 : 4;

            if (string.IsNullOrWhiteSpace(QuestionInput.text))
            {
                SaveButton.interactable = false;
                return;
            }

            for (int i = 0; i < requiredPairs; i++)
            {
                if (string.IsNullOrWhiteSpace(LeftInputs[i].text) ||
                    string.IsNullOrWhiteSpace(RightInputs[i].text))
                {
                    SaveButton.interactable = false;
                    return;
                }
            }

            SaveButton.interactable = true;
        }

        public void SaveQuestion()
        {
            if (!SaveButton.interactable)
                return;
            
            int pairCount = PairCountDropdown.value == 0 ? 2 : 4;

            WiresQuestion question;

            if (currentEditingIndex >= 0 &&
                currentEditingIndex < WiresDatabaseManager.Database.Questions.Count)
            {
                question = WiresDatabaseManager.Database.Questions[currentEditingIndex];
                question.LeftOptions.Clear();
                question.RightOptions.Clear();
            }
            else
            {
                question = new WiresQuestion();
                WiresDatabaseManager.Database.Questions.Add(question);
                currentEditingIndex = WiresDatabaseManager.Database.Questions.Count - 1;
            }

            question.QuestionText = QuestionInput.text;
            question.PairCount = pairCount;

            for (int i = 0; i < question.PairCount; i++)
            {
                question.LeftOptions.Add(LeftInputs[i].text);
                question.RightOptions.Add(RightInputs[i].text);
            }
            WiresDatabaseManager.Save();
            RefreshQuestionButtons();
            UpdateButtons();
            ClearForm(); 
        }

        public void OnPlusClicked()
        {
            if (WiresDatabaseManager.Database.Questions.Count >= MaxQuestions)
                return;

            ClearForm();
        }

        public void OnMinusClicked()
        {
            if (currentEditingIndex < 0)
                return;

            WiresDatabaseManager.Database.Questions.RemoveAt(currentEditingIndex);

            WiresDatabaseManager.Save();

            currentEditingIndex = -1;

            RefreshQuestionButtons();

            if (WiresDatabaseManager.Database.Questions.Count > 0)
                LoadQuestionIntoForm(0);
            else
                ClearForm();

            UpdateButtons();
        }

        public void ClearAll()
        {
            WiresDatabaseManager.Clear();
            currentEditingIndex = -1;
            ClearForm();
            RefreshQuestionButtons();
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool hasQuestions = WiresDatabaseManager.Database.Questions.Count > 0;
            PracticeButton.interactable = hasQuestions;
            TestButton.interactable = hasQuestions;
        }

        public void StartPractice()
        {
            WiresDatabaseManager.Load();
            StartCoroutine(LoadGameScene(false));
        }

        public void StartTest()
        {
            WiresDatabaseManager.Load();
            StartCoroutine(LoadGameScene(true));
        }

        private IEnumerator LoadGameScene(bool isTestMode)
        {
            HomePanel.SetActive(false);
            bubbleFlow.SetActive(false);
            AsyncOperation load = SceneManager.LoadSceneAsync("Wires_Game", LoadSceneMode.Additive);

            while (!load.isDone)
                yield return null;

            var gameManager = FindObjectOfType<WiresGameManager>();
            gameManager.StartGame(isTestMode);
        }
    }
}