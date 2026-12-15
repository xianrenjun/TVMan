using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace PaoPao
{
    [RequireComponent(typeof(Text))]
    public class VersionText : MonoBehaviour, IPointerClickHandler
    {
        private const int RequiredClicks = 10;
        private const float ClickWindowSeconds = 5f;

        private int clickCount;
        private float firstClickTime;

        [FormerlySerializedAs("secretButton")]
        public GameObject adTestPanel;

        private void Awake()
        {
            GetComponent<Text>().text = "版本号：v1.0.0";
            //if (adTestPanel != null)
            //    adTestPanel.SetActive(Game.Scene.IsSvip());
        }

        private void OnEnable()
        {
            if (adTestPanel != null)
                adTestPanel.SetActive(Game.Scene.IsSvip());
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (adTestPanel == null || adTestPanel.activeInHierarchy) return;

            float now = Time.unscaledTime;
            if (clickCount == 0 || now - firstClickTime > ClickWindowSeconds)
            {
                clickCount = 0;
                firstClickTime = now;
            }

            if (++clickCount < RequiredClicks) return;

            clickCount = 0;
            var game = Game.Scene;
            if (!game.IsSvip())
            {
                game.CreateSVip();
                Game.Save();
            }

            adTestPanel.SetActive(true);
        }
    }
}
