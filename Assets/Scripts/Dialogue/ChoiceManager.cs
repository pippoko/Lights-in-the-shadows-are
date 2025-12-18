using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChoiceManager : MonoBehaviour
{
    public GameObject choiceButtonPrefab;
    public Transform choiceButtonContainer;

    private List<GameObject> activeButtons = new List<GameObject>();

    public static ChoiceManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ShowChoices(List<DialogueLine> choices)
    {
        ClearChoices();

        foreach (DialogueLine choice in choices)
        {
            GameObject buttonObj = Instantiate(choiceButtonPrefab, choiceButtonContainer);
            TMP_Text buttonText = buttonObj.GetComponentInChildren<TMP_Text>();
            buttonText.text = choice.Text;

            Button button = buttonObj.GetComponent<Button>();
            string jumpLabel = choice.JumpTo;

            button.onClick.AddListener(() =>
            {
                DialogueManager.Instance.OnChoiceSelected(jumpLabel);
                ClearChoices();
            });

            activeButtons.Add(buttonObj);
        }
    }
    
    public void ClearChoices()
    {
        foreach (var button in activeButtons)
        {
            Destroy(button);
        }
        activeButtons.Clear();
    }
}