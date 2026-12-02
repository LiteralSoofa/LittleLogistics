using System;
using System.Linq;
using Interfaces;
using Scriptables.ShelfDefinition;
using UnityEngine;
using Upgrades;

namespace Shelf
{
    public class Shelf : MonoBehaviour, IInteractable
    {
        public ShelfDefinition shelfDefinition;
        public Transform[] slots;
        public bool isLocked = true;
        public MeshRenderer meshRenderer;
        public bool isUnloading;
        public bool isTargeted;
        
        private void Awake()
        {
            meshRenderer = GetComponentInChildren<MeshRenderer>();
            
            foreach (var slot in slots)
            {
                slot.gameObject.SetActive(false);
            }

            if (!isLocked) return;
            
            Color color = meshRenderer.material.color;
            color.a = .2f;
            meshRenderer.material.color = color;
        }


        public bool IsFull()
        {
            if (isLocked) return true;

            return slots.All(slot => slot.gameObject.activeSelf);
        }

        public bool IsAvailable()
        {
            if (isLocked || isUnloading || isTargeted) return false;
            
            return slots.Any(slot => !slot.gameObject.activeSelf);
        }

        public void Interact()
        {
            if (UpgradeManager.Bucks >= shelfDefinition.cost)
            {
                ShelfManager.UnlockShelf(this);
            }
        }
    }
}