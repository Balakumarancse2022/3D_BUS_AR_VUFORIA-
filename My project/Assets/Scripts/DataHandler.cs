using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class DataHandler : MonoBehaviour
{
    public GameObject _ARCamera;
    public GameObject _red,_green,_blue;
    public UnityEvent redEvent, greenEvent, yellowEvent;
    public Transform redZoomTransform, greenZoomTransform, yellowZoomTransform;
    public float zoomSpeed = 2f;   // Speed of zoom
    public Vector3 maxScale = new Vector3(2f, 2f, 2f); // Max zoomed-in scale
    public Vector3 minScale = new Vector3(0.5f, 0.5f, 0.5f); // Min zoomed-out scale
    public TextMeshProUGUI tmpText; // Assign in Inspector
    [SerializeField] private TextMeshProUGUI colorText;

    void Start()
    {
        _ARCamera = GameObject.Find("ARCamera");
        _red = GameObject.Find("red");
        GameObject textObj = GameObject.Find("RedText"); // Replace with your actual Text object's name
        if (textObj != null)
        {
            colorText = textObj.GetComponent<TextMeshProUGUI>();
        }
        else
        {
            Debug.LogWarning("TextMeshProUGUI GameObject named 'ColorText' not found!");
        }
    }

    public void RedHandler()
    {
        redEvent.Invoke();
        //_ARCamera.transform.position = redZoomTransform.position;
        //ARCamera.transform.rotation = redZoomTransform.rotation;
        _red.transform.localScale = Vector3.Lerp(_red.transform.localScale, maxScale, zoomSpeed * Time.deltaTime);
        if (colorText != null)
            colorText.text = "Color is Red - Stop";
    }

    public void YellowHandler()
    {
        yellowEvent.Invoke();
        _ARCamera.transform.position = yellowZoomTransform.position;
        _ARCamera.transform.rotation = yellowZoomTransform.rotation;
    }

    public void GreenHandler()
    {
        greenEvent.Invoke();
        _ARCamera.transform.position = greenZoomTransform.position;
        _ARCamera.transform.rotation = greenZoomTransform.rotation;
    }
}
