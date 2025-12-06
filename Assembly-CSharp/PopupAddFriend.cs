using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D24 RID: 3364
public class PopupAddFriend : ViewController
{
	// Token: 0x060063DB RID: 25563 RVA: 0x001D4944 File Offset: 0x001D2B44
	public static PopupAddFriend Create()
	{
		GameObject original = Resources.Load("Popups/PopupAddFriend") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupAddFriend component = gameObject.GetComponent<PopupAddFriend>();
		component.Init();
		return component;
	}

	// Token: 0x060063DC RID: 25564 RVA: 0x001D4978 File Offset: 0x001D2B78
	public override void Init()
	{
		base.Init();
		this.loading.SetActive(false);
		this.spscv.popDel = new SPScrollView.PopulateDelegate(this.UpdateInfoForCell);
		this.spscv.itemPrefab = this.cellPrefab;
		this.inputText.defaultText = ServiceLocator.Instance.LocalizationManager.GetWord("tid_add_friends_search", null);
	}

	// Token: 0x060063DD RID: 25565 RVA: 0x001D49E0 File Offset: 0x001D2BE0
	public void UpdateInfoForCell(Transform item, int dataIndex)
	{
		if (dataIndex < GameData.Instance.GetDLFriendsData().GetAvailableFriends().Count)
		{
			DLFriend dlfriend = GameData.Instance.GetDLFriendsData().GetAvailableFriends()[dataIndex];
			item.GetComponent<FriendManageCell>().Init(dlfriend.ID, false, FriendCellType.ADD, this);
		}
	}

	// Token: 0x060063DE RID: 25566 RVA: 0x001D4A34 File Offset: 0x001D2C34
	public void UpdateTable()
	{
		this.CommandCallback();
	}

	// Token: 0x060063DF RID: 25567 RVA: 0x001D4A3C File Offset: 0x001D2C3C
	public void OnSearchFriendSelected()
	{
		this.OnSubmitName();
	}

	// Token: 0x060063E0 RID: 25568 RVA: 0x001D4A44 File Offset: 0x001D2C44
	public void CommandCallback()
	{
		this.loading.SetActive(false);
		ArrayList arrayList = new ArrayList();
		List<DLFriend> availableFriends = GameData.Instance.GetDLFriendsData().GetAvailableFriends();
		for (int i = 0; i < availableFriends.Count; i++)
		{
			arrayList.Add(availableFriends[i]);
		}
		this.spscv.InitTableView(arrayList, true);
		this.scrollView.ResetPosition();
	}

	// Token: 0x060063E1 RID: 25569 RVA: 0x001D4AB0 File Offset: 0x001D2CB0
	public void OnSubmitName()
	{
		if (this.inputText.value == string.Empty)
		{
			this.inputText.value = null;
			this.inputText.RemoveFocus();
			return;
		}
		this.loading.SetActive(true);
		this.inputText.defaultText = this.inputText.value;
		this.inputText.RemoveFocus();
	}

	// Token: 0x04005581 RID: 21889
	public UIInput inputText;

	// Token: 0x04005582 RID: 21890
	public UIScrollView scrollView;

	// Token: 0x04005583 RID: 21891
	public SPScrollView spscv;

	// Token: 0x04005584 RID: 21892
	public GameObject cellPrefab;

	// Token: 0x04005585 RID: 21893
	public GameObject loading;
}
