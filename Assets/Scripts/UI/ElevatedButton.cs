using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    public class ElevatedButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform content;
        [SerializeField] private Image background;
        [SerializeField] private Image pressedBackground;
        

        public void OnPointerDown(PointerEventData eventData)
        {
            background.gameObject.SetActive(false);
            content.anchorMax -= new Vector2(0, .1f);
            content.anchorMin -= new Vector2(0, .1f);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            background.gameObject.SetActive(true);
            content.anchorMax += new Vector2(0, .1f);
            content.anchorMin += new Vector2(0, .1f);
        }
    }
}