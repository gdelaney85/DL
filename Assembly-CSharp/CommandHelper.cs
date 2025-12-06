using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Network;
using SocialPoint.ServerSync;

// Token: 0x02000D5B RID: 3419
public class CommandHelper
{
	// Token: 0x06006572 RID: 25970 RVA: 0x001DC184 File Offset: 0x001DA384
	public static Attr AutoSync()
	{
		if (UserState.IsValid && UserState.SyncEnabled)
		{
			return UserState.Instance.Serialize();
		}
		return null;
	}

	// Token: 0x06006573 RID: 25971 RVA: 0x001DC1B4 File Offset: 0x001DA3B4
	public static void OnCommandQueueResponseReceive(HttpResponse resp)
	{
	}

	// Token: 0x06006574 RID: 25972 RVA: 0x001DC1B8 File Offset: 0x001DA3B8
	public static void OnCommandQueueResponseAttrReceive(AttrDic dic)
	{
	}

	// Token: 0x06006575 RID: 25973 RVA: 0x001DC1BC File Offset: 0x001DA3BC
	public static void OnCommandQueueGeneralError(CommandQueueErrorType errorType, Error error)
	{
		CommandHelper.LogError(string.Format("Command Queue Error : {0} ", error.ToString()));
		if (error.Code != 500)
		{
			if (errorType != CommandQueueErrorType.ClockChange)
			{
				ServiceLocator.Instance.OnCommandError(PopUpEffectInformation.TypeInformation.NoConnectionToServer);
			}
			else
			{
				ServiceLocator.Instance.OnCommandError(PopUpEffectInformation.TypeInformation.NoConnectionClockChange);
			}
		}
	}

	// Token: 0x06006576 RID: 25974 RVA: 0x001DC21C File Offset: 0x001DA41C
	public static void OnCommandQueueSyncChange()
	{
		if (ServiceLocator.Instance.CommandQueue.Synced)
		{
			UIController.Instance.ConnectivityController.WifiOn();
		}
		else
		{
			UIController.Instance.ConnectivityController.WifiOff();
		}
	}

	// Token: 0x06006577 RID: 25975 RVA: 0x001DC260 File Offset: 0x001DA460
	public static void OnCommandQueueCommandError(Command cmd, Error error, Attr resp)
	{
		if (cmd.Id == "sync_tournament")
		{
			NodemapScenesController.Instance.MultiPlayerRankingUI.FinishedLoadingDataWithError();
		}
		else
		{
			ServiceLocator.Instance.OnCommandError(PopUpEffectInformation.TypeInformation.NoConnectionToServer);
		}
	}

	// Token: 0x06006578 RID: 25976 RVA: 0x001DC2A4 File Offset: 0x001DA4A4
	public static void AddSentMessage(string id)
	{
		CommandHelper.SentInboxMessages.Add(id);
	}

