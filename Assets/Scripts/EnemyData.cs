using UnityEngine;

[CreateAssetMenu(menuName = "Enemies/Enemy")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public int maxHp = 24;
    public int damage = 4;
    public StatusType statusOnHit;
    public int statusAmount = 1;
    public bool hitsAll;
}
