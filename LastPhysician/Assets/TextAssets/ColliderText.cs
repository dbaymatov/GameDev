using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderText : MonoBehaviour
{
    [SerializeField]string msg;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            DialogueBoxController.Instance.UpdateText(msg);
            DialogueBoxController.Instance.cureCollected = true;
            gameObject.SetActive(false);
        }
    }
}
