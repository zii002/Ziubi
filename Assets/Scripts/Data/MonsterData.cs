using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewMonsterData", menuName = "MonsterTamer/MonsterData")]
public class MonsterData : ScriptableObject
{
    public string monsterName;
    public int baseHP;
    public int baseAttack;
    public int baseDefense;
    public int baseSpeed;
    public Sprite sprite;
    [SerializeField] private List<string> _moveNames = new List<string>();

    public List<string> moveNames
    {
        get => _moveNames;
        set
        {
            if (value != null && value.Count > 4)
                _moveNames = value.GetRange(0, 4);
            else
                _moveNames = value ?? new List<string>();
        }
    }
}
