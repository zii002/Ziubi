using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    public MonsterData starterMonster;

    private void Start()
    {
        OwnedMonster starter = new OwnedMonster(starterMonster);
        PartyManager.Instance.AddToParty(starter);
        Debug.Log($"Starter added: {starter.data.monsterName}, HP: {starter.currentHP}");
    }
}
