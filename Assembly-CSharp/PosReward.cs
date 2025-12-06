using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

// Token: 0x02000B42 RID: 2882
public class PosReward
{
	// Token: 0x0600567A RID: 22138 RVA: 0x001879D8 File Offset: 0x00185BD8
	public PosReward()
	{
	}

	// Token: 0x0600567B RID: 22139 RVA: 0x001879EC File Offset: 0x00185BEC
	public PosReward(AttrDic node)
	{
		this.From = node["min"].AsValue.ToInt();
		this.To = node["max"].AsValue.ToInt();
		AttrDic asDic = node["reward"].AsDic;
		if (asDic.Keys.Count > 0)
		{
			ResourceData resourceData = new ResourceData(asDic);
			if (resourceData != null)
			{
				this.rewards.Add(resourceData);
			}
		}
		else
		{
			Debug.LogError("Missing reward in multiplayer tournament");
		}
	}

	// Token: 0x17000A54 RID: 2644
	// (get) Token: 0x0600567D RID: 22141 RVA: 0x00187A98 File Offset: 0x00185C98
	// (set) Token: 0x0600567C RID: 22140 RVA: 0x00187A8C File Offset: 0x00185C8C
	public int From { get; private set; }

	// Token: 0x17000A55 RID: 2645
	// (get) Token: 0x0600567F RID: 22143 RVA: 0x00187AAC File Offset: 0x00185CAC
	// (set) Token: 0x0600567E RID: 22142 RVA: 0x00187AA0 File Offset: 0x00185CA0
	public int To { get; private set; }

	// Token: 0x040046F6 RID: 18166
	private const string RewardKey = "reward";

	// Token: 0x040046F7 RID: 18167
	private const string MinKey = "min";

	// Token: 0x040046F8 RID: 18168
	private const string MaxKey = "max";

	// Token: 0x040046F9 RID: 18169
	public List<ResourceData> rewards = new List<ResourceData>();
}
