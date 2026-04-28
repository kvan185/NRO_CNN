using UnityEngine;
using UnityEngine.InputSystem;
using NRO_CNN.Core;
using NRO_CNN.GuSystem;
using System.Collections.Generic;

namespace NRO_CNN.Player
{
    [RequireComponent(typeof(CharacterStats), typeof(CharacterMovement))]
    public class PlayerController2D : MonoBehaviour
    {
        [Header("Gu System")]
        public List<GuBase> equippedGu = new List<GuBase>();
        
        private CharacterStats stats;
        private CharacterMovement movement;
        private float[] lastUsedTimes;

        private void Awake()
        {
            stats = GetComponent<CharacterStats>();
            movement = GetComponent<CharacterMovement>();
            lastUsedTimes = new float[10];
        }

        private void Update()
        {
            HandleInput();
        }

        void HandleInput()
        {
            float moveX = 0;
            if (Keyboard.current != null)
            {
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX -= 1;
                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX += 1;
                
                if (Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    movement.Jump();
                }

                // Skills
                for (int i = 0; i < equippedGu.Count; i++)
                {
                    Key k = (Key)((int)Key.Digit1 + i);
                    if (Keyboard.current[k].wasPressedThisFrame) UseGu(i);
                }
                
                if (Keyboard.current.jKey.wasPressedThisFrame) UseGu(0);
            }

            movement.Move(moveX);
        }

        public void UseGu(int index)
        {
            if (index >= equippedGu.Count) return;

            GuBase gu = equippedGu[index];

            if (Time.time >= lastUsedTimes[index] + gu.cooldown)
            {
                if (stats.ConsumeEssence(gu.essenceCost))
                {
                    gu.Activate(this.gameObject);
                    lastUsedTimes[index] = Time.time;
                }
            }
        }
    }
}

