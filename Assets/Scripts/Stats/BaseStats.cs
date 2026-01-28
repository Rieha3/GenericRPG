using System;
using System.Collections;
using System.Collections.Generic;
using GameDevTV.Utils;
using RPG.Attributes;
using UnityEngine;

namespace RPG.Stats
{

    public class BaseStats : MonoBehaviour 
    {
        [Range(1, 99)]
        [SerializeField] int startingLevel = 1;
        [SerializeField] CharacterClass characterClass;
        [SerializeField] Progression progression = null;
        [SerializeField] GameObject levelUpParticleEffect = null;
        [SerializeField] bool shouldUseModifier = false;

        LazyValue<int> currentLevel;

        public event Action onLevelGained;
        Experience experience;

        private void Awake() 
        {
            experience = GetComponent<Experience>();
            currentLevel = new LazyValue<int>(CalculateLevel);
        }

        private void Start()
        {
            currentLevel.ForceInit();
        }

        private void OnEnable() 
        {
            if(experience != null)
            {
                experience.onExperienceGained += UpdateLevel;
            }            
        }

        private void OnDisable() 
        {
            if(experience != null)
            {
                experience.onExperienceGained -= UpdateLevel;
            }               
        }

        private void UpdateLevel()
        {
            Health health = GetComponent<Health>();

            int newLevel = CalculateLevel();
            if(newLevel > currentLevel.value && health.IsDead() == false)
            {
                currentLevel.value = newLevel;
                onLevelGained();
                LevelUpEffect();
            }
        }

        private void LevelUpEffect()
        {
            Instantiate(levelUpParticleEffect, transform);
        }

        public float GetStat(Stat stat)
        {
            return (GetBaseStat(stat) + GetAdditiveModifiers(stat)) * (1 + GetPercentageModifiers(stat) / 100);
        }

        private float GetBaseStat(Stat stat)
        {
            return progression.GetStat(stat, characterClass, GetLevel());
        }

        public int GetLevel()
        {
            return currentLevel.value;
        }

        private float GetAdditiveModifiers(Stat stat)
        {
            if(!shouldUseModifier) return 0;
            float total = 0;
            foreach(IModifierProvider provider in GetComponents<IModifierProvider>()) 
            {
                foreach(float modifier in provider.GetAdditiveModifiers(stat)) 
                {
                    total += modifier;
                }
            }
            return total;
        }

        private float GetPercentageModifiers(Stat stat)
        {
            if(!shouldUseModifier) return 0;
            float totalPercent = 0;
            foreach(IModifierProvider provider in GetComponents<IModifierProvider>()) 
            {
                foreach(float modifier in provider.GetPercentageModifiers(stat)) 
                {
                    totalPercent += modifier;
                }
            }
            return totalPercent;            
        }

        private int CalculateLevel()
        {
            Experience experience = GetComponent<Experience>();

            if(experience == null) return startingLevel;

            float currentXP = experience.GetPoints();
            int penultimateLevel = progression.GetLevels(Stat.ExperienceToLevelUp, characterClass);

            for(int level = 1; level < penultimateLevel; level++) 
            {
                float XPToLevelUp = progression.GetStat(Stat.ExperienceToLevelUp, characterClass, level);
                if(XPToLevelUp > currentXP)
                {
                    return level;
                }
            }

            return penultimateLevel + 1;
        }
    }
}

