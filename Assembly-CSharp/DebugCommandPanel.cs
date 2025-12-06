using System;
using System.Collections.Generic;
using Facebook.Unity;
using UnityEngine;

// Token: 0x0200093A RID: 2362
public class DebugCommandPanel : IDebugPanel
{
	// Token: 0x060043EF RID: 17391 RVA: 0x0012911C File Offset: 0x0012731C
	public DebugCommandPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x060043F0 RID: 17392 RVA: 0x00129128 File Offset: 0x00127328
	public override void Start()
	{
	}

	// Token: 0x060043F1 RID: 17393 RVA: 0x0012912C File Offset: 0x0012732C
	public override void OnDestroy()
	{
	}

	// Token: 0x060043F2 RID: 17394 RVA: 0x00129130 File Offset: 0x00127330
	public override void OnEnable()
	{
	}

	// Token: 0x060043F3 RID: 17395 RVA: 0x00129134 File Offset: 0x00127334
	public override void OnDisable()
	{
	}

	// Token: 0x060043F4 RID: 17396 RVA: 0x00129138 File Offset: 0x00127338
	public override void Update()
	{
	}

	// Token: 0x060043F5 RID: 17397 RVA: 0x0012913C File Offset: 0x0012733C
	public override void OnGUI()
	{
		GUI.color = Color.white;
		string text = "UserId : " + HttpConnectionManager.Instance.UserId.ToString();
		string text2 = "Environment : " + HttpConnectionManager.Instance.GetEnvironment();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text2, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		int num = 472;
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Command Error : " + num, new GUILayoutOption[0]))
		{
			this.CommandError(num);
			this.ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Send Sync", new GUILayoutOption[0]))
		{
			this.SendSync();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Test All Commands", new GUILayoutOption[0]))
		{
			this.SendAllCommands();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Send Ask For Life", new GUILayoutOption[0]))
		{
			this.SendAskForLife();
			this.ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Send Life", new GUILayoutOption[0]))
		{
			this.SendLife();
			this.ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Send Ask Join Room", new GUILayoutOption[0]))
		{
			this.SendAskJoinRoom();
			this.ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Send Friend Request", new GUILayoutOption[0]))
		{
			this.SendFriendRequest();
			this.ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Send Tournament Finished", new GUILayoutOption[0]))
		{
			this.SendTournamentFinished();
			this.ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Send UserName", new GUILayoutOption[0]))
		{
			this.SendUserName();
			this.ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Send Refresh MP Friends : Facebook Required", new GUILayoutOption[0]))
		{
			this.SendRefreshMultiplayerFriends();
			this.ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Send Process Inbox Message", new GUILayoutOption[0]))
		{
			this.SendProcessingBackendMessage();
			this.ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Send Update Goal MP Message", new GUILayoutOption[0]))
		{
			this.SendUpdateMPGoalMessage();
			this.ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Send Finsih Goal MP Message", new GUILayoutOption[0]))
		{
			this.SendFinishMPGoalMessage();
			this.ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Send Start Race", new GUILayoutOption[0]))
		{
			this.SendStartRace();
			this.ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Send End Race", new GUILayoutOption[0]))
		{
			this.SendEndRace();
			this.ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Send Change Tournament Category", new GUILayoutOption[0]))
		{
			this.SendChangeTournamentCategory();
			this.ForceSend();
		}
		GUILayout.EndHorizontal();
	}

	// Token: 0x060043F6 RID: 17398 RVA: 0x001294D4 File Offset: 0x001276D4
	private void SendAllCommands()
	{
		this.SendAskForLife();
		this.SendLife();
		this.SendAskJoinRoom();
		this.SendFriendRequest();
		this.SendMultiplayerRoomClosed();
		this.SendTournamentFinished();
		this.SendUserName();
		this.SendRefreshMultiplayerFriends();
		this.SendProcessingBackendMessage();
		this.SendUpdateMPGoalMessage();
		this.SendFinishMPGoalMessage();
		this.SendStartRace();
		this.SendEndRace();
		this.SendChangeTournamentCategory();
		this.SendSync();
	}

	// Token: 0x060043F7 RID: 17399 RVA: 0x0012953C File Offset: 0x0012773C
	private void SendAskForLife()
	{
		CommandHelper.AskForLifeCommand(new List<long>(), HttpConnectionManager.Instance.UserId);
	}

	// Token: 0x060043F8 RID: 17400 RVA: 0x00129554 File Offset: 0x00127754
	private void SendLife()
	{
		CommandHelper.SendLiveCommand(new List<long>(), HttpConnectionManager.Instance.UserId);
	}

	// Token: 0x060043F9 RID: 17401 RVA: 0x0012956C File Offset: 0x0012776C
	private void SendAskJoinRoom()
	{
		CommandHelper.AskJoinRoomCommand(new List<long>(), HttpConnectionManager.Instance.UserId, "room1");
	}

	// Token: 0x060043FA RID: 17402 RVA: 0x00129588 File Offset: 0x00127788
	private void SendFriendRequest()
	{
		CommandHelper.SendFriendRequestCommand(new List<long>(), HttpConnectionManager.Instance.UserId);
	}

	// Token: 0x060043FB RID: 17403 RVA: 0x001295A0 File Offset: 0x001277A0
	private void SendMultiplayerRoomClosed()
	{
		CommandHelper.SetMultiplayerRoomClosed(new List<long>(), "room1");
	}

	// Token: 0x060043FC RID: 17404 RVA: 0x001295B4 File Offset: 0x001277B4
	private void SendTournamentFinished()
	{
		CommandHelper.SendTournamentFinished(HttpConnectionManager.Instance.UserId, true, false, UserState.Instance.CurrentDragonID, UserState.Instance.GetCurrentSelectedSkin(), UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID), null, null);
	}

	// Token: 0x060043FD RID: 17405 RVA: 0x001295FC File Offset: 0x001277FC
	private void SendUserName()
	{
		CommandHelper.SendSetUserNameCommand("Romualdo", null, false);
	}

	// Token: 0x060043FE RID: 17406 RVA: 0x0012960C File Offset: 0x0012780C
	private void SendRefreshMultiplayerFriends()
	{
		if (FB.IsLoggedIn)
		{
			CommandHelper.RefreshMultiplayerFriends(HttpConnectionManager.Instance.UserId, AccessToken.CurrentAccessToken.TokenString);
		}
	}

	// Token: 0x060043FF RID: 17407 RVA: 0x0012963C File Offset: 0x0012783C
	private void SendProcessingBackendMessage()
	{
		CommandHelper.ProcessingBackendMessageCommand(HttpConnectionManager.Instance.UserId, "1", true);
	}

	// Token: 0x06004400 RID: 17408 RVA: 0x00129654 File Offset: 0x00127854
	private void SendUpdateMPGoalMessage()
	{
		CommandHelper.UpdateMPGoalMessageCommand("goal1", 20);
	}

	// Token: 0x06004401 RID: 17409 RVA: 0x00129664 File Offset: 0x00127864
	private void SendFinishMPGoalMessage()
	{
		CommandHelper.FinishMPGoalMessageCommand("goal1");
	}

	// Token: 0x06004402 RID: 17410 RVA: 0x00129670 File Offset: 0x00127870
	private void SendStartRace()
	{
		CommandHelper.SendStartRaceCommand();
	}

	// Token: 0x06004403 RID: 17411 RVA: 0x00129678 File Offset: 0x00127878
	private void SendEndRace()
	{
		CommandHelper.SendEndRaceCommand(1, UserState.Instance.CurrentDragonID, UserState.Instance.GetCurrentSelectedSkin(), UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID));
	}

	// Token: 0x06004404 RID: 17412 RVA: 0x001296B4 File Offset: 0x001278B4
	private void SendChangeTournamentCategory()
	{
		CommandHelper.ChangeTournamentCategoryCommand(RankingData.StringGivenTournamentType(RankingType.MP_BRONZE), 0, 0, 1);
	}

	// Token: 0x06004405 RID: 17413 RVA: 0x001296C4 File Offset: 0x001278C4
	private void SendSync()
	{
		UserState.Instance.SaveState(true);
	}

	// Token: 0x06004406 RID: 17414 RVA: 0x001296D4 File Offset: 0x001278D4
	private void CommandError(int errorId)
	{
		CommandHelper.ForceCommandError(errorId);
	}

	// Token: 0x06004407 RID: 17415 RVA: 0x001296DC File Offset: 0x001278DC
	private void ForceSend()
	{
		CommandHelper.Send();
	}
}
