using TMPro;
using UnityEngine;

namespace UI
{
    public class ToastMessage : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;
        [SerializeField] private string message;
        [SerializeField] private float delay;
        private float timePassed;
        

        private void Update()
        {
            timePassed += Time.deltaTime;

            if (timePassed >= delay)
            {
                text.alpha = Mathf.Lerp(1, 0, (timePassed - delay) / 1);
            }

            if (timePassed >= delay + 1)
            {
                Destroy(gameObject);
            }
        }
    }
}