using System;
using TMPro;
using UnityEngine;

namespace UI
{
    public class ToastMessageContainer : MonoBehaviour
    {
        [SerializeField] private GameObject messagePrefab;
        public static ToastMessageContainer Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        public void AddMessage(string message)
        {
            GameObject newMessage = Instantiate(messagePrefab, transform);
            newMessage.GetComponentInChildren<TextMeshProUGUI>().text = message;
        }
    }
}