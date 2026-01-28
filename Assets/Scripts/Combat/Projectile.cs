using System;
using System.Collections;
using System.Collections.Generic;
using RPG.Core;
using Unity.VisualScripting;
using UnityEngine;
using RPG.Attributes;

namespace RPG.Combat
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] bool isHoming = false;
        [SerializeField] GameObject hitEffect;
        [SerializeField] float speed = 1f;
        [SerializeField] float damage = 0;
        [SerializeField] float timeToDestroyProjectile = 7f;
        Health target = null;
        GameObject instigator = null;
        private float flightTime;

        private void Start()
        {
            if(!isHoming)
            {
                transform.LookAt(GetAimLocation());
            }    
        }

        void Update()
        {
            FlightTimer();

            if(target == null || target.IsDead())
            {
                Destroy(gameObject);
                return;
            }

            if(isHoming && !target.IsDead())
            {
                transform.LookAt(GetAimLocation());
            }

            transform.Translate(Vector3.forward * speed * Time.deltaTime);

            if (flightTime > timeToDestroyProjectile)
            {
                Destroy(gameObject);
                flightTime = 0;
            }
        }

        public void SetTarget(Health target,GameObject instigator, float damage)
        {
            this.target = target;
            this.damage = damage;
            this.instigator = instigator;
        }

        private Vector3 GetAimLocation()
        {
            CapsuleCollider targetCapsule = target.GetComponent<CapsuleCollider>();
            if(targetCapsule == null)
            {
                return target.transform.position;
            }
            return target.transform.position + Vector3.up * targetCapsule.height / 2;
        }


        private void OnTriggerEnter(Collider other) 
        {
            if(other.GetComponent<Health>() != target) return;
            if(target.IsDead()) return;
            target.TakeDamage(instigator, damage);

            if (hitEffect != null)
            {
                GameObject hitEffectToDestroy = Instantiate(hitEffect, GetAimLocation(),transform.rotation);
                Destroy(hitEffectToDestroy, 2f);
            }
            Destroy(gameObject);
            
        }
        private void FlightTimer()
        {
            flightTime += Time.deltaTime;
        }

    }
}
