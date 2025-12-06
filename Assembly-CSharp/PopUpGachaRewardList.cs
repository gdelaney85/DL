using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D1E RID: 3358
public class PopUpGachaRewardList : ViewController
{
	// Token: 0x060063BB RID: 25531 RVA: 0x001D3B3C File Offset: 0x001D1D3C
	public static PopUpGachaRewardList Create()
	{
		GameObject original = Resources.Load("Popups/PopUpGachaRewardList") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpGachaRewardList component = gameObject.GetComponent<PopUpGachaRewardList>();
		component.Init();
		return component;
	}

	// Token: 0x060063BC RID: 25532 RVA: 0x001D3B70 File Offset: 0x001D1D70
	public void SetRewardType()
	{
		this.CreateRewards(GameData.Instance.GetGachaRewardList());
		this.subTitle.SetKey("tid_rewards_list_sub", false, new string[]
		{
			GameData.Instance.GetGlobalGachaByKey("free_gacha_reward_number", "0").AsString
		});
	}

	// Token: 0x060063BD RID: 25533 RVA: 0x001D3BC0 File Offset: 0x001D1DC0
	private void CreateRewards(List<GachaRewardListData> rewards)
	{
		foreach (GachaRewardListData gachaRewardListData in rewards)
		{
			GameObject gameObject = NGUITools.AddChild(this.tableBase.gameObject, this.baseReward);
			if (gameObject != null)
			{
				RewardListItem component = gameObject.GetComponent<RewardListItem>();
				if (component != null)
				{
					component.SetValues(gachaRewardListData.Icon, gachaRewardListData.Amount, gachaRewardListData.Resource);
					gameObject.SetActive(true);
				}
			}
		}
		this.tableBase.Reposition();
	}

	// Token: 0x04005550 RID: 21840
	public GameObject baseReward;

	// Token: 0x04005551 RID: 21841
	public UIGrid tableBase;

	// Token: 0x04005552 RID: 21842
	public UILabel subTitle;
}
