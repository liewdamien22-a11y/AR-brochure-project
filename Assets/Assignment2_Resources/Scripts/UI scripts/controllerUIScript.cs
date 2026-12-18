using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Android;

public class controllerUIScript : MonoBehaviour
{
    [SerializeField] private GameObject controllerQuizUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controllerQuizUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void closeController()
    {
        gameObject.SetActive(false);
    }
    public void enterControllerQuiz()
    {
        controllerQuizUI.SetActive(true);
        closeController();
    }
}
