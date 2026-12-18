using System;
using System.Security;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ControllerQuizScript : MonoBehaviour
{
    [SerializeField] private GameObject controllerUI;//infographic
    
    [SerializeField] private Button[] wrongOptions;//only have 1 correct option so need to store multiple wrong options
    [SerializeField] private Button correctOption;//the correct option button
    [SerializeField] private TextMeshProUGUI questionText;//:3
    //---------------------------------------------------------------------------------------------------------
    [SerializeField] private TextMeshProUGUI tryAgainText;
    [SerializeField] private Button tryAgainButton;
    //---------------------------------------------------------------------------------------------------------
    [SerializeField] private TextMeshProUGUI correctText;
    [SerializeField] private Button backToMainButton;//button that closes everything


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tryAgainText.gameObject.SetActive(false);
        tryAgainButton.gameObject.SetActive(false);
        correctText.gameObject.SetActive(false);
        backToMainButton.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void back()//go back to infographic
    {
        controllerUI.SetActive(true);
        gameObject.SetActive(false);
    }
    public void wrongAnswer()//for the wrong answers
    {

        //toggle question and options
        foreach(Button btn in wrongOptions)
        {
            btn.gameObject.SetActive(false);
        }
        correctOption.gameObject.SetActive(false);
        questionText.gameObject.SetActive(false);


        //toggle try again stuff
        tryAgainText.gameObject.SetActive(true);
        tryAgainButton.gameObject.SetActive(true);


    }
    public void tryAgainButtonFunc()//for the "try again" button 
    {
        //toggle question and options
        foreach(Button btn in wrongOptions)
        {
            btn.gameObject.SetActive(true);
        }
        correctOption.gameObject.SetActive(true);
        questionText.gameObject.SetActive(true);


        //toggle try again stuff
        tryAgainText.gameObject.SetActive(false);
        tryAgainButton.gameObject.SetActive(false);
    }
    public void correctAnswer()//for the correct answer button
    {
        //toggle question and options
        foreach(Button btn in wrongOptions)
        {
            btn.gameObject.SetActive(false);
        }
        correctOption.gameObject.SetActive(false);
        questionText.gameObject.SetActive(false);


        //toggle the "correct answer" stuff
        correctText.gameObject.SetActive(true);
        backToMainButton.gameObject.SetActive(true);
    }
    public void backButton()//for the button that closes everythign
    {
        controllerUI.SetActive(false);
        gameObject.SetActive(false);

    }
}
