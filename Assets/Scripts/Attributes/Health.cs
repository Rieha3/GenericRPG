using UnityEngine;
using RPG.Saving;
using RPG.Stats;
using RPG.Core;
using System;
using GameDevTV.Utils;

namespace RPG.Attributes
{
    public class Health : MonoBehaviour, ISaveable
    {
        [SerializeField] float regenerationPercentage = 80f;
        LazyValue<float> health;
        bool isDead = false;

        private void Awake() 
        {
            health = new LazyValue<float>(GetInitialHealth);
        }

        private float GetInitialHealth()
        {
            return GetComponent<BaseStats>().GetStat(Stat.Health);
        }

        private void Start() 
        {
            health.ForceInit();
        }

        private void OnEnable() 
        {
            GetComponent<BaseStats>().onLevelGained += UpdateHealthOnLevelUp;
        }

        private void OnDisable() 
        {
            GetComponent<BaseStats>().onLevelGained -= UpdateHealthOnLevelUp;            
        }

        private void UpdateHealthOnLevelUp()
        {
            if(!isDead)
            {
                float regenHealthPoints = GetComponent<BaseStats>().GetStat(Stat.Health) * regenerationPercentage / 100;
                health.value = MathF.Max(health.value, regenHealthPoints);
            }
        }

        public bool IsDead()
        {
            return isDead;
        }


        public void TakeDamage(GameObject instigator, float damage)
        {
            print(gameObject.name + " took " + damage + " damage!");

            GetComponent<Animator>().SetTrigger("isHit");       
            health.value = Mathf.Max(health.value - damage, 0);
            if(health.value == 0)
            {
                Die();
                AwardExperience(instigator);
            }
        }

        public float GetHealth()
        {
            return health.value;
        }

        public float GetMaxHealth()
        {
            return GetComponent<BaseStats>().GetStat(Stat.Health);
        }

        public float GetPercentage()
        {
            return 100 * (health.value / GetComponent<BaseStats>().GetStat(Stat.Health));
        }

        private void AwardExperience(GameObject instigator)
        {
            Experience experience = instigator.GetComponent<Experience>();
            if(experience == null) return;

            experience.GainExperience(GetComponent<BaseStats>().GetStat(Stat.ExperienceReward));
        }

        private void Die()
        {
            if(isDead)
                return;

            isDead = true;
            GetComponent<Animator>().SetTrigger("hasDied");
            GetComponent<Animator>().ResetTrigger("isHit");               
            GetComponent<ActionScheduler>().CancelCurrentAction();
        }
        public object CaptureState()
        {
            return health.value;
        }
        public void RestoreState(object state)
        {
            health.value = (float)state;

            if(health.value <= 0)
            {
                Die();
            }
        }
    }
}