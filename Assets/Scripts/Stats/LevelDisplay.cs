using UnityEngine;
using TMPro;
using System;
using RPG.Attributes;
using RPG.Stats;

namespace RPG.Combat
{
    public class LevelDisplay : MonoBehaviour 
    {
        [SerializeField] TMP_Text levelText;
        BaseStats baseStats;

        private void Awake() 
        {
            baseStats = GameObject.FindWithTag("Player").GetComponent<BaseStats>();
        }

        private void Update() 
        {
            levelText.text = "Level : " + baseStats.GetLevel().ToString();
        }
    }

}