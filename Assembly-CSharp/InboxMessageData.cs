using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

// Token: 0x02000B34 RID: 2868
public class InboxMessageData
{
	// Token: 0x17000A0C RID: 2572
	// (get) Token: 0x060055DE RID: 21982 RVA: 0x0018644C File Offset: 0x0018464C
	public List<MessageElement> Messages
	{
		get
		{
			return this._messages;
		}
	}

	// Token: 0x17000A0D RID: 2573
	// (get) Token: 0x060055DF RID: 21983 RVA: 0x00186454 File Offset: 0x00184654
	public List<MessageElement> Notifications
	{
		get
		{
			return this._notifications;
		}
	}

	// Token: 0x060055E0 RID: 21984 RVA: 0x0018645C File Offset: 0x0018465C
	public void SetVisualGO(int index, GameObject GO)
	{
		this._messages[index].visualGO = GO;
	}

	// Token: 0x060055E1 RID: 21985 RVA: 0x00186470 File Offset: 0x00184670
	public void RemoveMessage(MessageElement element)
	{
		if (element != null)
		{
			MessageElement messageElement = this._messages.Find((MessageElement x) => x.messageId == element.messageId);
			if (messageElement != null)
			{
				this._messages.Remove(messageElement);
			}
		}
	}

	// Token: 0x060055E2 RID: 21986 RVA: 0x001864C0 File Offset: 0x001846C0
	public void RemoveNotificationMessage(MessageElement element)
	{
		if (element != null)
		{
			MessageElement messageElement = this._notifications.Find((MessageElement x) => x.messageId == element.messageId);
			if (messageElement != null)
			{
				if (messageElement.notificationType == MessageElement.EmergentNotifType.BACKEND)
				{
					messageElement.isNewMessage = false;
				}
				else
				{
					this._notifications.Remove(messageElement);
					if (this._notifications.Count == 0 && InboxMessageCenter.Instance)
					{
						InboxMessageCenter.Instance.ResetTimerNotification();
					}
				}
			}
		}
	}

	// Token: 0x060055E3 RID: 21987 RVA: 0x00186550 File Offset: 0x00184750
	public void ClearAllMessages(bool removeOnlyGO)
	{
		this.EnableAllMessages();
		for (int i = 0; i < this._messages.Count; i++)
		{
			if (this._messages[i].visualGO != null)
			{
				NGUITools.Destroy(this._messages[i].visualGO);
			}
		}
		if (!removeOnlyGO)
		{
			this._messages.Clear();
		}
	}

	// Token: 0x060055E4 RID: 21988 RVA: 0x001865C4 File Offset: 0x001847C4
	public void AdminPanelClearAllMessages(bool removeOnlyGO)
	{
		this.EnableAllMessages();
		for (int i = 0; i < this._messages.Count; i++)
		{
			if (this._messages[i].visualGO != null)
			{
				NGUITools.Destroy(this._messages[i].visualGO);
				if (!removeOnlyGO)
				{
					InboxMessage component = this._messages[i].visualGO.GetComponent<InboxMessage>();
					if (component != null)
					{
						component.SetCancelCommand();
					}
				}
			}
		}
		if (!removeOnlyGO)
		{
			this._messages.Clear();
			this._notifications.Clear();
			if (InboxMessageCenter.Instance != null)
			{
				InboxMessageCenter.Instance.UpdateMessagesNumber(false);
			}
		}
	}

	// Token: 0x060055E5 RID: 21989 RVA: 0x0018668C File Offset: 0x0018488C
	private void EnableAllMessages()
	{
		for (int i = 0; i < this._messages.Count; i++)
		{
			if ((this._messages[i].messageType == InboxMessageType.multiplayer || this._messages[i].messageType == InboxMessageType.online_friend_request) && !UserState.Instance.MultiplayerIsUnlocked())
			{
				this._messages[i].isNewMessage = false;
			}
			else
			{
				this._messages[i].isNewMessage = true;
			}
		}
	}

	// Token: 0x060055E6 RID: 21990 RVA: 0x0018671C File Offset: 0x0018491C
	public int TotalMessages()
	{
		return (!HttpConnectionManager.Instance.FacebookIsConnected()) ? this.TotalMessagesNotFacebook() : this.TotalMessagesFacebook();
	}

	// Token: 0x060055E7 RID: 21991 RVA: 0x0018674C File Offset: 0x0018494C
	public bool ExistAskLiveMessage()
	{
		return this.ExistMessage(InboxMessageType.ask_for_life);
	}

	// Token: 0x060055E8 RID: 21992 RVA: 0x00186758 File Offset: 0x00184958
	public bool ExistSendLiveMessage()
	{
		return this.ExistMessage(InboxMessageType.send_life);
	}

	// Token: 0x060055E9 RID: 21993 RVA: 0x00186764 File Offset: 0x00184964
	public bool ExistPetitionFriendMultiplayerMessage()
	{
		return this.ExistMessage(InboxMessageType.online_friend_request);
	}

