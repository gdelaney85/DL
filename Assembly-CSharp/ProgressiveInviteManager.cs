using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

// Token: 0x02000B5A RID: 2906
public class ProgressiveInviteManager
{
	// Token: 0x060057D3 RID: 22483 RVA: 0x0018FBA4 File Offset: 0x0018DDA4
	public ProgressiveInviteManager(AttrDic data, int claimedFriendsFromLogin)
	{
		this._claimedFriendsFromLogin = claimedFriendsFromLogin;
		AttrList asList = data["rewards"].AsList;
		AttrList asList2 = data["parameters"].AsList;
		this._nodes = new List<ProgressiveInviteManager.Node>();
		ProgressiveInviteManager.Node node = null;
		IEnumerator<Attr> enumerator = asList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Attr attr = enumerator.Current;
			AttrDic asDic = attr.AsDic;
			ProgressiveInviteManager.Node node2 = new ProgressiveInviteManager.Node();
			node2.requiredAmount = asDic["required_amount"].AsValue.ToInt();
			node2.reward = new ResourceData(asDic["reward"].AsDic);
			node2.claimed = (this._nodes.Count < this.ClaimedFriends);
			if (node != null)
			{
				node.next = node2;
				node2.previous = node;
			}
			this._nodes.Add(node2);
			node = node2;
		}
		enumerator.Dispose();
		enumerator = asList2.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Attr attr2 = enumerator.Current;
			AttrDic asDic2 = attr2.AsDic;
			string a = asDic2["key"].ToString();
			AttrValue asValue = asDic2["value"].AsValue;
			if (a == "min_level_completed_required")
			{
				this.FriendRequiredLevelToClaim = asValue.ToInt();
			}
			else if (a == "reward_alternative_percentage_value")
			{
				this.RewardAlternativePercentageValue = asValue.ToFloat();
			}
		}
		enumerator.Dispose();
	}

	// Token: 0x17000AAB RID: 2731
	// (get) Token: 0x060057D4 RID: 22484 RVA: 0x0018FD3C File Offset: 0x0018DF3C
	public List<ProgressiveInviteManager.Node> Nodes
	{
		get
		{
			return this._nodes;
		}
	}

	// Token: 0x17000AAC RID: 2732
	// (get) Token: 0x060057D5 RID: 22485 RVA: 0x0018FD44 File Offset: 0x0018DF44
	public ProgressiveInviteManager.Node CurrentNode
	{
		get
		{
			return this._nodes[this.ClaimedFriends];
		}
	}

	// Token: 0x060057D6 RID: 22486 RVA: 0x0018FD58 File Offset: 0x0018DF58
	public void OnUserStateLoaded(UserState ustate)
	{
		this.UpdateNodeRewards();
	}

	// Token: 0x060057D7 RID: 22487 RVA: 0x0018FD60 File Offset: 0x0018DF60
	private void UpdateNodeRewards()
	{
		GameData instance = GameData.Instance;
		UserState instance2 = UserState.Instance;
		for (int i = 0; i < this._nodes.Count; i++)
		{
			ProgressiveInviteManager.Node node = this._nodes[i];
			if (node.isDragon || node.isSkin)
			{
				int type = node.reward.Type;
				SkinsDragon dragonSkinsByUniqueSkinId = instance.GetDragonSkinsByUniqueSkinId(type);
				DragonData dragonById = instance.GetDragonById(dragonSkinsByUniqueSkinId.DragonID);
				CostDragon costDragon = null;
				if (node.isDragon && instance2.OwnsDragon(dragonById))
				{
					costDragon = dragonById.Cost;
				}
				else if (node.isSkin && instance2.HasSkinOwned(dragonById, dragonSkinsByUniqueSkinId.SkinID))
				{
					costDragon = dragonSkinsByUniqueSkinId.Cost;
				}
				if (costDragon != null)
				{
					GameResourcesManager.ResourceType typeResource = (costDragon.CostType != CostDragon.UseToBuy.GEMS) ? GameResourcesManager.ResourceType.GOLD : GameResourcesManager.ResourceType.GEMS;
					int quantity = (int)((float)costDragon.Quantity * this.RewardAlternativePercentageValue);
					node.reward = new ResourceData(typeResource, quantity, 0, 0);
				}
			}
		}
	}

	// Token: 0x060057D8 RID: 22488 RVA: 0x0018FE70 File Offset: 0x0018E070
	public bool Enabled()
	{
		return GameData.Instance.GetViralityGlobalByKey("progressive_invite_enabled", "true").AsBool;
	}

	// Token: 0x060057D9 RID: 22489 RVA: 0x0018FE8C File Offset: 0x0018E08C
	public void ClaimFriend()
	{
		ProgressiveInviteManager.Node node = this._nodes[this.ClaimedFriends];
		ResourceData reward = node.reward;
		UserState.Instance.AddResource(reward, "ProgressiveInvite", string.Empty, true, false);
		bool flag = reward.TypeResource == GameResourcesManager.ResourceType.SKIN || reward.TypeResource == GameResourcesManager.ResourceType.DRAGON;
		EventTrackerHelper.ProgressiveFriendClaimed(this.ClaimedFriends, reward.TypeResource, (!flag) ? reward.Value : reward.Type);
		node.claimed = true;
		this.claimedFriendsThisSession++;
	}

	// Token: 0x17000AAD RID: 2733
	// (get) Token: 0x060057DA RID: 22490 RVA: 0x0018FF20 File Offset: 0x0018E120
	public int ClaimedFriends
	{
		get
		{
			return this.claimedFriendsThisSession + this._claimedFriendsFromLogin;
		}
	}

	// Token: 0x04004936 RID: 18742
	private List<ProgressiveInviteManager.Node> _nodes;

	// Token: 0x04004937 RID: 18743
	public readonly int FriendRequiredLevelToClaim = -1;

	// Token: 0x04004938 RID: 18744
	public readonly float RewardAlternativePercentageValue = 1f;

	// Token: 0x04004939 RID: 18745
	private int claimedFriendsThisSession;

	// Token: 0x0400493A RID: 18746
	private readonly int _claimedFriendsFromLogin;

	// Token: 0x0400493B RID: 18747
	public bool PendingToClaimCardNodes;

	// Token: 0x02000B5B RID: 2907
	public class Node
	{
		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x060057DC RID: 22492 RVA: 0x0018FF40 File Offset: 0x0018E140
		public bool isDragon
		{
			get
			{
				return this.reward.TypeResource == GameResourcesManager.ResourceType.DRAGON;
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x060057DD RID: 22493 RVA: 0x0018FF50 File Offset: 0x0018E150
		public bool isSkin
		{
			get
			{
				return this.reward.TypeResource == GameResourcesManager.ResourceType.SKIN;
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x060057DE RID: 22494 RVA: 0x0018FF60 File Offset: 0x0018E160
		public bool isSingleReward
		{
			get
			{
				return this.isDragon || this.isSkin || this.reward.Value == 1;
			}
		}

		// Token: 0x0400493C RID: 18748
		public int requiredAmount = 1;

		// Token: 0x0400493D RID: 18749
		public ResourceData reward;

		// Token: 0x0400493E RID: 18750
		public bool claimed;

		// Token: 0x0400493F RID: 18751
		public ProgressiveInviteManager.Node previous;

		// Token: 0x04004940 RID: 18752
		public ProgressiveInviteManager.Node next;
	}
}
