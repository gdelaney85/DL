using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200028C RID: 652
[Serializable]
public class InvGameItem
{
	// Token: 0x06001518 RID: 5400 RVA: 0x0004D03C File Offset: 0x0004B23C
	public InvGameItem(int id)
	{
		this.mBaseItemID = id;
	}

	// Token: 0x06001519 RID: 5401 RVA: 0x0004D05C File Offset: 0x0004B25C
	public InvGameItem(int id, InvBaseItem bi)
	{
		this.mBaseItemID = id;
		this.mBaseItem = bi;
	}

	// Token: 0x17000288 RID: 648
	// (get) Token: 0x0600151A RID: 5402 RVA: 0x0004D08C File Offset: 0x0004B28C
	public int baseItemID
	{
		get
		{
			return this.mBaseItemID;
		}
	}

	// Token: 0x17000289 RID: 649
	// (get) Token: 0x0600151B RID: 5403 RVA: 0x0004D094 File Offset: 0x0004B294
	public InvBaseItem baseItem
	{
		get
		{
			if (this.mBaseItem == null)
			{
				this.mBaseItem = InvDatabase.FindByID(this.baseItemID);
			}
			return this.mBaseItem;
		}
	}

	// Token: 0x1700028A RID: 650
	// (get) Token: 0x0600151C RID: 5404 RVA: 0x0004D0C4 File Offset: 0x0004B2C4
	public string name
	{
		get
		{
			if (this.baseItem == null)
			{
				return null;
			}
			return this.quality.ToString() + " " + this.baseItem.name;
		}
	}

	// Token: 0x1700028B RID: 651
	// (get) Token: 0x0600151D RID: 5405 RVA: 0x0004D104 File Offset: 0x0004B304
	public float statMultiplier
	{
		get
		{
			float num = 0f;
			switch (this.quality)
			{
			case InvGameItem.Quality.Broken:
				num = 0f;
				break;
			case InvGameItem.Quality.Cursed:
				num = -1f;
				break;
			case InvGameItem.Quality.Damaged:
				num = 0.25f;
				break;
			case InvGameItem.Quality.Worn:
				num = 0.9f;
				break;
			case InvGameItem.Quality.Sturdy:
				num = 1f;
				break;
			case InvGameItem.Quality.Polished:
				num = 1.1f;
				break;
			case InvGameItem.Quality.Improved:
				num = 1.25f;
				break;
			case InvGameItem.Quality.Crafted:
				num = 1.5f;
				break;
			case InvGameItem.Quality.Superior:
				num = 1.75f;
				break;
			case InvGameItem.Quality.Enchanted:
				num = 2f;
				break;
			case InvGameItem.Quality.Epic:
				num = 2.5f;
				break;
			case InvGameItem.Quality.Legendary:
				num = 3f;
				break;
			}
			float num2 = (float)this.itemLevel / 50f;
			return num * Mathf.Lerp(num2, num2 * num2, 0.5f);
		}
	}

	// Token: 0x1700028C RID: 652
	// (get) Token: 0x0600151E RID: 5406 RVA: 0x0004D200 File Offset: 0x0004B400
	public Color color
	{
		get
		{
			Color result = Color.white;
			switch (this.quality)
			{
			case InvGameItem.Quality.Broken:
				result = new Color(0.4f, 0.2f, 0.2f);
				break;
			case InvGameItem.Quality.Cursed:
				result = Color.red;
				break;
			case InvGameItem.Quality.Damaged:
				result = new Color(0.4f, 0.4f, 0.4f);
				break;
			case InvGameItem.Quality.Worn:
				result = new Color(0.7f, 0.7f, 0.7f);
				break;
			case InvGameItem.Quality.Sturdy:
				result = new Color(1f, 1f, 1f);
				break;
			case InvGameItem.Quality.Polished:
				result = NGUIMath.HexToColor(3774856959U);
				break;
			case InvGameItem.Quality.Improved:
				result = NGUIMath.HexToColor(2480359935U);
				break;
			case InvGameItem.Quality.Crafted:
				result = NGUIMath.HexToColor(1325334783U);
				break;
			case InvGameItem.Quality.Superior:
				result = NGUIMath.HexToColor(12255231U);
				break;
			case InvGameItem.Quality.Enchanted:
				result = NGUIMath.HexToColor(1937178111U);
				break;
			case InvGameItem.Quality.Epic:
				result = NGUIMath.HexToColor(2516647935U);
				break;
			case InvGameItem.Quality.Legendary:
				result = NGUIMath.HexToColor(4287627519U);
				break;
			}
			return result;
		}
	}

	// Token: 0x0600151F RID: 5407 RVA: 0x0004D340 File Offset: 0x0004B540
	public List<InvStat> CalculateStats()
	{
		List<InvStat> list = new List<InvStat>();
		if (this.baseItem != null)
		{
			float statMultiplier = this.statMultiplier;
			List<InvStat> stats = this.baseItem.stats;
			int i = 0;
			int count = stats.Count;
			while (i < count)
			{
				InvStat invStat = stats[i];
				int num = Mathf.RoundToInt(statMultiplier * (float)invStat.amount);
				if (num != 0)
				{
					bool flag = false;
					int j = 0;
					int count2 = list.Count;
					while (j < count2)
					{
						InvStat invStat2 = list[j];
						if (invStat2.id == invStat.id && invStat2.modifier == invStat.modifier)
						{
							invStat2.amount += num;
							flag = true;
							break;
						}
						j++;
					}
					if (!flag)
					{
						list.Add(new InvStat
						{
							id = invStat.id,
							amount = num,
							modifier = invStat.modifier
						});
					}
				}
				i++;
			}
			list.Sort(new Comparison<InvStat>(InvStat.CompareArmor));
		}
		return list;
	}

	// Token: 0x04000ECD RID: 3789
	[SerializeField]
	private int mBaseItemID;

	// Token: 0x04000ECE RID: 3790
	public InvGameItem.Quality quality = InvGameItem.Quality.Sturdy;

	// Token: 0x04000ECF RID: 3791
	public int itemLevel = 1;

	// Token: 0x04000ED0 RID: 3792
	private InvBaseItem mBaseItem;

	// Token: 0x0200028D RID: 653
	public enum Quality
	{
		// Token: 0x04000ED2 RID: 3794
		Broken,
		// Token: 0x04000ED3 RID: 3795
		Cursed,
		// Token: 0x04000ED4 RID: 3796
		Damaged,
		// Token: 0x04000ED5 RID: 3797
		Worn,
		// Token: 0x04000ED6 RID: 3798
		Sturdy,
		// Token: 0x04000ED7 RID: 3799
		Polished,
		// Token: 0x04000ED8 RID: 3800
		Improved,
		// Token: 0x04000ED9 RID: 3801
		Crafted,
		// Token: 0x04000EDA RID: 3802
		Superior,
		// Token: 0x04000EDB RID: 3803
		Enchanted,
		// Token: 0x04000EDC RID: 3804
		Epic,
		// Token: 0x04000EDD RID: 3805
		Legendary,
		// Token: 0x04000EDE RID: 3806
		_LastDoNotUse
	}
}
