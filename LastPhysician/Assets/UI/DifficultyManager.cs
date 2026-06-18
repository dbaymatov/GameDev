using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance { get; private set; }

    public int difficulty;

    private void Awake()
    {

        // 2. Check if an instance already exists in the game
        if (Instance != null && Instance != this)
        {
            // If a duplicate exists, destroy this one immediately
            Destroy(gameObject);
            return;
        }

        // 3. Establish the true single instance
        Instance = this;

        // 4. Force Unity to keep this GameObject alive when loading new scenes
        DontDestroyOnLoad(gameObject);
    }

    public void SetDifficulty(int i)
    {
        difficulty = i;
        Debug.Log("difficulty is "+ difficulty);
    }
}
