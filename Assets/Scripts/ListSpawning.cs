using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ListSpawning : MonoBehaviour
{
    [Header("Manager")]
    public Sprite[] ListBarrel;
    public Sprite[] ListMeele;
    public Sprite[] ListRange;

    [Header("Manager Controller")]
    private UIManager ManagerUI;

    private void Awake()
    {
        ManagerUI = GetComponent<UIManager>();

        int stageIndex = LevelProgression.GetChallengeLevelIndex();
        int barrelIndex = Mathf.Clamp(stageIndex, 0, Mathf.Max(0, ListBarrel.Length - 1));
        int meleeIndex = Mathf.Clamp(stageIndex, 0, Mathf.Max(0, ListMeele.Length - 1));
        int rangeIndex = Mathf.Clamp(stageIndex, 0, Mathf.Max(0, ListRange.Length - 1));

        ManagerUI.IconLeft.sprite = ListBarrel[barrelIndex];
        ManagerUI.IconCenter.sprite = ListMeele[meleeIndex];
        ManagerUI.IconRight.sprite = ListRange[rangeIndex];
    }
}
