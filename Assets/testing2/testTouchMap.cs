using TMPro;
using UnityEngine;

public class testTouchMap : MonoBehaviour
{
    [SerializeField] Camera arCamera;


    //UI stuff
    [SerializeField] private TextMeshProUGUI uiText;



    void Update()
    {
        if (Input.touchCount == 0) return;

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began) return;

        Ray ray = arCamera.ScreenPointToRay(touch.position);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            if (hit.collider.CompareTag("map"))
            {
                uiText.text = hit.collider.name;
            }

        }
    }
}