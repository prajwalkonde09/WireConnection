using UnityEngine;
using UnityEngine.UI;
using Coffee.UIExtensions;

namespace Eduzo.Games.Wires
{
    public class WiresLineController : MonoBehaviour
    {
        public Image LineImage;
        private RectTransform rectTransform;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        public void UpdateLine(Vector2 startLocal, Vector2 endLocal)
        {
            Vector2 direction = endLocal - startLocal;
            float distance = direction.magnitude;

            // Mid point because pivot is center
            Vector2 midPoint = (startLocal + endLocal) * 0.5f;

            rectTransform.anchoredPosition = midPoint;
            rectTransform.sizeDelta = new Vector2(distance, rectTransform.sizeDelta.y);

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            rectTransform.localRotation = Quaternion.Euler(0, 0, angle);
        }
    }
}