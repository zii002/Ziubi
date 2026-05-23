using System;

[Serializable]
public class OwnedMonster
{
    public MonsterData data;
    public int currentHP;
    public int maxHP;
    public int level;
    public int currentXP;

    public OwnedMonster(MonsterData monsterData)
    {
        data = monsterData;
        level = 1;
        currentXP = 0;
        maxHP = monsterData.baseHP + (level * 5);
        currentHP = maxHP;
    }

    public void AddXP(int amount)
    {
        currentXP += amount;
        while (currentXP >= level * 100)
        {
            currentXP -= level * 100;
            LevelUp();
        }
    }

    private void LevelUp()
    {
        level++;
        maxHP = data.baseHP + (level * 5);
        currentHP = maxHP;
    }
}
