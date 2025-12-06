using System;
using System.Collections.Generic;
using SocialPoint.AppEvents;
using SocialPoint.Notifications;
using SocialPoint.ServerSync;
using UnityEngine;

// Token: 0x02000C3E RID: 3134
public class DLNotificationManager : NotificationManager
{
	// Token: 0x06005E11 RID: 24081 RVA: 0x001AF3CC File Offset: 0x001AD5CC
	public DLNotificationManager(MonoBehaviour monoBehaviour, IAppEvents appEvent, CommandQueue commandQueue) : base(monoBehaviour, appEvent, commandQueue)
	{
		this.TestNotifications = false;
	}

	// Token: 0x17000B26 RID: 2854
	// (get) Token: 0x06005E12 RID: 24082 RVA: 0x001AF3E8 File Offset: 0x001AD5E8
	// (set) Token: 0x06005E13 RID: 24083 RVA: 0x001AF3F0 File Offset: 0x001AD5F0
	public bool TestNotifications { get; set; }

	// Token: 0x06005E14 RID: 24084 RVA: 0x001AF3FC File Offset: 0x001AD5FC
	protected override void AddGameNotifications()
	{
		if (!GameData.IsValid)
		{
			return;
		}
		if (!UserState.IsValid)
		{
			return;
		}
		if (this.TestNotifications)
		{
			this.SchedulleAllFakeNotifications();
		}
		else
		{
			if (!GameData.Instance.IsInfiniteLivesEnabled())
			{
				this.ScheduleLifeNotifications(GameData.Instance.GetNotifications());
			}
			this.ScheduleNotPlayingNotifications(GameData.Instance.GetNotifications());
			this.ScheduleFreeSoftGachaNotifications(GameData.Instance.GetNotifications());
		}
	}

	// Token: 0x06005E15 RID: 24085 RVA: 0x001AF474 File Offset: 0x001AD674
	public void SchedulleAllFakeNotifications()
	{
		Dictionary<string, NotificationData> notifications = GameData.Instance.GetNotifications();
		foreach (KeyValuePair<string, NotificationData> keyValuePair in notifications)
		{
			this.CreateNotification(ServiceLocator.Instance.LocalizationManager.GetWord(keyValuePair.Value.TitleTextId, null), ServiceLocator.Instance.LocalizationManager.GetWord(keyValuePair.Value.TextId, null), this._testNotificationsTime);
		}
	}

	// Token: 0x06005E16 RID: 24086 RVA: 0x001AF520 File Offset: 0x001AD720
	private void ScheduleLifeNotifications(Dictionary<string, NotificationData> notifications)
	{
		int num = UserState.Instance.MaxLivesToRegenerate - UserState.Instance.Lives;
		if (num > 0)
		{
			NotificationData notificationData = notifications["notif_local_one_life_refill"];
			NotificationData notificationData2 = notifications["notif_local_all_lifes_ready"];
			float nextLifeTimeLeft = UserState.Instance.GetNextLifeTimeLeft();
			float num2 = (float)GameData.Instance.RefillTime();
			if (notificationData.Enabled)
			{
				int num3 = num - 1;
				for (int i = 0; i < num3; i++)
				{
					this.CreateNotification(ServiceLocator.Instance.LocalizationManager.GetWord(notificationData.TitleTextId, null), ServiceLocator.Instance.LocalizationManager.GetWord(notificationData.TextId, null), (long)(nextLifeTimeLeft + num2 * (float)i));
				}
			}
			if (notificationData2.Enabled)
			{
				this.CreateNotification(ServiceLocator.Instance.LocalizationManager.GetWord(notificationData2.TitleTextId, null), ServiceLocator.Instance.LocalizationManager.GetWord(notificationData2.TextId, null), (long)(nextLifeTimeLeft + num2 * (float)(num - 1)));
			}
		}
	}

	// Token: 0x06005E17 RID: 24087 RVA: 0x001AF624 File Offset: 0x001AD824
	private void CreateTimeNotPlayingNotifications(string key, Dictionary<string, NotificationData> notifications)
	{
		NotificationData notificationData = notifications[key];
		if (notificationData.Enabled)
		{
			this.CreateNotification(ServiceLocator.Instance.LocalizationManager.GetWord(notificationData.TitleTextId, null), ServiceLocator.Instance.LocalizationManager.GetWord(notificationData.TextId, null), (long)notificationData.ExtraTime);
		}
	}

