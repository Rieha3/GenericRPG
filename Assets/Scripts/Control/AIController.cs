using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RPG.Combat;
using RPG.Core;
using RPG.Movement;
using UnityEngine.UIElements;
using Unity.PlasticSCM.Editor.WebApi;
using System;
using Unity.VisualScripting;
using RPG.Attributes;
using GameDevTV.Utils;

namespace RPG.Control
{
    public class AIController : MonoBehaviour
    {
        [SerializeField] PatrolPath patrolPath;
        [SerializeField] float chaseDistance = 5f;
        [SerializeField] float suspicionTime = 5f;
        [SerializeField] float calmDownTime = 5f;
        [SerializeField] float waypointTolerance = 1f;
        [SerializeField] float waitAtWaypoint = 1.5f;
        [Range(0,1)]
        [SerializeField] float patrolSpeedFraction = 0.2f;



        Mover mover;
        Fighter fighter;
        Health health;
        GameObject player;

        LazyValue<Vector3> guardPosition;
        float timeSinceWasAttacked = Mathf.Infinity;
        float timeSinceLastSawPlayer = Mathf.Infinity;
        float timeAtWaypoint = Mathf.Infinity;
        int currentWayPointIndex = 0;

        private void Awake() 
        {
            fighter = GetComponent<Fighter>();
            health = GetComponent<Health>();
            mover = GetComponent<Mover>();
            player = GameObject.FindWithTag("Player");   

            guardPosition = new LazyValue<Vector3>(GetGuardPosition);       
        }
        private Vector3 GetGuardPosition()
        {
            return transform.position;
        }

        private void Start()
        {
            guardPosition.ForceInit();
        }


        private void Update()
        {
            UpdateTimer();

            if (health.IsDead())
                return;

            if(IsBeingAttacked())
            {
                timeSinceWasAttacked = 0;
                GetComponent<Animator>().ResetTrigger("isHit");    
            }
            if (InAttackRange() || timeSinceWasAttacked < calmDownTime && fighter.CanAttack(player))
            {
                timeSinceLastSawPlayer = 0;
                fighter.Attack(player);         
            }
            else if (timeSinceLastSawPlayer < suspicionTime)
            {                           
                SuspicionBehavior();
            }
            else
            {
                PatrolBehavior();
            }
        }

        private bool IsBeingAttacked()
        {
            if(GetComponent<Animator>().GetBool("isHit") == true)
            {
                return true;
            }        
            else
                return false;

        }

        private void UpdateTimer()
        {
            timeSinceWasAttacked += Time.deltaTime;
            timeSinceLastSawPlayer += Time.deltaTime;
            timeAtWaypoint += Time.deltaTime;
        }

        private void SuspicionBehavior()
        {
            GetComponent<Animator>().ResetTrigger("isHit");              
            GetComponent<ActionScheduler>().CancelCurrentAction();
        }

        private void PatrolBehavior()
        {
            Vector3 nextPosition = guardPosition.value;

            if(patrolPath != null)
            {
                if(AtWaypoint())
                {
                    timeAtWaypoint = 0;
                    CycleWaypoint();
                }
                nextPosition = GetCurrentWayPoint();
            }
            if(waitAtWaypoint < timeAtWaypoint)
            {
                mover.StartMoveAction(nextPosition, patrolSpeedFraction);
            }
        }
        private bool AtWaypoint()
        {
            float distanceToWaypoint = Vector3.Distance(transform.position, GetCurrentWayPoint());
            return distanceToWaypoint < waypointTolerance;
        }
        private void CycleWaypoint()
        {
            currentWayPointIndex = patrolPath.GetNextIndex(currentWayPointIndex);
        }
        private Vector3 GetCurrentWayPoint()
        {
           return patrolPath.GetWaypoint(currentWayPointIndex);
        }

        private bool InAttackRange()
        {
            float distanceToPlayer = Vector3.Distance(player.transform.position, transform.position);
            return distanceToPlayer < chaseDistance;
        }



        private void OnDrawGizmos() 
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, chaseDistance);
        }
    }
}
