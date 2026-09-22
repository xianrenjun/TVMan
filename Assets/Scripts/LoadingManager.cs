using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine;

public class LoadingManager : MonoBehaviour
{
    [Header("UI Controller")]
    public Image FillingBar;
    public Slider SliderBar;

    [Header("Animator Controller")]
    public Animator ControllerAnimation;

    [Header("Floating Manager")]
    public float TimeToNextLoad = 0f;

    [Header("Scripts Controller")]
    public ScriptableObject[] ListObjects;

    [Header("Boolean Manager")]
    internal bool CheckLoaded = true;

    private void Start()
    {
        ManagerAds();
        SliderBar.gameObject.SetActive(true);
        /////
        FillingBar.fillAmount = 0f;
        SliderBar.value = 0f;
    }
    private void Update()
    {
        if(FillingBar.fillAmount != 1)
        {
            FillingBar.fillAmount += Time.deltaTime / TimeToNextLoad;
            SliderBar.value = FillingBar.fillAmount;
        }else if (CheckLoaded)
        {
            ControllerAnimation.Play("CloudAnimation");
            StartCoroutine(LoadingNextScene());
            CheckLoaded = false;
        }
    }
    void ManagerAds()
    {
        if(ListObjects.Length == 0) { Debug.Log("Null"); }
    }
    IEnumerator LoadingNextScene()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
