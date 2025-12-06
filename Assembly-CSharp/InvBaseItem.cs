using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000288 RID: 648
[Serializable]
public class InvBaseItem
{
	// Token: 0x04000EB1 RID: 3761
	public int id16;

	// Token: 0x04000EB2 RID: 3762
	public string name;

	// Token: 0x04000EB3 RID: 3763
	public string description;

	// Token: 0x04000EB4 RID: 3764
	public InvBaseItem.Slot slot;

	// Token: 0x04000EB5 RID: 3765
	public int minItemLevel = 1;

	// Token: 0x04000EB6 RID: 3766
	public int maxItemLevel = 50;

	// Token: 0x04000EB7 RID: 3767
	public List<InvStat> stats = new List<InvStat>();

	// Token: 0x04000EB8 RID: 3768
	public GameObject attachment;

	// Token: 0x04000EB9 RID: 3769
	public Color color = Color.white;

	// Token: 0x04000EBA RID: 3770
	public UIAtlas iconAtlas;

	// Token: 0x04000EBB RID: 3771
	public string iconName = string.Empty;

	// Token: 0x02000289 RID: 649
	public enum Slot
	{
		// Token: 0x04000EBD RID: 3773
		None,
		// Token: 0x04000EBE RID: 3774
		Weapon,
		// Token: 0x04000EBF RID: 3775
		Shield,
		// Token: 0x04000EC0 RID: 3776
		Body,
		// Token: 0x04000EC1 RID: 3777
		Shoulders,
		// Token: 0x04000EC2 RID: 3778
		Bracers,
		// Token: 0x04000EC3 RID: 3779
		Boots,
		// Token: 0x04000EC4 RID: 3780
		Trinket,
		// Token: 0x04000EC5 RID: 3781
		_LastDoNotUse
	}
}
