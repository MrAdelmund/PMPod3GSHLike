using System;
using System.Runtime.CompilerServices;
using UnityEditor.Build.Content;
using UnityEngine;

public class ScoreManager1 : MonoBehaviour
{
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
            Destroy(gameObject);
    }
    public static ScoreManager1 Instance;
    public event Action OnKillCountChanged;
    public int killCount = 0;
    public void RegisterKill()
    {
        killCount++;
        OnKillCountChanged?.Invoke();
    }
    void Update()
    {
        
    }
}
