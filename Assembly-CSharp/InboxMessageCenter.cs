using System;
using SocialPoint.Login;
using UnityEngine;

// Token: 0x02000CF5 RID: 3317
public class InboxMessageCenter : MonoBehaviour
{
	// Token: 0x17000B41 RID: 2881
	// (get) Token: 0x06006237 RID: 25143 RVA: 0x001CAD10 File Offset: 0x001C8F10
	// (set) Token: 0x06006238 RID: 25144 RVA: 0x001CAD18 File Offset: 0x001C8F18
	public InboxMessageSystemNews NewsMessage
	{
		get
		{
			return this._newsMessage;
		}
		set
		{
			this._newsMessage = value;
		}
	}

	// Token: 0x17000B42 RID: 2882
	// (get) Token: 0x06006239 RID: 25145 RVA: 0x001CAD24 File Offset: 0x001C8F24
	// (set) Token: 0x0600623A RID: 25146 RVA: 0x001CAD2C File Offset: 0x001C8F2C
	public bool CanShowNotifications
	{
		get
		{
			return this._canShowNotifications;
		}
		set
		{
			this._canShowNotifications = value;
		}
	}

	// Token: 0x17000B43 RID: 2883
	// (get) Token: 0x0600623B RID: 25147 RVA: 0x001CAD38 File Offset: 0x001C8F38
	public static InboxMessageCenter Instance
	{
		get
		{
			if (InboxMessageCenter.instance == null)
			{
				InboxMessageCenter.instance = UnityEngine.Object.FindObjectOfType<InboxMessageCenter>();
			}
			return InboxMessageCenter.instance;
		}
	}

	// Token: 0x0600623C RID: 25148 RVA: 0x001CAD5C File Offset: 0x001C8F5C
	private void Awake()
	{
		if (HttpConnectionManager.Instance != null && HttpConnectionManager.Instance.LinkFacebook != null)
		{
			HttpConnectionManager.Instance.LinkFacebook.AddStateChangeDelegate(new StateChangeDelegate(this.OnFacebookChanged));
		}
	}

	// Token: 0x0600623D RID: 25149 RVA: 0x001CADA0 File Offset: 0x001C8FA0
	private void OnDisable()
	{
		if (EmergentNotificationsController.IsValid)
		{
			EmergentNotificationsController.Instance.ForceRemoveVisualGO();
		}
		if (UIController.Instance != null && UIController.Instance.notificationObject != null)
		{
			UIController.Instance.notificationObject.SetActive(false);
		}
	}

	// Token: 0x0600623E RID: 25150 RVA: 0x001CADF8 File Offset: 0x001C8FF8
	public void ForceGetMessagesFromServer()
	{
		this._actualTimeMessage = this._timeToGetMessages;
	}

	// Token: 0x0600623F RID: 25151 RVA: 0x001CAE08 File Offset: 0x001C9008
	public void ForceShowNewEmergentNotifications()
	{
		this._actualTimeNotifMessage = this._timeToGetNotificationMessages;
	}

	// Token: 0x06006240 RID: 25152 RVA: 0x001CAE18 File Offset: 0x001C9018
	private void OnFacebookChanged(LinkState state)
	{
		this.ForceGetMessagesFromServer();
	}

	// Token: 0x06006241 RID: 25153 RVA: 0x001CAE20 File Offset: 0x001C9020
	private void Start()
	{
		this._timeToGetNotificationMessages = 0f;
	}

	// Token: 0x06006242 RID: 25154 RVA: 0x001CAE30 File Offset: 0x001C9030
	public void SetMessagesTime()
	{
		string key = (!UserState.Instance.MultiplayerIsUnlocked()) ? "message_center" : "message_center_mp";
		this._timeToGetMessages = Mathf.Max(GameData.Instance.GetGlobalBackendByKey(key, "0").AsFloat, 60f);
		this.ForceGetMessagesFromServer();
	}

	// Token: 0x06006243 RID: 25155 RVA: 0x001CAE88 File Offset: 0x001C9088
	private void OnEnable()
	{
		this._newsMessage = null;
		this.SetMessagesTime();
		if (UIController.Instance != null && UIController.Instance.notificationObject != null)
		{
			UIController.Instance.notificationObject.SetActive(true);
		}
	}

