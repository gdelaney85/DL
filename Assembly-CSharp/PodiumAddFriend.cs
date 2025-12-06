using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C1C RID: 3100
public class PodiumAddFriend : MonoBehaviour
{
	// Token: 0x06005CD8 RID: 23768 RVA: 0x001A8464 File Offset: 0x001A6664
	private bool CheckIfUserIsAFriend()
	{
		DLFriend friend = GameData.Instance.GetDLFriendsData().GetFriend(this.playerID.ToString());
		return friend != null;
	}

	// Token: 0x06005CD9 RID: 23769 RVA: 0x001A8494 File Offset: 0x001A6694
	public void Init()
	{
		this.playerLabel.SetText(this.playerName, false);
		this.levelLabel.SetText(this.levelPlayer.ToString(), false);
		if (this.CheckIfUserIsAFriend() || this.askedFriend)
		{
			this.spriteFriend.gameObject.SetActive(true);
			this.buttonAddFriend.gameObject.SetActive(false);
			this.buttonAdd.gameObject.SetActive(false);
		}
		else
		{
			this.spriteFriend.gameObject.SetActive(false);
			this.buttonAddFriend.gameObject.SetActive(true);
			this.buttonAdd.gameObject.SetActive(true);
		}
	}

	// Token: 0x06005CDA RID: 23770 RVA: 0x001A854C File Offset: 0x001A674C
	public void SetInfoAndColor(int id, bool user)
	{
		this.playerLabel.color = ((!user) ? Color.white : this.yellowColor);
		this.playerLabel.SetText(NetworkGameInfo.Instance.NameByID[id], false);
	}

	// Token: 0x06005CDB RID: 23771 RVA: 0x001A8598 File Offset: 0x001A6798
	public void OnButtonClick()
	{
		this.buttonAdd.gameObject.SetActive(false);
		if (this.playerID > 0L)
		{
			CommandHelper.SendFriendRequestCommand(new List<long>
			{
				this.playerID
			}, HttpConnectionManager.Instance.UserId);
		}
		this.askedFriend = true;
		this.spriteFriend.gameObject.SetActive(true);
		this.buttonAddFriend.gameObject.SetActive(false);
	}

	// Token: 0x04004DA0 RID: 19872
	private Color yellowColor = new Color(1f, 0.99607843f, 0.03529412f);

	// Token: 0x04004DA1 RID: 19873
	public UILabel playerLabel;

	// Token: 0x04004DA2 RID: 19874
	public UILabel levelLabel;

	// Token: 0x04004DA3 RID: 19875
	public UISprite buttonAddFriend;

	// Token: 0x04004DA4 RID: 19876
	public UISprite spriteFriend;

	// Token: 0x04004DA5 RID: 19877
	public long playerID;

	// Token: 0x04004DA6 RID: 19878
	public int levelPlayer;

	// Token: 0x04004DA7 RID: 19879
	public string playerName;

	// Token: 0x04004DA8 RID: 19880
	public UIButton buttonAdd;

	// Token: 0x04004DA9 RID: 19881
	private bool askedFriend;
}
