using PaoPao;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameLeftButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    public void OnPointerDown(PointerEventData eventData)
    {
        PaoPaoInput.isLeftPressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        PaoPaoInput.isLeftPressed = false;
    }
}
