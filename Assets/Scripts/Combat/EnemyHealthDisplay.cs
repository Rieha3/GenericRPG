using UnityEngine;
using TMPro;
using System;
using RPG.Attributes;

namespace RPG.Combat
{
    public class EnemyHealthDisplay : MonoBehaviour 
    {
        [SerializeField] TMP_Text enemyhealthText;
        Fighter fighter;

        private void Awake() 
        {
            fighter = GameObject.FindWithTag("Player").GetComponent<Fighter>();
        }

        private void Update() 
        {
            if(fighter.GetTarget() == null)
            {
                enemyhealthText.text = "Enemy : N/A";
            }
            else
            {
                Health health = fighter.GetTarget();
                enemyhealthText.text = String.Format("Health : {0:0} / {1:0}", health.GetHealth(), health.GetMaxHealth());
            }
        }
    }

}