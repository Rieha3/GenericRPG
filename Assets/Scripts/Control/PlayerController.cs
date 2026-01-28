using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RPG.Movement;
using RPG.Combat;
using RPG.Core;
using System;
using RPG.Attributes;

namespace RPG.Control
{
    public class PlayerController : MonoBehaviour
    {
        Health health;
        [SerializeField] Transform cameraTransform;
        public float cameraSpeed = 71;
        public bool invertCameraX = false;
        public bool invertCameraY = false;

        private void Awake() 
    {
        health = GetComponent<Health>();
    }

        private void Update()
        {
            if(Input.GetMouseButton(1))
            {
                CameraJuttu();
            }
            if(health.IsDead())
                return;
            if(InteractWithCombat())
                return;
            if(InteractWithMovement())
                return;
        }
        private void CameraJuttu()
        {
            if(Input.GetAxis("Mouse Y") != 0 || Input.GetAxis("Mouse X") != 0)
            {
                float verticalInput = Input.GetAxis("Mouse Y") * cameraSpeed * Time.deltaTime;
                float horizontalInput = Input.GetAxis("Mouse X") * cameraSpeed * Time.deltaTime;

                if(invertCameraX)
                    cameraTransform.Rotate(Vector3.right, verticalInput);
                else
                    cameraTransform.Rotate(Vector3.right, verticalInput);
                if(invertCameraY)
                    cameraTransform.Rotate(Vector3.up, horizontalInput, Space.World);
                else
                    cameraTransform.Rotate(Vector3.up, horizontalInput, Space.World);
            }
        }

        private bool InteractWithCombat()
        {
            RaycastHit[] hits = Physics.RaycastAll(GetMouseRay());
            foreach(RaycastHit hit in hits) 
            {
                CombatTarget target = hit.transform.GetComponent<CombatTarget>();
                if(target == null)
                    continue;

                if(!GetComponent<Fighter>().CanAttack(target.gameObject))
                {
                    continue;
                }

                if(Input.GetMouseButton(0))
                {
                    GetComponent<Fighter>().Attack(target.gameObject);
                }
                return true;
            }
            return false;
        }

        private bool InteractWithMovement()
        {
            RaycastHit hit;
            bool hasHit = Physics.Raycast(GetMouseRay(), out hit);
            if (hasHit)
            {
                if(Input.GetMouseButton(0))
                {
                    GetComponent<Mover>().StartMoveAction(hit.point, 1f);
                }
                return true;
            }
            return false;
        }

        private Ray GetMouseRay()
        {
            return Camera.main.ScreenPointToRay(Input.mousePosition);
        }
    }

}