	// Token: 0x06005E18 RID: 24088 RVA: 0x001AF680 File Offset: 0x001AD880
	private void ScheduleNotPlayingNotifications(Dictionary<string, NotificationData> notifications)
	{
		this.CreateTimeNotPlayingNotifications("notif_local_appointment_24h", notifications);
		this.CreateTimeNotPlayingNotifications("notif_local_appointment_48h", notifications);
		this.CreateTimeNotPlayingNotifications("notif_local_appointment_72h", notifications);
		this.CreateTimeNotPlayingNotifications("notif_local_appointment_96h", notifications);
		this.CreateTimeNotPlayingNotifications("notif_local_appointment_120h", notifications);
		this.CreateTimeNotPlayingNotifications("notif_local_appointment_144h", notifications);
		this.CreateTimeNotPlayingNotifications("notif_local_appointment_168h", notifications);
		this.CreateGameCenterNotification(notifications);
	}

	// Token: 0x06005E19 RID: 24089 RVA: 0x001AF6E8 File Offset: 0x001AD8E8
	private void CreateGameCenterNotification(Dictionary<string, NotificationData> notifications)
	{
		if (GameData.Instance.GetMessageData().ExistAskLiveMessage())
		{
			this.CreateTimeNotPlayingNotifications("notif_local_ask_live", notifications);
		}
		if (GameData.Instance.GetMessageData().ExistSendLiveMessage())
		{
			this.CreateTimeNotPlayingNotifications("notif_local_social_lifes_in_mail", notifications);
		}
		if (GameData.Instance.GetMessageData().ExistPetitionFriendMultiplayerMessage())
		{
			this.CreateTimeNotPlayingNotifications("notif_local_friend_request", notifications);
		}
	}

	// Token: 0x06005E1A RID: 24090 RVA: 0x001AF758 File Offset: 0x001AD958
	private void ScheduleFreeSoftGachaNotifications(Dictionary<string, NotificationData> notifications)
	{
		if (!UserState.Instance.FreeGachaAvailable)
		{
			NotificationData notificationData = notifications["notif_local_soft_gacha_free_ready"];
			if (notificationData.Enabled)
			{
				this.CreateNotification(ServiceLocator.Instance.LocalizationManager.GetWord(notificationData.TitleTextId, null), ServiceLocator.Instance.LocalizationManager.GetWord(notificationData.TextId, null), (long)UserState.Instance.FreeGachaAvailableTimeLeft);
			}
		}
	}

	// Token: 0x06005E1B RID: 24091 RVA: 0x001AF7C8 File Offset: 0x001AD9C8
	private void CreateNotification(string action, string message, long time)
	{
		base.AddNotification(new Notification
		{
			Title = action,
			Message = message,
			FireDelay = time
		});
	}

	// Token: 0x06005E1C RID: 24092 RVA: 0x001AF7F8 File Offset: 0x001AD9F8
	public void RegisterPushToken(Action<string> action)
	{
		base.Services.RegisterPushToken(action);
	}

	// Token: 0x04004E81 RID: 20097
	private const string _notificationOneLifeKey = "notif_local_one_life_refill";

	// Token: 0x04004E82 RID: 20098
	private const string _notificationAllLifeKey = "notif_local_all_lifes_ready";

	// Token: 0x04004E83 RID: 20099
	private const string _notificationDailyGoalKey = "notif_local_new_daily_goal";

	// Token: 0x04004E84 RID: 20100
	private const string _notificationBonusReadyKey = "notif_local_bonus_level_ready";

	// Token: 0x04004E85 RID: 20101
	private const string _notificationGiftReadyKey = "notif_local_gift_ready";

	// Token: 0x04004E86 RID: 20102
	private const string _notificationFreeSoftGachaReadyKey = "notif_local_soft_gacha_free_ready";

	// Token: 0x04004E87 RID: 20103
	private const string _notification24hNotPlayKey = "notif_local_appointment_24h";

	// Token: 0x04004E88 RID: 20104
	private const string _notification48hNotPlayKey = "notif_local_appointment_48h";

	// Token: 0x04004E89 RID: 20105
	private const string _notification72hNotPlayKey = "notif_local_appointment_72h";

	// Token: 0x04004E8A RID: 20106
	private const string _notification96hNotPlayKey = "notif_local_appointment_96h";

	// Token: 0x04004E8B RID: 20107
	private const string _notification120hNotPlayKey = "notif_local_appointment_120h";

	// Token: 0x04004E8C RID: 20108
	private const string _notification144hNotPlayKey = "notif_local_appointment_144h";

	// Token: 0x04004E8D RID: 20109
	private const string _notification168hNotPlayKey = "notif_local_appointment_168h";

	// Token: 0x04004E8E RID: 20110
	private const string _notificationFactoryReadyKey = "notif_local_factory_";

	// Token: 0x04004E8F RID: 20111
	private const string _notificationSendLiveKey = "notif_local_social_lifes_in_mail";

	// Token: 0x04004E90 RID: 20112
	private const string _notificationAskLiveKey = "notif_local_ask_live";

	// Token: 0x04004E91 RID: 20113
	private const string _notificationFriendRequestKey = "notif_local_friend_request";

	// Token: 0x04004E92 RID: 20114
	private long _testNotificationsTime = 10L;
}
