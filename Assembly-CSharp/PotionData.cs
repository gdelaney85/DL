using System;
using System.Collections.Generic;

// Token: 0x02000B59 RID: 2905
public class PotionData
{
	// Token: 0x060057D0 RID: 22480 RVA: 0x0018FB3C File Offset: 0x0018DD3C
	public PotionData(List<PotionItem> aList)
	{
		this.listPotions = aList;
	}

	// Token: 0x17000AAA RID: 2730
	// (get) Token: 0x060057D1 RID: 22481 RVA: 0x0018FB4C File Offset: 0x0018DD4C
	public List<PotionItem> ListPotions
	{
		get
		{
			return this.listPotions;
		}
	}

	// Token: 0x060057D2 RID: 22482 RVA: 0x0018FB54 File Offset: 0x0018DD54
	public PotionItem GetPotionByID(int id)
	{
		for (int i = 0; i < this.listPotions.Count; i++)
		{
			if (this.listPotions[i].ID == id)
			{
				return this.listPotions[i];
			}
		}
		return null;
	}

	// Token: 0x04004935 RID: 18741
	private List<PotionItem> listPotions;
}
