using System;
using AI.Composites;
using AI.Core;
using AI.Decorators;
using UnityEngine;

namespace AI
{
    public class PrinterTree: MonoBehaviour
    {
        ActionTree actionTree = new(
            new LoopNode(new PrintNode()));

        private void Start()
        {
            actionTree.Start();
        }

        private void Update()
        {
            actionTree.Update();
        }
    }
}