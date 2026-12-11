using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int MaxHealth;
    public int CurrentHealth; 
    public float CurrentHealthPrecentage{
        get{
            return MaxHealth > 0 ? Mathf.Clamp01((float)CurrentHealth / MaxHealth) : 0f;
        }
    }
    private Character _cc;//script

    private void Awake() {
        CurrentHealth = MaxHealth;
        _cc = GetComponent<Character>();
    }

    public void ApplyDamage(int Damage){
        if (CurrentHealth <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - Mathf.Max(0, Damage));
        CheckHealth();
    }

    private void CheckHealth(){
        if(CurrentHealth<=0){
            _cc.SwitchStateTo(Character.CharacterState.Dead);
        }
    }
    public void AddHealth(int value){
        if (CurrentHealth <= 0) return;
        CurrentHealth += Mathf.Max(0, value);
        if(CurrentHealth>MaxHealth){
            CurrentHealth=MaxHealth;
        }
    }
}
