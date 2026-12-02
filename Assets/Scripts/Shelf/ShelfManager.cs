using System;
using System.Linq;
using Cargo;
using JetBrains.Annotations;
using Scriptables.CargoDefinition;
using UnityEngine;
using Upgrades;
using Object = UnityEngine.Object;

namespace Shelf
{
    public class ShelfManager : MonoBehaviour
    {
        public static event Action<Shelf> ShelfEmptied; 
        public static event Action<Shelf> ShelfUnlocked;
        public static event Action<Shelf> ShelfFull;
        
        public static Shelf[] shelves = {};

        public static ShelfManager Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
            shelves = GameObject.FindGameObjectsWithTag("Shelf").Select(shelf => shelf.GetComponent<Shelf>()).ToArray();
        }

        public static void UnlockShelf(Shelf shelf)
        {
            shelf.isLocked = false;
            ShelfUnlocked?.Invoke(shelf);
        }

        [CanBeNull]
        public static Shelf GetCargosShelf(CargoDefinition cargo, GameObject caller = null)
        {
            Shelf trt = null;
            float distance = float.MaxValue;
            
            foreach (var shelf in shelves)
            {
                if (shelf.shelfDefinition.acceptedCargoDefinitions.Contains(cargo) && shelf.IsAvailable())
                {
                    if (!caller)
                    {
                        trt = shelf;
                        break;
                    }

                    float curDist = Vector3.Distance(shelf.transform.position, caller.transform.position);
                    
                    if (curDist < distance)
                    {
                        distance = curDist;
                        trt = shelf;
                    }
                }
            }

            return trt;
        }
        
        
        public static bool AttachCargo(Shelf shelf, GameObject cargo)
        {
            for (int i = 0; i < shelf.slots.Length; i++)
            {
                Transform slot = shelf.slots[i];

                if (slot.gameObject.activeSelf) continue;
                
                slot.gameObject.SetActive(true);
                cargo.transform.SetParent(slot.transform);
                cargo.transform.localPosition = Vector3.zero;
                cargo.transform.rotation = Quaternion.identity;
                CargoManager.Instance.UnregisterGroundCargo();
                
                if (shelf.IsFull())
                {
                    ShelfFull?.Invoke(shelf);
                }
                
                return true;
            }
            
            return false;
        }

        public static void EmptyShelf(Shelf shelf)
        {
            foreach (Transform slot in shelf.slots)
            {
                slot.gameObject.SetActive(false);

                foreach (Transform child in slot)
                {
                    Object.Destroy(child.gameObject);
                }
            }

            shelf.isUnloading = false;
            ShelfEmptied?.Invoke(shelf);
        }
    }
}
