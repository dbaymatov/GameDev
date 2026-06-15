using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConditionalMsg : MonoBehaviour
{
    [SerializeField] string msg;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (DialogueBoxController.Instance.cureCollected)
            {
                DialogueBoxController.Instance.reurnedToVillage = true;
                DialogueBoxController.Instance.UpdateText(msg);
            }

        }
    }
}
