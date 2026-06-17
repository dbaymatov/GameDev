using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; 

public class DialogueBoxController : MonoBehaviour
{
    public static DialogueBoxController Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI myText;
    [SerializeField] GameObject txtBox;

    public bool cureCollected = false;
    public bool reurnedToVillage =false;

    private void Awake()
    {
        // Enforce the single-instance rule
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void Start()
    {
        UpdateText("I must save my son, no matter what it takes even if I have to find a cure in this plague ridden world");
    }
    // Start is called before the first frame update
    public void UpdateText(string msg)
    {
        txtBox.SetActive(true);
        myText.text = msg;
        Time.timeScale = 0f;
    }
    public void DisableText()
    {
        if(reurnedToVillage)
            SceneManager.LoadScene(0);
        txtBox.SetActive(false);
        Time.timeScale = 1f;
        

    }
}