	// Token: 0x06006244 RID: 25156 RVA: 0x001CAED8 File Offset: 0x001C90D8
	public void RemoveMessagesAfterUpdate()
	{
		if (this.PopUpEffectInboxMessageCenter != null)
		{
			for (int i = 0; i < GameData.Instance.GetMessageData().Messages.Count; i++)
			{
				if (GameData.Instance.GetMessageData().Messages[i] != null && !GameData.Instance.GetMessageData().Messages[i].isBeingRemoved && GameData.Instance.GetMessageData().Messages[i].canBeRemoved)
				{
					this.RemoveMessageFromMessageCenterPopup(GameData.Instance.GetMessageData().Messages[i], null);
				}
			}
		}
		else
		{
			for (int j = 0; j < GameData.Instance.GetMessageData().Messages.Count; j++)
			{
				if (GameData.Instance.GetMessageData().Messages[j] != null && GameData.Instance.GetMessageData().Messages[j].canBeRemoved && !GameData.Instance.GetMessageData().Messages[j].isBeingRemoved)
				{
					GameData.Instance.GetMessageData().RemoveMessage(GameData.Instance.GetMessageData().Messages[j]);
				}
			}
		}
	}

	// Token: 0x06006245 RID: 25157 RVA: 0x001CB038 File Offset: 0x001C9238
	public void ShowActiveMessages()
	{
		if (this.PopUpEffectInboxMessageCenter != null)
		{
			for (int i = 0; i < GameData.Instance.GetMessageData().Messages.Count; i++)
			{
				if (HttpConnectionManager.Instance.FacebookIsConnected() && GameData.Instance.GetMessageData().Messages[i].HasCorrectFriends)
				{
					this.ShowMessage(i);
				}
				else if (!GameData.Instance.GetMessageData().Messages[i].IsFacebookDependant)
				{
					this.ShowMessage(i);
				}
			}
		}
	}

	// Token: 0x06006246 RID: 25158 RVA: 0x001CB0DC File Offset: 0x001C92DC
	private void ShowMessage(int index)
	{
		if (GameData.Instance.GetMessageData().Messages[index].isNewMessage)
		{
			GameObject prefab = this.GetPrefab(GameData.Instance.GetMessageData().Messages[index].messageType);
			this.AddMessageToMessageCenterPopup(GameData.Instance.GetMessageData().Messages[index], prefab);
			GameData.Instance.GetMessageData().Messages[index].isNewMessage = false;
		}
	}

	// Token: 0x06006247 RID: 25159 RVA: 0x001CB160 File Offset: 0x001C9360
	private bool MustShowEmergentNotification()
	{
		return this.UseEmergentNotifications && GameData.Instance.GetMessageData().Notifications.Count > 0 && GameData.Instance.GetMessageData().GetNotShownNotification() != null && GameData.Instance.GetMessageData().Notifications[0].notificationType == MessageElement.EmergentNotifType.BACKEND && NodemapScenesController.Instance != null && NodemapScenesController.currentScreen == TYPE_UI_SCREEN.LOBBY && !UIController.Instance.IsTopViewController(POPUP_TYPE.DAILY_BONUS);
	}

