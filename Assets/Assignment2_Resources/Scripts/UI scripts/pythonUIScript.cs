using UnityEngine;

public class pythonUIScript : MonoBehaviour
{
    [SerializeField] private GameObject quizUI;//a simple quiz
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        quizUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void closePython()//close the python ui
    {
        gameObject.SetActive(false);
    }
    public void enterQuiz()//activate the quiz panel
    {
        quizUI.SetActive(true);
        closePython();//just in case
    }

}
