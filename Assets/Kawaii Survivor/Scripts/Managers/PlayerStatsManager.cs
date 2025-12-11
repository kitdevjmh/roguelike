using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class PlayerStatsManager : MonoBehaviour
{
    [Header(" Data ")]
    [SerializeField] private CharacterDataSO playerData;

    [Header(" Settings ")]
    //private List<StatData> statDatas = new List<StatData>();
    private Dictionary<Stat, float> playerStats = new Dictionary<Stat, float>();
    private Dictionary<Stat, float> addends = new Dictionary<Stat, float>();

    private void Awake()
    {
        playerStats = playerData.BaseStats;

        foreach (KeyValuePair<Stat, float> kvp in playerStats)
            addends.Add(kvp.Key, 0);
    }

    // Start is called before the first frame update
    void Start()
    {
        UpdatePlayerStats();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddPlayerStat(Stat stat, float value)
    {
        // Player -> Base Stats

        // Addends -> Upgrades in the Wave Transition
        // // Stat - value
        if (addends.ContainsKey(stat))
        {
            if (stat == Stat.MoveSpeed)
                Debug.Log(addends[stat] + " - Before");

            addends[stat] += value;

            if(stat == Stat.MoveSpeed)
                Debug.Log(addends[stat] + " - After");
        }
        else
            Debug.LogError($"The key {stat} has not been found, this is not normal !!! Review your code !!!!");

        UpdatePlayerStats();
        // Objects -> List Object stats
    }

    public float GetStatValue(Stat stat)
    {
        float value = playerStats[stat] + addends[stat];

        if(stat == Stat.MoveSpeed)
            Debug.Log(value + " - Getting Stat Value");

        return value;
    }

    private void UpdatePlayerStats()
    {
        IEnumerable<IPlayerStatsDependency> playerStatsDependencies = 
            FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
            .OfType<IPlayerStatsDependency>();

        foreach (IPlayerStatsDependency dependency in playerStatsDependencies)
            dependency.UpdateStats(this);
    }
}
