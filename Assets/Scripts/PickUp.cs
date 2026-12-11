using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    public enum PickUpType{
        Heal,Coin
    }
    public PickUpType type;
    public int Value = 25;
    public ParticleSystem collectedVFX;

    private bool collected;
    private void OnTriggerEnter(Collider other) {
        if(!collected && other.CompareTag("Player")){
            Character character = other.GetComponent<Character>();
            if (character == null || character.CurrentState == Character.CharacterState.Dead) return;
            collected = true;
            character.PickUpItem(this);

            if(collectedVFX!=null){
                Instantiate(collectedVFX, transform.position,Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}
