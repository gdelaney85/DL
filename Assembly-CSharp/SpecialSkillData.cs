using System;

// Token: 0x02000B67 RID: 2919
public class SpecialSkillData
{
	// Token: 0x06005840 RID: 22592 RVA: 0x001918E0 File Offset: 0x0018FAE0
	public SpecialSkillData(int id, string name, int maxEnergy, int refillRateSec, int energyCost, float damage, float stunTime, string iconName)
	{
		this.Id = id;
		this.Name = name;
		this.MaxEnergy = maxEnergy;
		this.RefillRateSec = refillRateSec;
		this.EnergyCost = energyCost;
		this.Damage = damage;
		this.StunTime = stunTime;
		this.IconName = iconName;
	}

	// Token: 0x17000AC5 RID: 2757
	// (get) Token: 0x06005841 RID: 22593 RVA: 0x00191930 File Offset: 0x0018FB30
	// (set) Token: 0x06005842 RID: 22594 RVA: 0x00191938 File Offset: 0x0018FB38
	public int Id { get; private set; }

	// Token: 0x17000AC6 RID: 2758
	// (get) Token: 0x06005843 RID: 22595 RVA: 0x00191944 File Offset: 0x0018FB44
	// (set) Token: 0x06005844 RID: 22596 RVA: 0x0019194C File Offset: 0x0018FB4C
	public string Name { get; private set; }

	// Token: 0x17000AC7 RID: 2759
	// (get) Token: 0x06005845 RID: 22597 RVA: 0x00191958 File Offset: 0x0018FB58
	// (set) Token: 0x06005846 RID: 22598 RVA: 0x00191960 File Offset: 0x0018FB60
	public int MaxEnergy { get; private set; }

	// Token: 0x17000AC8 RID: 2760
	// (get) Token: 0x06005847 RID: 22599 RVA: 0x0019196C File Offset: 0x0018FB6C
	// (set) Token: 0x06005848 RID: 22600 RVA: 0x00191974 File Offset: 0x0018FB74
	public int RefillRateSec { get; private set; }

	// Token: 0x17000AC9 RID: 2761
	// (get) Token: 0x06005849 RID: 22601 RVA: 0x00191980 File Offset: 0x0018FB80
	// (set) Token: 0x0600584A RID: 22602 RVA: 0x00191988 File Offset: 0x0018FB88
	public int EnergyCost { get; private set; }

	// Token: 0x17000ACA RID: 2762
	// (get) Token: 0x0600584B RID: 22603 RVA: 0x00191994 File Offset: 0x0018FB94
	// (set) Token: 0x0600584C RID: 22604 RVA: 0x0019199C File Offset: 0x0018FB9C
	public float Damage { get; private set; }

	// Token: 0x17000ACB RID: 2763
	// (get) Token: 0x0600584D RID: 22605 RVA: 0x001919A8 File Offset: 0x0018FBA8
	// (set) Token: 0x0600584E RID: 22606 RVA: 0x001919B0 File Offset: 0x0018FBB0
	public float StunTime { get; private set; }

	// Token: 0x17000ACC RID: 2764
	// (get) Token: 0x0600584F RID: 22607 RVA: 0x001919BC File Offset: 0x0018FBBC
	// (set) Token: 0x06005850 RID: 22608 RVA: 0x001919C4 File Offset: 0x0018FBC4
	public string IconName { get; private set; }
}
