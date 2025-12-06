using System;
using System.Collections.Generic;

// Token: 0x02000B20 RID: 2848
public class GamePlayExperienceData
{
	// Token: 0x06005542 RID: 21826 RVA: 0x00184F84 File Offset: 0x00183184
	public GamePlayExperienceData(Dictionary<GAMEPLAY_ITEM, int> dic)
	{
		this.dicItems = dic;
	}

	// Token: 0x170009D3 RID: 2515
	// (get) Token: 0x06005543 RID: 21827 RVA: 0x00184F94 File Offset: 0x00183194
	public Dictionary<GAMEPLAY_ITEM, int> DicItems
	{
		get
		{
			return this.dicItems;
		}
	}

	// Token: 0x040045DE RID: 17886
	private Dictionary<GAMEPLAY_ITEM, int> dicItems;
}