	// Token: 0x06006579 RID: 25977 RVA: 0x001DC2B4 File Offset: 0x001DA4B4
	public static List<string> CheckIfMessagePreparedToSend(List<string> lcomm)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < lcomm.Count; i++)
		{
			for (int j = 0; j < CommandHelper.SentInboxMessages.Count; j++)
			{
				if (CommandHelper.SentInboxMessages[j] == lcomm[i])
				{
					list.Add(lcomm[i]);
				}
			}
		}
		return list;
	}

	// Token: 0x0600657A RID: 25978 RVA: 0x001DC324 File Offset: 0x001DA524
	public static void AddUserStateCommand(Attr args, bool send)
	{
		Command cmd = new DLSyncCommand(args);
		CommandHelper.EnqueueAndSend(cmd, true, send, null);
	}

	// Token: 0x0600657B RID: 25979 RVA: 0x001DC344 File Offset: 0x001DA544
	public static void SendRemoveFriendCommand(string friendToRemove)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("userIdFrom", long.Parse(HttpConnectionManager.Instance.UserId.ToString()));
		attrDic.SetValue("userIdTo", long.Parse(friendToRemove));
		Command cmd = new DLCommand("remove_friendship", attrDic, false, true);
		CommandHelper.Enqueue(cmd, null);
	}

	// Token: 0x0600657C RID: 25980 RVA: 0x001DC3A4 File Offset: 0x001DA5A4
	public static void SendSocialCommand(List<long> ids, ulong sender, string action, string info)
	{
		AttrList attrList = new AttrList(null);
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("info", info);
		attrList.Add(attrDic);
		AttrList attrList2 = new AttrList(null);
		foreach (long val in ids)
		{
			attrList2.AddValue(val);
		}
		AttrDic attrDic2 = new AttrDic(null);
		attrDic2.SetValue("senderId", (long)sender);
		attrDic2.Set("to", attrList2);
		attrDic2.SetValue("type", action);
		attrDic2.Set("parameters", attrList);
		Command cmd = new DLCommand("client_add_request", attrDic2, false, true);
		CommandHelper.Enqueue(cmd, null);
	}

	// Token: 0x0600657D RID: 25981 RVA: 0x001DC48C File Offset: 0x001DA68C
	public static void AskForLifeCommand(List<long> ids, ulong sender)
	{
		CommandHelper.SendSocialCommand(ids, sender, CommandHelper.ASK_LIVES_COMMAND, string.Empty);
	}

	// Token: 0x0600657E RID: 25982 RVA: 0x001DC4A0 File Offset: 0x001DA6A0
	public static void AskJoinRoomCommand(List<long> ids, ulong sender, string room)
	{
		CommandHelper.SendSocialCommand(ids, sender, CommandHelper.ASK_JOIN_ROOM, room);
	}

	// Token: 0x0600657F RID: 25983 RVA: 0x001DC4B0 File Offset: 0x001DA6B0
	public static void SendFriendRequestCommand(List<long> ids, ulong sender)
	{
		CommandHelper.SendSocialCommand(ids, sender, CommandHelper.FRIEND_REQUEST_COMMAND, string.Empty);
	}

	// Token: 0x06006580 RID: 25984 RVA: 0x001DC4C4 File Offset: 0x001DA6C4
	public static void SendLiveCommand(List<long> ids, ulong sender)
	{
		CommandHelper.SendSocialCommand(ids, sender, CommandHelper.SEND_LIVES_COMMAND, string.Empty);
	}

	// Token: 0x06006581 RID: 25985 RVA: 0x001DC4D8 File Offset: 0x001DA6D8
	public static void ForceAttributeInvite(string invitedId)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("invited_user_facebook_id", invitedId);
		CommandHelper.EnqueueAndSend(new DLCommand("force_attribute_invite", attrDic, false, true), false, true, null);
	}

	// Token: 0x06006582 RID: 25986 RVA: 0x001DC510 File Offset: 0x001DA710
	public static void ProgressiveInviteIncrementClaimed()
	{
		CommandHelper.EnqueueAndSend(new DLCommand("invite_reward_increment_claimed", null, false, true), false, true, null);
	}

	// Token: 0x06006583 RID: 25987 RVA: 0x001DC528 File Offset: 0x001DA728
	public static void SetMultiplayerRoomClosed(List<long> to, string room)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("userId", (long)HttpConnectionManager.Instance.UserId);
		attrDic.SetValue("roomId", room);
		AttrList attrList = new AttrList(null);
		for (int i = 0; i < to.Count; i++)
		{
			attrList.Add(new AttrLong(to[i]));
		}
		attrDic.Set("to", attrList);
		Command cmd = new DLCommand("multiplayer_room_closed", attrDic, false, true);
		CommandHelper.EnqueueAndSend(cmd, false, true, null);
	}

	// Token: 0x06006584 RID: 25988 RVA: 0x001DC5B4 File Offset: 0x001DA7B4
	public static void GenerateTestMessages()
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		Command cmd = new DLCommand("send_test_messages", attrDic, false, true);
		CommandHelper.EnqueueAndSend(cmd, false, true, null);
	}

	// Token: 0x06006585 RID: 25989 RVA: 0x001DC5F8 File Offset: 0x001DA7F8
	public static void SendSetUserNameCommand(string name, Action<Error, AttrDic> succCallback, bool force = false)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("name", name);
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		attrDic.SetValue("rename_if_exists", force);
		Command cmd = new DLCommand("set_user_name", attrDic, false, true);
		CommandHelper.EnqueueAndSend(cmd, false, true, succCallback);
	}

	// Token: 0x06006586 RID: 25990 RVA: 0x001DC654 File Offset: 0x001DA854
	public static void RefreshMultiplayerFriends(ulong sender, string accessToken)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("user_id", (long)sender);
		attrDic.SetValue("access_token", accessToken);
		Command cmd = new DLCommand("facebook_friends", attrDic, false, true);
		CommandHelper.Enqueue(cmd, null);
	}

	// Token: 0x06006587 RID: 25991 RVA: 0x001DC698 File Offset: 0x001DA898
	public static void SendTournamentFinished(ulong sender, bool join, bool send, int dragonId, int skinId, int level, Action<Error, AttrDic> okCallback, Action errorCallback)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("user_id", (long)sender);
		attrDic.SetValue("join", join);
		attrDic.SetValue("dragon", dragonId);
		attrDic.SetValue("skin", skinId);
		attrDic.SetValue("level", level);
		Command cmd = new DLCommand("sync_tournament", attrDic, false, true);
		if (!send)
		{
			CommandHelper.Enqueue(cmd, okCallback);
		}
		else
		{
			CommandHelper.EnqueueAndSend(cmd, true, true, okCallback);
		}
	}

	// Token: 0x06006588 RID: 25992 RVA: 0x001DC71C File Offset: 0x001DA91C
	public static void ProcessingBackendMessageCommand(ulong receiver, string request, bool accepted)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("is_accepted", accepted);
		AttrDic attrDic2 = new AttrDic(null);
		attrDic2.SetValue("receiverId", (long)receiver);
		attrDic2.SetValue("requestId", request);
		attrDic2.Set("parameters", attrDic);
		Command cmd = new DLCommand("client_process_request", attrDic2, false, true);
		CommandHelper.Enqueue(cmd, null);
	}

	// Token: 0x06006589 RID: 25993 RVA: 0x001DC780 File Offset: 0x001DA980
	public static void ProcessingDailyRewardCommand(string uuid)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("reward_uuid", uuid);
		Command cmd = new DLCommand("process_daily_reward", attrDic, false, true);
		CommandHelper.Enqueue(cmd, null);
	}

	// Token: 0x0600658A RID: 25994 RVA: 0x001DC7B8 File Offset: 0x001DA9B8
	public static void UpdateMPGoalMessageCommand(string goalId, int progression)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		attrDic.SetValue("goal_id", goalId);
		attrDic.SetValue("progression", progression);
		Command cmd = new DLCommand("update_goal", attrDic, false, true);
		CommandHelper.Enqueue(cmd, null);
	}

	// Token: 0x0600658B RID: 25995 RVA: 0x001DC814 File Offset: 0x001DAA14
	public static void FinishMPGoalMessageCommand(string goalId)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		attrDic.SetValue("goal_id", goalId);
		Command cmd = new DLCommand("finish_goal", attrDic, false, true);
		CommandHelper.Enqueue(cmd, null);
	}

	// Token: 0x0600658C RID: 25996 RVA: 0x001DC860 File Offset: 0x001DAA60
	public static void SendStartRaceCommand()
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		Command cmd = new DLCommand("start_race", attrDic, false, true);
		CommandHelper.Enqueue(cmd, null);
	}

	// Token: 0x0600658D RID: 25997 RVA: 0x001DC8A0 File Offset: 0x001DAAA0
	public static void SendEndRaceCommand(int rankingPosition, int dragonId, int skinId, int level)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		attrDic.SetValue("position", rankingPosition);
		attrDic.SetValue("dragon", dragonId);
		attrDic.SetValue("skin", skinId);
		attrDic.SetValue("level", level);
		Command cmd = new DLCommand("finish_race", attrDic, false, true);
		CommandHelper.Enqueue(cmd, null);
	}

	// Token: 0x0600658E RID: 25998 RVA: 0x001DC914 File Offset: 0x001DAB14
	public static void ChangeTournamentCategoryCommand(string category, int dragonId, int skinId, int level)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("category", category);
		attrDic.SetValue("dragon", dragonId);
		attrDic.SetValue("skin", skinId);
		attrDic.SetValue("level", level);
		Command cmd = new DLCommand("change_racer_category", attrDic, false, true);
		CommandHelper.Enqueue(cmd, null);
	}

	// Token: 0x0600658F RID: 25999 RVA: 0x001DC974 File Offset: 0x001DAB74
	public static void ForceCommandError(int errorId)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("response_code", errorId);
		Command cmd = new DLCommand("trigger_custom_response", attrDic, false, true);
		CommandHelper.Enqueue(cmd, null);
	}

	// Token: 0x06006590 RID: 26000 RVA: 0x001DC9AC File Offset: 0x001DABAC
	public static void UpdateCampaignLeaderboard(int node, int score)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		attrDic.SetValue("node", node);
		attrDic.SetValue("score", score);
		Command cmd = new DLCommand("update_campaign_leaderboard", attrDic, false, true);
		CommandHelper.Enqueue(cmd, null);
	}

	// Token: 0x06006591 RID: 26001 RVA: 0x001DCA08 File Offset: 0x001DAC08
	public static void UpdateFastTrackLeaderboard(int score)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		attrDic.SetValue("score", score);
		Command cmd = new DLCommand("update_fast_track_leaderboard", attrDic, false, true);
		CommandHelper.Enqueue(cmd, null);
	}

	// Token: 0x06006592 RID: 26002 RVA: 0x001DCA54 File Offset: 0x001DAC54
	public static void SendProgressiveInviteCommand(List<string> friendIds)
	{
		AttrList attrList = new AttrList(null);
		for (int i = 0; i < friendIds.Count; i++)
		{
			attrList.AddValue(friendIds[i]);
		}
		AttrDic attrDic = new AttrDic(null);
		attrDic.Set("facebook_ids", attrList);
		CommandHelper.Enqueue(new DLCommand("invite_facebook_friends", attrDic, false, true), null);
	}

	// Token: 0x06006593 RID: 26003 RVA: 0x001DCAB4 File Offset: 0x001DACB4
	private static void Enqueue(Command cmd, Action<Error, AttrDic> callback = null)
	{
		ServiceLocator.Instance.CommandQueue.Add(cmd, callback);
	}

	// Token: 0x06006594 RID: 26004 RVA: 0x001DCAC8 File Offset: 0x001DACC8
	private static void EnqueueAndSend(Command cmd, bool flush, bool send, Action<Error, AttrDic> callback = null)
	{
		CommandHelper.Enqueue(cmd, callback);
		if (flush)
		{
			CommandHelper.Flush();
		}
		if (send)
		{
			CommandHelper.Send();
		}
	}

	// Token: 0x06006595 RID: 26005 RVA: 0x001DCAE8 File Offset: 0x001DACE8
	public static void Flush()
	{
		ServiceLocator.Instance.CommandQueue.Flush(null);
	}

	// Token: 0x06006596 RID: 26006 RVA: 0x001DCAFC File Offset: 0x001DACFC
	public static void Send()
	{
		ServiceLocator.Instance.CommandQueue.Send(null);
	}

	// Token: 0x06006597 RID: 26007 RVA: 0x001DCB10 File Offset: 0x001DAD10
	private static void LogError(object message)
	{
	}

	// Token: 0x040056F5 RID: 22261
	public const string RemoveFriendCommandId = "remove_friendship";

	// Token: 0x040056F6 RID: 22262
	public const string RemoveFriendCommandAttrIDFromKey = "userIdFrom";

	// Token: 0x040056F7 RID: 22263
	public const string RemoveFriendCommandAttrIDToKey = "userIdTo";

	// Token: 0x040056F8 RID: 22264
	public const string SocialCommandId = "client_add_request";

	// Token: 0x040056F9 RID: 22265
	public const string SocialCommandAttrToKey = "to";

	// Token: 0x040056FA RID: 22266
	public const string SocialCommandAttrTypeKey = "type";

	// Token: 0x040056FB RID: 22267
	public const string SocialCommandAttrSenderId = "senderId";

	// Token: 0x040056FC RID: 22268
	public const string SocialCommandAttrParameters = "parameters";

	// Token: 0x040056FD RID: 22269
	public const string SocialCommandAttrInfo = "info";

	// Token: 0x040056FE RID: 22270
	private const string ForceAttributeInviteCommandId = "force_attribute_invite";

	// Token: 0x040056FF RID: 22271
	private const string ProgressiveInviteIncrementClaimedCommandName = "invite_reward_increment_claimed";

	// Token: 0x04005700 RID: 22272
	public const string MPRoomClosedCommandId = "multiplayer_room_closed";

	// Token: 0x04005701 RID: 22273
	public const string MPRoomClosedCommandAttrIDFromKey = "userId";

	// Token: 0x04005702 RID: 22274
	public const string MPRoomClosedCommandAttrIDToKey = "to";

	// Token: 0x04005703 RID: 22275
	public const string MPRoomClosedCommandAttrNameRoom = "roomId";

	// Token: 0x04005704 RID: 22276
	public const string GenerateTestMessagesId = "send_test_messages";

	// Token: 0x04005705 RID: 22277
	public const string GenerateTestMessagesUserIDKey = "user_id";

	// Token: 0x04005706 RID: 22278
	public const string ChangeUsernameCommandId = "set_user_name";

	// Token: 0x04005707 RID: 22279
	public const string ChangeUsernameCommandAttrUserIDKey = "user_id";

	// Token: 0x04005708 RID: 22280
	public const string ChangeUsernameCommandAttrNameKey = "name";

	// Token: 0x04005709 RID: 22281
	public const string ChangeUsernameCommandAttrRenameKey = "rename_if_exists";

	// Token: 0x0400570A RID: 22282
	public const string RefreshFriendsCommandId = "facebook_friends";

	// Token: 0x0400570B RID: 22283
	public const string RefreshFriendsCommandAttrSenderId = "user_id";

	// Token: 0x0400570C RID: 22284
	public const string RefreshFriendsCommandAttrAccessToken = "access_token";

	// Token: 0x0400570D RID: 22285
	public const string TournamentFinishedCommandId = "sync_tournament";

	// Token: 0x0400570E RID: 22286
	public const string TournamentFinishedCommandAttrUserId = "user_id";

	// Token: 0x0400570F RID: 22287
	public const string TournamentFinishedCommandAttrJoin = "join";

	// Token: 0x04005710 RID: 22288
	public const string TournamentFinishedCommandAttrDragon = "dragon";

	// Token: 0x04005711 RID: 22289
	public const string TournamentFinishedCommandAttrSkin = "skin";

	// Token: 0x04005712 RID: 22290
	public const string TournamentFinishedCommandAttrLevel = "level";

	// Token: 0x04005713 RID: 22291
	public const string ClientProcessCommandId = "client_process_request";

	// Token: 0x04005714 RID: 22292
	public const string ClientProcessCommandAttrReceiverId = "receiverId";

	// Token: 0x04005715 RID: 22293
	public const string ClientProcessCommandAttrRequestId = "requestId";

	// Token: 0x04005716 RID: 22294
	public const string ClientProcessCommandAttrParameters = "parameters";

	// Token: 0x04005717 RID: 22295
	public const string ClientProcessCommandAttrIsAccepted = "is_accepted";

	// Token: 0x04005718 RID: 22296
	public const string ProcessDailyReward = "process_daily_reward";

	// Token: 0x04005719 RID: 22297
	public const string RewardUUID = "reward_uuid";

	// Token: 0x0400571A RID: 22298
	public const string UpdateGoalCommandId = "update_goal";

	// Token: 0x0400571B RID: 22299
	public const string UpdateGoalCommandAttrUserId = "user_id";

	// Token: 0x0400571C RID: 22300
	public const string UpdateGoalCommandAttrGoalId = "goal_id";

	// Token: 0x0400571D RID: 22301
	public const string UpdateGoalCommandAttrAmount = "progression";

	// Token: 0x0400571E RID: 22302
	public const string FinishGoalCommandId = "finish_goal";

	// Token: 0x0400571F RID: 22303
	public const string FinishGoalCommandAttrUserId = "user_id";

	// Token: 0x04005720 RID: 22304
	public const string FinishGoalCommandAttrGoalId = "goal_id";

	// Token: 0x04005721 RID: 22305
	public const string StartRaceCommandId = "start_race";

	// Token: 0x04005722 RID: 22306
	public const string StartRaceCommandAttrUserIdKey = "user_id";

	// Token: 0x04005723 RID: 22307
	public const string EndRaceCommandId = "finish_race";

	// Token: 0x04005724 RID: 22308
	public const string EndRaceCommandAttrUserIdKey = "user_id";

	// Token: 0x04005725 RID: 22309
	public const string EndRaceCommandAttrRankingKey = "position";

	// Token: 0x04005726 RID: 22310
	public const string EndRaceCommandAttrDragonKey = "dragon";

	// Token: 0x04005727 RID: 22311
	public const string EndRaceCommandAttrSkinKey = "skin";

	// Token: 0x04005728 RID: 22312
	public const string EndRaceCommandAttrLevelKey = "level";

	// Token: 0x04005729 RID: 22313
	private const string ChangeCategoryCommandId = "change_racer_category";

	// Token: 0x0400572A RID: 22314
	private const string ChangeCategoryCommandAttrCategoryKey = "category";

	// Token: 0x0400572B RID: 22315
	private const string ChangeCategoryCommandAttrDragonKey = "dragon";

	// Token: 0x0400572C RID: 22316
	private const string ChangeCategoryCommandAttrSkinKey = "skin";

	// Token: 0x0400572D RID: 22317
	private const string ChangeCategoryCommandAttrLevelKey = "level";

	// Token: 0x0400572E RID: 22318
	private const string CommandErrorCommandId = "trigger_custom_response";

	// Token: 0x0400572F RID: 22319
	private const string CommandErrorAttrErrorId = "response_code";

	// Token: 0x04005730 RID: 22320
	private const string CommandUpdateCampaignLBId = "update_campaign_leaderboard";

	// Token: 0x04005731 RID: 22321
	private const string CommandUpdateCampaignLBUserId = "user_id";

	// Token: 0x04005732 RID: 22322
	private const string CommandUpdateCampaignLBNode = "node";

	// Token: 0x04005733 RID: 22323
	private const string CommandUpdateCampaignLBScore = "score";

	// Token: 0x04005734 RID: 22324
	private const string CommandUpdateFastTrackLBId = "update_fast_track_leaderboard";

	// Token: 0x04005735 RID: 22325
	private const string CommandUpdateFastTrackLBUserId = "user_id";

	// Token: 0x04005736 RID: 22326
	private const string CommandUpdateFastTrackLBScore = "score";

	// Token: 0x04005737 RID: 22327
	private const string SendProgressiveInviteCommandFacebookIds = "facebook_ids";

	// Token: 0x04005738 RID: 22328
	private const string SendProgressiveInviteCommandName = "invite_facebook_friends";

	// Token: 0x04005739 RID: 22329
	private static List<string> SentInboxMessages = new List<string>();

	// Token: 0x0400573A RID: 22330
	public static string ASK_LIVES_COMMAND = "ask_for_life";

	// Token: 0x0400573B RID: 22331
	public static string SEND_LIVES_COMMAND = "send_life";

	// Token: 0x0400573C RID: 22332
	public static string FRIEND_REQUEST_COMMAND = "online_friend_request";

	// Token: 0x0400573D RID: 22333
	public static string ASK_JOIN_ROOM = "multiplayer";
}
