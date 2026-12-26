using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


[RequireComponent(typeof(ScrollRect))]
public class ScrollViewAutoScroll : MonoBehaviour
{
    [Header("Auto Scrolling Settings")]
    [SerializeField] private float _lerpTime;
    [Tooltip("How much extra space in pixels to scroll when autoscrolling, regardless of direction."), SerializeField]
    private int _extraPadding;
    
    private ScrollRect _scrollRect;
    private RectTransform _content;
    private KeybindButton[] _buttons;

    void Start()
    {
        _scrollRect = GetComponent<ScrollRect>();
        _content = _scrollRect.content;

        _buttons = GetComponentsInChildren<KeybindButton>();
        _scrollRect.verticalNormalizedPosition = 1.0f;
    }

    public void OnButtonSelected(BaseEventData eventData)
    {
        // Layout group
        RectTransform selectedGroupRectTransform = eventData.selectedObject.GetComponent<RectTransform>().parent.GetComponent<RectTransform>();
        KeybindButton buttonComp = eventData.selectedObject.GetComponent<KeybindButton>();

        float height = _scrollRect.GetComponent<RectTransform>().rect.height;
        float contentHeight = _content.rect.height;
        float overflow = (contentHeight - height) / 2f; 
        
        float upperBorder = overflow - selectedGroupRectTransform.offsetMin.y;
        float lowerBorder = -(overflow + (selectedGroupRectTransform.offsetMax.y - contentHeight));

        if (_buttons[0] == buttonComp || _buttons[1] == buttonComp)
        {
            _scrollRect.verticalNormalizedPosition = 1.0f;
        }
        else if (_buttons[_buttons.Length-1] == buttonComp)
        {
            _scrollRect.verticalNormalizedPosition = 0.0f;
        }
        else
        {
            if (upperBorder > _content.anchoredPosition.y)
            {
                _content.anchoredPosition = new Vector2(_content.anchoredPosition.x, upperBorder + _extraPadding);
            }
            else if (lowerBorder < _content.anchoredPosition.y)
            {
                _content.anchoredPosition = new Vector2(_content.anchoredPosition.x, lowerBorder - _extraPadding);
            }   
        }
        // Don't worry about this debug log statement; I went a little crazy trying to figure out the autoscrolling
        // Debug.Log("Content height: " + contentHeight + " | ScrollRect height: " + height +
        //     " | Content anchored position: " + _content.anchoredPosition.y + " | Upper border: " + upperBorder + " | Lower border: " + lowerBorder +
        //     " | Layout group's name: " + selectedGroupRectTransform.name + " | Layout group's anchored position: " + selectedGroupRectTransform.anchoredPosition.y +
        //     "\nLayout group's Y offsets: (" + selectedGroupRectTransform.offsetMin.y + ", " + selectedGroupRectTransform.offsetMax.y + ")");
    }
}

