using System;

using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class touchHandler : MonoBehaviour
{
    [SerializeField] private Camera ARCamera;

    //various UI 
    public GameObject portal_UI_Panel;
    public GameObject controller_UI_Panel;
    public GameObject castle_UI_Panel;
    public GameObject building_UI_Panel;
    public GameObject python_UI_Panel;
    public GameObject pythonQuizPanel;
    public GameObject controllerQuizPanel;
    public Ray ray;

    public bool testingInXR;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        portal_UI_Panel.SetActive(false);
        controller_UI_Panel.SetActive(false);
        castle_UI_Panel.SetActive(false);
        building_UI_Panel.SetActive(false);
        python_UI_Panel.SetActive(false);
        pythonQuizPanel.SetActive(false);
        controllerQuizPanel.SetActive(false);
    }

    void Update()
    {

        //THIS SECTION IS AI GENERATED---------------------------------------------------------------
        var pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame) return;
        ray = ARCamera.ScreenPointToRay(pointer.position.ReadValue());
        //END OF AI SECTION--------------------------------------------------------------------------


        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            switch (hit.collider)
            { 
                case var t when t.CompareTag("portal"):
                    portal_UI_Panel.SetActive(true);
                    break;
                case var t when t.CompareTag("controller"):
                    controller_UI_Panel.SetActive(true);
                    break;
                case var t when t.CompareTag("castle"):
                    castle_UI_Panel.SetActive(true);
                    break;
                case var t when t.CompareTag("building"):
                    building_UI_Panel.SetActive(true);
                    break;  
                case var t when t.CompareTag("python"):
                    python_UI_Panel.SetActive(true);
                    break;                                      
            }

        }
    }



}
