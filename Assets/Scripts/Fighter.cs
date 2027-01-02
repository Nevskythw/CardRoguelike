using System;
using UnityEngine;

// Anything with HP: players and enemies
public class Fighter
{
    public static readonly int StatusCount = Enum.GetValues(typeof(StatusType)).Length;

    public int Hp, MaxHp, Block;
    public int[] Status = new int[StatusCount];

    public bool Has(StatusType type) => Status[(int)type] > 0;

    public void AddStatus(StatusType type, int amount)
    {
        if (type == StatusType.Burn && Has(StatusType.Wet))
        {
            Status[(int)StatusType.Wet] = 0;
            amount++;
        }
        else if (type == StatusType.Wet && Has(StatusType.Burn))
        {
            Status[(int)StatusType.Burn]++;
            return;
        }
        Status[(int)type] += amount;
    }

    // Returns the HP actually lost
    public int Hit(int damage, Element element, Fighter attacker)
    {
        if (attacker.Has(StatusType.Weak))
            damage = damage * 3 / 4;
        if (Has(StatusType.Vulnerable))
            damage = damage * 3 / 2;

        if (Has(StatusType.Shocked))
        {
            damage += Has(StatusType.Wet) ? 6 : 3;
            Status[(int)StatusType.Shocked] = 0;
        }
        if (element == Element.Thunder && Has(StatusType.Wet))
        {
            damage += 4;
            Status[(int)StatusType.Wet] = 0;
        }

        int blocked = Mathf.Min(Block, damage);
        Block -= blocked;
        return LoseHp(damage - blocked);
    }

    public int LoseHp(int amount)
    {
        int lost = Mathf.Min(amount, Hp);
        Hp -= lost;
        return lost;
    }

    // Start of this fighter's turn
    public int TickDamage()
    {
        int damage = Status[(int)StatusType.Burn] * 2 + Status[(int)StatusType.Poison];
        Reduce(StatusType.Burn);
        return LoseHp(damage);
    }

    public int Bleed()
    {
        int damage = Status[(int)StatusType.Bleeding];
        if (Has(StatusType.Vulnerable))
            damage *= 2;
        Reduce(StatusType.Bleeding);
        return LoseHp(damage);
    }

    // End of this fighter's turn
    public void Fade()
    {
        Reduce(StatusType.Weak);
        Reduce(StatusType.Vulnerable);
        Reduce(StatusType.Rooted);
    }

    private void Reduce(StatusType type)
    {
        if (Has(type))
            Status[(int)type]--;
    }
}
