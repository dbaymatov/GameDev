using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarManager : MonoBehaviour
{
    public  Image healthBar;
    public float maxHealth;
    public float currentHealth;

    public void TakeDamage(float damage){
        currentHealth -=damage;
        healthBar.fillAmount = currentHealth/maxHealth;

    }

}
