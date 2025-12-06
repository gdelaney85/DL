using System;
using UnityEngine;

// Token: 0x02000AAF RID: 2735
public class MultiplayerFriendManageCell : MonoBehaviour
{
	// Token: 0x060050E2 RID: 20706 RVA: 0x00173AE4 File Offset: 0x00171CE4
	public void Init(string aid, MultiplayerFriendCellType aType, bool show, PopupAddFriend apaf)
	{
		this.id = aid;
		this.paf = apaf;
		DLFriend availableFriend = GameData.Instance.GetDLFriendsData().GetAvailableFriend(aid);
		if (availableFriend != null)
		{
			this.nameLabel.SetText(availableFriend.Name, false);
		}
		this.addButton.SetActive(aType == MultiplayerFriendCellType.ADD);
		this.removeButton.SetActive(aType == MultiplayerFriendCellType.REMOVE);
		this.objBackground.SetActive(show);
		base.GetComponent<SPScrollItemView>().verifyVisibilityDel = new SPScrollItemView.VisibilityDelegate(this.VerifyVisibility);
	}

	// Token: 0x060050E3 RID: 20707 RVA: 0x00173B6C File Offset: 0x00171D6C
	public void Add()
	{
		DLFriend availableFriend = GameData.Instance.GetDLFriendsData().GetAvailableFriend(this.id);
		GameData.Instance.GetDLFriendsData().AddFriend(availableFriend.ID, availableFriend.Name, availableFriend.State, true, availableFriend.IsBot);
		this.paf.UpdateTable();
	}

	// Token: 0x060050E4 RID: 20708 RVA: 0x00173BC4 File Offset: 0x00171DC4
	public bool VerifyVisibility()
	{
		return base.GetComponent<SPScrollItemView>().panel.IsVisible(this.background);
	}

	// Token: 0x0400411E RID: 16670
	private string id;

	// Token: 0x0400411F RID: 16671
	public GameObject objBackground;

	// Token: 0x04004120 RID: 16672
	public UIWidget background;

	// Token: 0x04004121 RID: 16673
	public UILabel nameLabel;

	// Token: 0x04004122 RID: 16674
	public GameObject addButton;

	// Token: 0x04004123 RID: 16675
	public GameObject removeButton;

	// Token: 0x04004124 RID: 16676
	private PopupAddFriend paf;
}
