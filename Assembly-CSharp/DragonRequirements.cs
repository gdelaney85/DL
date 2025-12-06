using System;

// Token: 0x02000B39 RID: 2873
public class DragonRequirements
{
	// Token: 0x06005626 RID: 22054 RVA: 0x00187380 File Offset: 0x00185580
	public DragonRequirements(DragonRequirements.Requirement req, float value, bool mand, int idDragon, string skill)
	{
		this.StatRequirement = req;
		this.Value = value;
		this.Mandatory = mand;
		this.IdDragon = idDragon;
		this.SkillBasedLevel = (LevelData.PlayableSkill)((!Enum.IsDefined(typeof(LevelData.PlayableSkill), skill)) ? -1 : ((int)Enum.Parse(typeof(LevelData.PlayableSkill), skill)));
	}

	// Token: 0x17000A21 RID: 2593
	// (get) Token: 0x06005627 RID: 22055 RVA: 0x001873E8 File Offset: 0x001855E8
	// (set) Token: 0x06005628 RID: 22056 RVA: 0x001873F0 File Offset: 0x001855F0
	public DragonRequirements.Requirement StatRequirement { get; private set; }

	// Token: 0x17000A22 RID: 2594
	// (get) Token: 0x06005629 RID: 22057 RVA: 0x001873FC File Offset: 0x001855FC
	// (set) Token: 0x0600562A RID: 22058 RVA: 0x00187404 File Offset: 0x00185604
	public float Value { get; private set; }

	// Token: 0x17000A23 RID: 2595
	// (get) Token: 0x0600562B RID: 22059 RVA: 0x00187410 File Offset: 0x00185610
	// (set) Token: 0x0600562C RID: 22060 RVA: 0x00187418 File Offset: 0x00185618
	public int IdDragon { get; private set; }

	// Token: 0x17000A24 RID: 2596
	// (get) Token: 0x0600562D RID: 22061 RVA: 0x00187424 File Offset: 0x00185624
	// (set) Token: 0x0600562E RID: 22062 RVA: 0x0018742C File Offset: 0x0018562C
	public bool Mandatory { get; private set; }

	// Token: 0x17000A25 RID: 2597
	// (get) Token: 0x0600562F RID: 22063 RVA: 0x00187438 File Offset: 0x00185638
	// (set) Token: 0x06005630 RID: 22064 RVA: 0x00187440 File Offset: 0x00185640
	public LevelData.PlayableSkill SkillBasedLevel { get; private set; }

	// Token: 0x06005631 RID: 22065 RVA: 0x0018744C File Offset: 0x0018564C
	public void SetRequirement(DragonRequirements.Requirement req, float value)
	{
		this.StatRequirement = req;
		this.Value = value;
	}

	// Token: 0x06005632 RID: 22066 RVA: 0x0018745C File Offset: 0x0018565C
	public bool IsStatRequirement()
	{
		return this.StatRequirement != DragonRequirements.Requirement.NONE;
	}

	// Token: 0x06005633 RID: 22067 RVA: 0x0018746C File Offset: 0x0018566C
	public bool IsSkillRequirement()
	{
		return this.SkillBasedLevel != LevelData.PlayableSkill.NONE;
	}

	// Token: 0x06005634 RID: 22068 RVA: 0x0018747C File Offset: 0x0018567C
	public bool IsStatRequirementMandatory()
	{
		return this.IsStatRequirement() && this.Mandatory;
	}

	// Token: 0x06005635 RID: 22069 RVA: 0x00187498 File Offset: 0x00185698
	public bool IsDragonRequirement()
	{
		return this.IdDragon != -1;
	}

	// Token: 0x02000B3A RID: 2874
	public enum Requirement
	{
		// Token: 0x04004697 RID: 18071
		NONE,
		// Token: 0x04004698 RID: 18072
		DRAGON,
		// Token: 0x04004699 RID: 18073
		LIFE,
		// Token: 0x0400469A RID: 18074
		JUMP_DMG,
		// Token: 0x0400469B RID: 18075
		ATTACK_DMG,
		// Token: 0x0400469C RID: 18076
		ARMOR,
		// Token: 0x0400469D RID: 18077
		SKILL,
		// Token: 0x0400469E RID: 18078
		COUNT
	}
}
