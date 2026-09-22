using PaoPao;
using UnityEngine;
using UnityEngine.EventSystems;

public class Setting : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] GameObject on, off;

    bool isOn = false;

    private void Awake()
    {
        isOn = PaoPao.Game.GetInt(PaoPao.Game.GameSound, 1) == 1;
        AudioListener.pause = !isOn;
        on.SetActive(isOn);
        off.SetActive(!isOn);

    }



    public void OnPointerClick(PointerEventData eventData)
    {
        isOn = !isOn;

        on.SetActive(isOn);
        off.SetActive(!isOn);
        PaoPao.Game.SetInt(PaoPao.Game.GameSound, isOn ? 1 : 0);
        AudioListener.pause = !isOn;

        //GameObject[] musicObjects = GameObject.FindGameObjectsWithTag("Music");
        //foreach (GameObject obj in musicObjects)
        //{
        //    obj.GetComponent<AudioSource>().mute = !isOn;

        //}
    }

}