	// Token: 0x060055EA RID: 21994 RVA: 0x00186770 File Offset: 0x00184970
	private bool ExistMessage(InboxMessageType inboxMessageType)
	{
		for (int i = 0; i < this._messages.Count; i++)
		{
			if (this._messages[i].messageType == inboxMessageType && UserState.Instance.getFriendSocialId(this._messages[i].senderId.ToString()) != null)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060055EB RID: 21995 RVA: 0x001867D8 File Offset: 0x001849D8
	public int TotalMessagesFacebook()
	{
		List<MessageElement> list = this._messages.FindAll((MessageElement x) => x.HasCorrectFriends || x.IsFacebookDependant);
		return list.Count;
	}

	// Token: 0x060055EC RID: 21996 RVA: 0x00186814 File Offset: 0x00184A14
	public int TotalMessagesNotFacebook()
	{
		List<MessageElement> list = this._messages.FindAll((MessageElement x) => !x.IsFacebookDependant);
		return list.Count;
	}

	// Token: 0x060055ED RID: 21997 RVA: 0x00186850 File Offset: 0x00184A50
	public MessageElement GetNotShownNotification()
	{
		return this._notifications.Find((MessageElement x) => x.isNewMessage);
	}

	// Token: 0x060055EE RID: 21998 RVA: 0x00186888 File Offset: 0x00184A88
	private void MarkAllMessagesToRemove()
	{
		for (int i = 0; i < this._messages.Count; i++)
		{
			this._messages[i].canBeRemoved = true;
		}
	}

	// Token: 0x060055EF RID: 21999 RVA: 0x001868C4 File Offset: 0x00184AC4
	private List<MessageElement> ParseListValues(AttrList attList)
	{
		Dictionary<string, MessageElement> dictionary = new Dictionary<string, MessageElement>();
		foreach (Attr attr in attList)
		{
			AttrDic asDic = attr.AsDic;
			MessageElement messageElement = this.parseElementData(asDic);
			if (messageElement != null)
			{
				dictionary.Add(messageElement.messageId, messageElement);
			}
		}
		List<string> list = CommandHelper.CheckIfMessagePreparedToSend(new List<string>(dictionary.Keys));
		for (int i = 0; i < list.Count; i++)
		{
			dictionary.Remove(list[i]);
		}
		List<MessageElement> list2 = new List<MessageElement>(dictionary.Values);
		for (int j = 0; j < list2.Count; j++)
		{
			if (list2[j].IsEmergentNotification && !this.ContainsNotification(list2[j]) && !this.IsRepeatedType(InboxMessageType.offer_wall))
			{
				this.AddNotification(new MessageElement(list2[j]));
			}
		}
		return list2;
	}

	// Token: 0x060055F0 RID: 22000 RVA: 0x001869C4 File Offset: 0x00184BC4
	private bool ContainsNotification(MessageElement element)
	{
		MessageElement messageElement = this._notifications.Find((MessageElement x) => x.messageId == element.messageId);
		return messageElement != null;
	}

	// Token: 0x060055F1 RID: 22001 RVA: 0x00186A00 File Offset: 0x00184C00
	private bool IsRepeatedType(InboxMessageType type)
	{
		MessageElement messageElement = this._notifications.Find((MessageElement x) => x.messageType == type);
		return messageElement != null;
	}

	// Token: 0x060055F2 RID: 22002 RVA: 0x00186A3C File Offset: 0x00184C3C
	public void AddNotification(MessageElement message)
	{
		this._notifications.Add(message);
		this._notifications.Sort(delegate(MessageElement x, MessageElement y)
		{
			if (x.notificationType != MessageElement.EmergentNotifType.BACKEND)
			{
				return -1;
			}
			if (InboxMessageCenter.Instance && !InboxMessageCenter.Instance.IsInGame)
			{
				return 1;
			}
			return -1;
		});
	}

	// Token: 0x060055F3 RID: 22003 RVA: 0x00186A80 File Offset: 0x00184C80
	public void AddNotificationTournamentGoal(string prefabName, string id)
	{
		MessageElement messageElement = new MessageElement();
		messageElement.visualGO = (Resources.Load(prefabName) as GameObject);
		messageElement.notificationType = MessageElement.EmergentNotifType.TOURNAMENT_GOAL;
		messageElement.messageId = id;
		GameData.Instance.GetMessageData().AddNotification(messageElement);
	}

	// Token: 0x060055F4 RID: 22004 RVA: 0x00186AC4 File Offset: 0x00184CC4
	private MessageElement parseElementData(AttrDic dic)
	{
		string messageId = dic.Get("id").AsValue.ToString();
		MessageElement messageElement = this._messages.Find((MessageElement x) => x.messageId == messageId);
		if (messageElement != null)
		{
			messageElement.canBeRemoved = false;
			return null;
		}
		MessageElement messageElement2 = new MessageElement();
		messageElement2.messageId = messageId;
		messageElement2.messageType = (InboxMessageType)((int)Enum.Parse(typeof(InboxMessageType), dic.Get("type").AsValue.ToString()));
		messageElement2.senderId = (ulong)dic.Get("sender").AsDic.Get("id").AsValue.ToLong();
		messageElement2.senderName = dic.Get("sender").AsDic.Get("name").AsValue.ToString();
		messageElement2.receiverId = (ulong)dic.Get("receiver").AsDic.Get("id").AsValue.ToLong();
		messageElement2.receiverName = dic.Get("receiver").AsDic.Get("name").AsValue.ToString();
		if (messageElement2.IsNewsMessage)
		{
			AttrList asList = dic.Get("parameters").AsList;
			if (asList.Count > 0)
			{
				AttrDic asDic = asList[0].AsDic;
				messageElement2.newsSubject = asDic.Get("subject").AsValue.ToString();
				messageElement2.newsBody = asDic.Get("body").AsValue.ToString();
				messageElement2.newsSubjectExt = asDic.Get("subject_ext").AsValue.ToString();
				messageElement2.newsBodyExt = asDic.Get("body_ext").AsValue.ToString();
				AttrDic asDic2 = asDic.Get("reward").AsDic;
				if (asDic2.Keys.Count > 0)
				{
					ResourceData resourceData = new ResourceData(asDic2);
					if (resourceData != null)
					{
						messageElement2.resource = resourceData;
					}
				}
			}
		}
		else if (messageElement2.IsCustomerSupportReward || messageElement2.IsOfferWallReward)
		{
			AttrList asList2 = dic.Get("parameters").AsList;
			if (asList2.Count > 0)
			{
				AttrDic asDic3 = asList2[0].AsDic;
				if (asDic3.Keys.Count > 0)
				{
					ResourceData resourceData2 = new ResourceData(asDic3);
					if (resourceData2 != null)
					{
						messageElement2.resource = resourceData2;
					}
				}
				AttrDic asDic4 = asList2[1].AsDic;
				if (asDic4.Keys.Count > 1)
				{
					messageElement2.newsSubject = asDic4.Get("subject").AsValue.ToString();
					messageElement2.newsBody = asDic4.Get("body").AsValue.ToString();
				}
			}
		}
		else if (messageElement2.IsTournamentMessage)
		{
			AttrList asList3 = dic.Get("parameters").AsList;
			if (asList3.Count > 0)
			{
				AttrDic asDic5 = asList3[0].AsDic;
				if (asDic5.ContainsKey("goal_id"))
				{
					messageElement2.goalRewardId = asDic5.Get("goal_id").AsValue.ToString();
				}
				if (asDic5.ContainsKey("position"))
				{
					messageElement2.position = asDic5.Get("position").AsValue.ToInt();
				}
				if (asDic5.ContainsKey("points"))
				{
					messageElement2.points = asDic5.Get("points").AsValue.ToInt();
				}
				if (asDic5.ContainsKey("category"))
				{
					messageElement2.category = (MPCategory)((int)Enum.Parse(typeof(MPCategory), asDic5.Get("category").AsValue.ToString(), true));
				}
				AttrDic asDic6 = asDic5.Get("reward").AsDic;
				if (asDic6.Keys.Count > 0)
				{
					ResourceData resourceData3 = new ResourceData(asDic6);
					if (resourceData3 != null)
					{
						messageElement2.resource = resourceData3;
					}
				}
			}
		}
		else if (messageElement2.messageType == InboxMessageType.multiplayer && dic.ContainsKey("parameters"))
		{
			AttrList asList4 = dic.Get("parameters").AsList;
			if (asList4.Count > 0)
			{
				messageElement2.nameRoom = asList4[0].AsDic.Get("info").AsValue.ToString();
			}
		}
		messageElement2.canBeRemoved = false;
		return messageElement2;
	}

	// Token: 0x060055F5 RID: 22005 RVA: 0x00186F64 File Offset: 0x00185164
	public void LoadInboxMessageData(string text)
	{
		this.LoadInboxMessageData(new JsonAttrParser().ParseString(text).AsList);
	}

	// Token: 0x060055F6 RID: 22006 RVA: 0x00186F7C File Offset: 0x0018517C
	public void LoadInboxMessageData(AttrList attList)
	{
		this.MarkAllMessagesToRemove();
		this._messages.AddRange(this.ParseListValues(attList));
		this.hasChangedMessages = false;
		int num = this.messageNumber;
		this.messageNumber = this.TotalMessages();
		this.hasChangedMessages |= (num != this.messageNumber);
	}

	// Token: 0x04004669 RID: 18025
	public bool hasChangedMessages;

	// Token: 0x0400466A RID: 18026
	private List<MessageElement> _messages = new List<MessageElement>();

	// Token: 0x0400466B RID: 18027
	private List<MessageElement> _notifications = new List<MessageElement>();

	// Token: 0x0400466C RID: 18028
	private int messageNumber;
}