	// Token: 0x06006248 RID: 25160 RVA: 0x001CB1F4 File Offset: 0x001C93F4
	public void ShowEmergentNotification()
	{
		if (this._canShowNotifications && !this.IsInGame && !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL) && this.MustShowEmergentNotification())
		{
			MessageElement notShownNotification = GameData.Instance.GetMessageData().GetNotShownNotification();
			if (notShownNotification != null)
			{
				this._timeToGetNotificationMessages = InboxMessageCenter.kTimeNotification;
				this._actualTimeNotifMessage = 0f;
				GameObject prefab;
				if (notShownNotification.notificationType == MessageElement.EmergentNotifType.BACKEND)
				{
					prefab = this.GetNotificationPrefab(notShownNotification.messageType);
				}
				else
				{
					prefab = notShownNotification.visualGO;
				}
				this.AddEmergentNotification(notShownNotification, prefab);
				notShownNotification.isNewMessage = false;
			}
		}
	}

	// Token: 0x06006249 RID: 25161 RVA: 0x001CB294 File Offset: 0x001C9494
	private GameObject GetPrefab(InboxMessageType messageType)
	{
		GameObject result = null;
		switch (messageType)
		{
		case InboxMessageType.news:
			result = (Resources.Load("InboxMessageSystemNews") as GameObject);
			break;
		case InboxMessageType.ask_for_life:
			result = (Resources.Load("InboxMessageLifeHelpRequest") as GameObject);
			break;
		case InboxMessageType.send_life:
			result = (Resources.Load("InboxMessageLifeReceived") as GameObject);
			break;
		case InboxMessageType.ENERGY_RECEIVED:
			result = (Resources.Load("InboxMessageLifeReceived") as GameObject);
			break;
		case InboxMessageType.online_friend_request:
			result = (Resources.Load("InboxMessageOnlineFriendRequest") as GameObject);
			break;
		case InboxMessageType.multiplayer:
			result = (Resources.Load("InboxMessageJoinMultiplayerRequest") as GameObject);
			break;
		case InboxMessageType.upgrade_reward:
		case InboxMessageType.add_resource:
			result = (Resources.Load("InboxMessageSystemNewsReward") as GameObject);
			break;
		case InboxMessageType.tournament_finished:
			result = (Resources.Load("InboxMessageTournamentEnd") as GameObject);
			break;
		case InboxMessageType.tournament_finished_reward:
			result = (Resources.Load("InboxMessageTournamentEndReward") as GameObject);
			break;
		case InboxMessageType.tournament_promotion:
			result = (Resources.Load("InboxMessageTournamentPromotion") as GameObject);
			break;
		case InboxMessageType.tournament_demotion:
			result = (Resources.Load("InboxMessageTournamentDemotion") as GameObject);
			break;
		case InboxMessageType.tournament_goal_completed:
			result = (Resources.Load("InboxMessageTournamentReward") as GameObject);
			break;
		case InboxMessageType.offer_wall:
			result = (Resources.Load("InboxMessageOfferWallReward") as GameObject);
			break;
		case InboxMessageType.invite_friend_reward:
			result = (Resources.Load("InboxMessageProgressiveInviteClaim") as GameObject);
			break;
		}
		return result;
	}

	// Token: 0x0600624A RID: 25162 RVA: 0x001CB414 File Offset: 0x001C9614
	private GameObject GetNotificationPrefab(InboxMessageType messageType)
	{
		GameObject result = null;
		if (messageType != InboxMessageType.multiplayer)
		{
			if (messageType == InboxMessageType.offer_wall)
			{
				result = (Resources.Load("NotificationOfferWall") as GameObject);
			}
		}
		else
		{
			result = (Resources.Load("NotificationJoinMultiplayer") as GameObject);
		}
		return result;
	}

	// Token: 0x0600624B RID: 25163 RVA: 0x001CB464 File Offset: 0x001C9664
	public void RemoveNewsMessage()
	{
		this._newsMessage.SetAcceptCommand();
		this.RemoveMessageFromMessageCenterPopup(this._newsMessage.element, null);
		this._newsMessage = null;
	}

	// Token: 0x0600624C RID: 25164 RVA: 0x001CB498 File Offset: 0x001C9698
	public void UpdateMessagesNumber(bool isAdding)
	{
		this.UpdateMessagesInPopUp(isAdding);
		this.UpdateMessagesInScreen(isAdding);
	}

	// Token: 0x0600624D RID: 25165 RVA: 0x001CB4A8 File Offset: 0x001C96A8
	private void GetMessagesFromServer()
	{
		this._actualTimeMessage = 0f;
		this.ActivateSpinner(true);
		HttpConnectionManager.Instance.SendInboxMessagesQuery(delegate(string text)
		{
			if (this != null)
			{
				GameData.Instance.GetMessageData().LoadInboxMessageData(text);
				this.RemoveMessagesAfterUpdate();
				this.ShowActiveMessages();
				this.UpdateMessagesNumber(GameData.Instance.GetMessageData().hasChangedMessages);
				this.ActivateSpinner(false);
			}
		});
	}

	// Token: 0x0600624E RID: 25166 RVA: 0x001CB4E0 File Offset: 0x001C96E0
	public void RemoveAllMessages(bool removeOnlyGO)
	{
		GameData.Instance.GetMessageData().ClearAllMessages(removeOnlyGO);
	}

	// Token: 0x0600624F RID: 25167 RVA: 0x001CB4F4 File Offset: 0x001C96F4
	public void JoinMultiplayer(MessageElement element)
	{
		if (NodemapScenesController.Instance != null)
		{
			GameData.Instance.GetMessageData().RemoveMessage(element);
			GameData.Instance.GetMessageData().RemoveNotificationMessage(element);
			EmergentNotificationsController.Instance.RemoveActualNotification();
			UIController.Instance.PopUntil(POPUP_TYPE.BASE);
		}
	}

	// Token: 0x06006250 RID: 25168 RVA: 0x001CB548 File Offset: 0x001C9748
	private void LateUpdate()
	{
		if (!this.IsInGame)
		{
			this._actualTimeMessage += Time.deltaTime;
			if (this._actualTimeMessage > this._timeToGetMessages && NodemapScenesController.Instance)
			{
				this.GetMessagesFromServer();
			}
		}
		this._actualTimeNotifMessage += Time.deltaTime;
		if (this._actualTimeNotifMessage > this._timeToGetNotificationMessages)
		{
			this.ShowEmergentNotification();
		}
	}

	// Token: 0x06006251 RID: 25169 RVA: 0x001CB5C4 File Offset: 0x001C97C4
	public void ResetTimerNotification()
	{
		this._actualTimeMessage = 0f;
		this._timeToGetNotificationMessages = 0f;
	}

	// Token: 0x06006252 RID: 25170 RVA: 0x001CB5DC File Offset: 0x001C97DC
	private void ActivateSpinner(bool activate)
	{
		if (this.PopUpEffectInboxMessageCenter != null)
		{
			this.PopUpEffectInboxMessageCenter.ActivateSpinner(activate);
		}
	}

	// Token: 0x06006253 RID: 25171 RVA: 0x001CB5FC File Offset: 0x001C97FC
	private void AddEmergentNotification(MessageElement element, GameObject prefab)
	{
		if (EmergentNotificationsController.IsValid)
		{
			EmergentNotificationsController.Instance.ShowEmergentNotification(element, prefab, this.UseEmergentNotifications);
		}
	}

	// Token: 0x06006254 RID: 25172 RVA: 0x001CB61C File Offset: 0x001C981C
	public void RemoveEmergentNotification(MessageElement element, bool useAlpha)
	{
		if (EmergentNotificationsController.IsValid)
		{
			EmergentNotificationsController.Instance.RemoveEmergentNotification(element, useAlpha);
		}
	}

	// Token: 0x06006255 RID: 25173 RVA: 0x001CB634 File Offset: 0x001C9834
	public void RemoveActualEmergentNotification()
	{
		if (EmergentNotificationsController.IsValid)
		{
			EmergentNotificationsController.Instance.RemoveActualNotification();
		}
	}

	// Token: 0x06006256 RID: 25174 RVA: 0x001CB64C File Offset: 0x001C984C
	public void UpdateMessagesInScreen(bool isAdding)
	{
		if (NodemapScenesController.Instance.commonElementsObj != null && NodemapScenesController.Instance.commonElementsObj.gameObject.activeSelf)
		{
			int number = GameData.Instance.GetMessageData().TotalMessages();
			NodemapScenesController.Instance.commonElementsObj.UpdateMessageNumberInSidePanel(number);
		}
	}

	// Token: 0x06006257 RID: 25175 RVA: 0x001CB6A8 File Offset: 0x001C98A8
	public void UpdateMessagesInScreen(int number, bool isAdding)
	{
		if (NodemapScenesController.Instance.commonElementsObj != null && NodemapScenesController.Instance.commonElementsObj.gameObject.activeSelf)
		{
			NodemapScenesController.Instance.commonElementsObj.UpdateMessageNumberInSidePanel(number);
		}
	}

	// Token: 0x06006258 RID: 25176 RVA: 0x001CB6F4 File Offset: 0x001C98F4
	public void UpdateMessagesInPopUp(bool isAdding)
	{
		if (this.PopUpEffectInboxMessageCenter != null)
		{
			this.PopUpEffectInboxMessageCenter.UpdateMessagesNumber(GameData.Instance.GetMessageData().TotalMessages(), isAdding);
		}
	}

	// Token: 0x06006259 RID: 25177 RVA: 0x001CB730 File Offset: 0x001C9930
	private void AddMessageToMessageCenterPopup(MessageElement element, GameObject prefab)
	{
		if (this.PopUpEffectInboxMessageCenter != null)
		{
			this.PopUpEffectInboxMessageCenter.AddMessage(element, prefab);
		}
	}

	// Token: 0x0600625A RID: 25178 RVA: 0x001CB750 File Offset: 0x001C9950
	public void RemoveMessageFromMessageCenterPopup(MessageElement element, PopUpEffectInboxMessageCenter.CloseWithResult closeWithResult)
	{
		if (this.PopUpEffectInboxMessageCenter != null)
		{
			element.isBeingRemoved = true;
			this.PopUpEffectInboxMessageCenter.RemoveMessage(element, closeWithResult);
		}
	}

	// Token: 0x0600625B RID: 25179 RVA: 0x001CB778 File Offset: 0x001C9978
	public void ShowAcceptElementEffect(InboxMessage message)
	{
		if (this.PopUpEffectInboxMessageCenter != null)
		{
			this.PopUpEffectInboxMessageCenter.ShowAcceptElementEffect(message);
		}
	}

	// Token: 0x040053FD RID: 21501
	private static readonly float kTimeNotification = 4f;

	// Token: 0x040053FE RID: 21502
	private static InboxMessageCenter instance;

	// Token: 0x040053FF RID: 21503
	public PopUpEffectInboxMessageCenter PopUpEffectInboxMessageCenter;

	// Token: 0x04005400 RID: 21504
	public bool UseEmergentNotifications = true;

	// Token: 0x04005401 RID: 21505
	public bool IsInGame;

	// Token: 0x04005402 RID: 21506
	private bool _canShowNotifications;

	// Token: 0x04005403 RID: 21507
	private float _actualTimeMessage = 999999f;

	// Token: 0x04005404 RID: 21508
	private float _actualTimeNotifMessage;

	// Token: 0x04005405 RID: 21509
	private InboxMessageSystemNews _newsMessage;

	// Token: 0x04005406 RID: 21510
	private float _timeToGetMessages;

	// Token: 0x04005407 RID: 21511
	private float _timeToGetNotificationMessages;
}
