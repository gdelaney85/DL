using System;
using UnityEngine;

// Token: 0x02000A6F RID: 2671
public class FriendManageCell : MonoBehaviour
{
	// Token: 0x06004E72 RID: 20082 RVA: 0x0016212C File Offset: 0x0016032C
	public void Init(string aid, bool inFacebook, FriendCellType aType, PopupAddFriend apaf)
	{
		this.id = aid;
		this.paf = apaf;
		DLFriend dlfriend = GameData.Instance.GetDLFriendsData().GetFriend(aid);
		if (dlfriend == null)
		{
			dlfriend = GameData.Instance.GetDLFriendsData().GetAvailableFriend(aid);
		}
		if (dlfriend != null)
		{
			this.nameLabel.SetText(dlfriend.Name, false);
		}
		this.addButton.SetActive(aType == FriendCellType.ADD);
		this.removeButton.SetActive(aType == FriendCellType.REMOVE);
		this.facebookObj.SetActive(inFacebook && aType != FriendCellType.FACEBOOK);
		base.GetComponent<SPScrollItemView>().verifyVisibilityDel = new SPScrollItemView.VisibilityDelegate(this.VerifyVisibility);
	}

	// Token: 0x06004E73 RID: 20083 RVA: 0x001621D8 File Offset: 0x001603D8
	public void Init(UserState.SocialFriend ff)
	{
		this.paf = null;
		this.nameLabel.SetText(ff.name, false);
		this.addButton.SetActive(false);
		this.removeButton.SetActive(false);
		this.facebookObj.SetActive(false);
		base.GetComponent<SPScrollItemView>().verifyVisibilityDel = new SPScrollItemView.VisibilityDelegate(this.VerifyVisibility);
	}

	// Token: 0x06004E74 RID: 20084 RVA: 0x0016223C File Offset: 0x0016043C
	public void Add()
	{
		DLFriend availableFriend = GameData.Instance.GetDLFriendsData().GetAvailableFriend(this.id);
		GameData.Instance.GetDLFriendsData().AddFriend(availableFriend.ID, availableFriend.Name, availableFriend.State, true, availableFriend.IsBot);
		this.paf.UpdateTable();
	}

	// Token: 0x06004E75 RID: 20085 RVA: 0x00162294 File Offset: 0x00160494
	public void Remove()
	{
		GameData.Instance.GetDLFriendsData().RemoveFriend(this.id);
	}

	// Token: 0x06004E76 RID: 20086 RVA: 0x001622AC File Offset: 0x001604AC
	public bool VerifyVisibility()
	{
		return base.GetComponent<SPScrollItemView>().panel.IsVisible(this.background);
	}

	// Token: 0x04003DEE RID: 15854
	private string id;

	// Token: 0x04003DEF RID: 15855
	public UIWidget background;

	// Token: 0x04003DF0 RID: 15856
	public UILabel nameLabel;

	// Token: 0x04003DF1 RID: 15857
	public GameObject facebookObj;

	// Token: 0x04003DF2 RID: 15858
	public GameObject addButton;

	// Token: 0x04003DF3 RID: 15859
	public GameObject removeButton;

	// Token: 0x04003DF4 RID: 15860
	private PopupAddFriend paf;
}
