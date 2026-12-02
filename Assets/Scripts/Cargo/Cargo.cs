using System;
using JetBrains.Annotations;
using Scriptables.CargoDefinition;
using Structs;
using UnityEngine;

namespace Cargo
{
    public class Cargo : MonoBehaviour
    {
        public string senderName;
        public string receiverName;
        public string cargoName;
        public CargoDefinition definition;
        public int  value;
        public float weight;
        public bool isTargeted;
        public static event Action<Cargo> OnPickedUp;
        public static event Action<Cargo> OnPutDown;
        
        private Rigidbody rb;
        
        
        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void Start()
        {
            senderName = "Steve";
            receiverName = "Adam";
            cargoName = "Mystery Box";
            value = definition.value.GetRandomValue();
            weight = definition.weight.GetRandomValue();
        }

        public bool PickUp(Transform carryPoint)
        {
            if (transform.parent)
            {
                return false;
            }

            rb.isKinematic = true;
            
            transform.SetParent(carryPoint);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;

            gameObject.layer = LayerMask.NameToLayer("Agent");
            
            OnPickedUp?.Invoke(this);
            return true;
        }

        public bool PutDown([CanBeNull] Transform putDownPoint = null)
        {
            if (putDownPoint)
            {
                transform.SetParent(putDownPoint, false);
                transform.localPosition = Vector3.zero;
                transform.rotation = Quaternion.identity;
                gameObject.layer = LayerMask.NameToLayer("Environment");
            }
            else
            {
                transform.SetParent(putDownPoint, true);
                gameObject.layer = LayerMask.NameToLayer("Cargo");
                rb.isKinematic = false;
            }
            
            OnPutDown?.Invoke(this);
            return true;
        }
    }
}