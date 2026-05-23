using System.Collections.Generic;
using UnityEngine;

public class PartyManager : MonoBehaviour
{
    public static PartyManager Instance { get; private set; }

    public List<OwnedMonster> party = new List<OwnedMonster>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddToParty(OwnedMonster monster)
    {
        if (party.Count < 3)
            party.Add(monster);
    }

    public OwnedMonster GetActiveMonster()
    {
        return party.Count > 0 ? party[0] : null;
    }

    public void SwapToFront(int index)
    {
        if (index <= 0 || index >= party.Count)
            return;

        OwnedMonster temp = party[0];
        party[0] = party[index];
        party[index] = temp;
    }
}
