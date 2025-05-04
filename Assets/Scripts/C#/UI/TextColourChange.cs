using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class TextColourChange : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private TextMeshProUGUI buttonText;
    [SerializeField] private string normalHex = "#FDB5FD";
    [SerializeField] private string highlightedHex = "#0C8A72";

    private Color normalColour;
    private Color highlightedColour;
    private bool isHighlighted = false;

    private void Awake()
    {
        if (!ColorUtility.TryParseHtmlString(normalHex, out normalColour))
            normalColour = Color.red;

        if (!ColorUtility.TryParseHtmlString(highlightedHex, out highlightedColour))
            highlightedColour = Color.green;

        buttonText.color = normalColour;
    }

    private void ResetTextColor()
    {
        buttonText.color = isHighlighted ? highlightedColour : normalColour;
    }

    private void OnDisable()
    {
        isHighlighted = false;
        buttonText.color = normalColour;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHighlighted = true;
        buttonText.color = highlightedColour;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHighlighted = false;
        buttonText.color = normalColour;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        buttonText.color = highlightedColour;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetTextColor();
    }
}
