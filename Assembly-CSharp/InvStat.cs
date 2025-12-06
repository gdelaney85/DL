using System;

// Token: 0x0200028E RID: 654
[Serializable]
public class InvStat
{
	// Token: 0x06001521 RID: 5409 RVA: 0x0004D474 File Offset: 0x0004B674
	public static string GetName(InvStat.Identifier i)
	{
		return i.ToString();
	}

	// Token: 0x06001522 RID: 5410 RVA: 0x0004D484 File Offset: 0x0004B684
	public static string GetDescription(InvStat.Identifier i)
	{
		switch (i)
		{
		case InvStat.Identifier.Strength:
			return "Strength increases melee damage";
		case InvStat.Identifier.Constitution:
			return "Constitution increases health";
		case InvStat.Identifier.Agility:
			return "Agility increases armor";
		case InvStat.Identifier.Intelligence:
			return "Intelligence increases mana";
		case InvStat.Identifier.Damage:
			return "Damage adds to the amount of damage done in combat";
		case InvStat.Identifier.Crit:
			return "Crit increases the chance of landing a critical strike";
		case InvStat.Identifier.Armor:
			return "Armor protects from damage";
		case InvStat.Identifier.Health:
			return "Health prolongs life";
		case InvStat.Identifier.Mana:
			return "Mana increases the number of spells that can be cast";
		default:
			return null;
		}
	}

	// Token: 0x06001523 RID: 5411 RVA: 0x0004D4FC File Offset: 0x0004B6FC
	public static int CompareArmor(InvStat a, InvStat b)
	{
		int num = (int)a.id;
		int num2 = (int)b.id;
		if (a.id == InvStat.Identifier.Armor)
		{
			num -= 10000;
		}
		else if (a.id == InvStat.Identifier.Damage)
		{
			num -= 5000;
		}
		if (b.id == InvStat.Identifier.Armor)
		{
			num2 -= 10000;
		}
		else if (b.id == InvStat.Identifier.Damage)
		{
			num2 -= 5000;
		}
		if (a.amount < 0)
		{
			num += 1000;
		}
		if (b.amount < 0)
		{
			num2 += 1000;
		}
		if (a.modifier == InvStat.Modifier.Percent)
		{
			num += 100;
		}
		if (b.modifier == InvStat.Modifier.Percent)
		{
			num2 += 100;
		}
		if (num < num2)
		{
			return -1;
		}
		if (num > num2)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x06001524 RID: 5412 RVA: 0x0004D5D0 File Offset: 0x0004B7D0
	public static int CompareWeapon(InvStat a, InvStat b)
	{
		int num = (int)a.id;
		int num2 = (int)b.id;
		if (a.id == InvStat.Identifier.Damage)
		{
			num -= 10000;
		}
		else if (a.id == InvStat.Identifier.Armor)
		{
			num -= 5000;
		}
		if (b.id == InvStat.Identifier.Damage)
		{
			num2 -= 10000;
		}
		else if (b.id == InvStat.Identifier.Armor)
		{
			num2 -= 5000;
		}
		if (a.amount < 0)
		{
			num += 1000;
		}
		if (b.amount < 0)
		{
			num2 += 1000;
		}
		if (a.modifier == InvStat.Modifier.Percent)
		{
			num += 100;
		}
		if (b.modifier == InvStat.Modifier.Percent)
		{
			num2 += 100;
		}
		if (num < num2)
		{
			return -1;
		}
		if (num > num2)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x04000EDF RID: 3807
	public InvStat.Identifier id;

	// Token: 0x04000EE0 RID: 3808
	public InvStat.Modifier modifier;

	// Token: 0x04000EE1 RID: 3809
	public int amount;

	// Token: 0x0200028F RID: 655
	public enum Identifier
	{
		// Token: 0x04000EE3 RID: 3811
		Strength,
		// Token: 0x04000EE4 RID: 3812
		Constitution,
		// Token: 0x04000EE5 RID: 3813
		Agility,
		// Token: 0x04000EE6 RID: 3814
		Intelligence,
		// Token: 0x04000EE7 RID: 3815
		Damage,
		// Token: 0x04000EE8 RID: 3816
		Crit,
		// Token: 0x04000EE9 RID: 3817
		Armor,
		// Token: 0x04000EEA RID: 3818
		Health,
		// Token: 0x04000EEB RID: 3819
		Mana,
		// Token: 0x04000EEC RID: 3820
		Other
	}

	// Token: 0x02000290 RID: 656
	public enum Modifier
	{
		// Token: 0x04000EEE RID: 3822
		Added,
		// Token: 0x04000EEF RID: 3823
		Percent
	}
}
