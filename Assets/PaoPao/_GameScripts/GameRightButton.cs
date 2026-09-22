using PaoPao;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameRightButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        PaoPaoInput.isRightPressed = true;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        PaoPaoInput.isRightPressed = false;
    }
}
