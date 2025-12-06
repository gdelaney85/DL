using System;
using UnityEngine;

// Token: 0x02000B32 RID: 2866
public class MessageElement
{
	// Token: 0x060055D3 RID: 21971 RVA: 0x00186150 File Offset: 0x00184350
	public MessageElement()
	{
	}

	// Token: 0x060055D4 RID: 21972 RVA: 0x00186160 File Offset: 0x00184360
	public MessageElement(MessageElement element)
	{
		this.messageId = element.messageId;
		this.senderId = element.senderId;
		this.senderName = element.senderName;
		this.receiverId = element.receiverId;
		this.receiverName = element.receiverName;
		this.texture = element.texture;
		this.messageType = element.messageType;
		this.visualGO = element.visualGO;
		this.isNewMessage = element.isNewMessage;
		this.canBeRemoved = element.canBeRemoved;
		this.isBeingRemoved = element.isBeingRemoved;
		this.notificationType = element.notificationType;
		this.newsSubject = element.newsSubject;
		this.newsBody = element.newsBody;
		this.newsSubjectExt = element.newsSubjectExt;
		this.newsBodyExt = element.newsBodyExt;
		this.resource = element.resource;
		this.goalRewardId = element.goalRewardId;
		this.position = element.position;
		this.points = element.points;
		this.category = element.category;
		this.nameRoom = element.nameRoom;
	}

	// Token: 0x17000A04 RID: 2564
	// (get) Token: 0x060055D5 RID: 21973 RVA: 0x00186284 File Offset: 0x00184484
	public bool IsRewardedMessage
	{
		get
		{
			return this.messageType == InboxMessageType.add_resource || this.messageType == InboxMessageType.offer_wall || this.messageType == InboxMessageType.tournament_finished_reward || this.messageType == InboxMessageType.upgrade_reward;
		}
	}

	// Token: 0x17000A05 RID: 2565
	// (get) Token: 0x060055D6 RID: 21974 RVA: 0x001862C4 File Offset: 0x001844C4
	public bool HasCorrectFriends
	{
		get
		{
			return UserState.Instance.getFriendSocialId(this.senderId.ToString()) != null || this.messageType == InboxMessageType.news || this.messageType == InboxMessageType.upgrade_reward || this.messageType == InboxMessageType.multiplayer || this.messageType == InboxMessageType.online_friend_request || this.messageType == InboxMessageType.tournament_finished || this.messageType == InboxMessageType.tournament_finished_reward || this.messageType == InboxMessageType.tournament_demotion || this.messageType == InboxMessageType.tournament_promotion || this.messageType == InboxMessageType.tournament_goal_completed || this.messageType == InboxMessageType.add_resource || this.messageType == InboxMessageType.offer_wall;
		}
	}

	// Token: 0x17000A06 RID: 2566
	// (get) Token: 0x060055D7 RID: 21975 RVA: 0x00186374 File Offset: 0x00184574
	public bool IsFacebookDependant
	{
		get
		{
			return this.messageType == InboxMessageType.send_life || this.messageType == InboxMessageType.ask_for_life;
		}
	}

	// Token: 0x17000A07 RID: 2567
	// (get) Token: 0x060055D8 RID: 21976 RVA: 0x00186390 File Offset: 0x00184590
	public bool IsEmergentNotification
	{
		get
		{
			return this.messageType == InboxMessageType.multiplayer || this.messageType == InboxMessageType.offer_wall;
		}
	}

	// Token: 0x17000A08 RID: 2568
	// (get) Token: 0x060055D9 RID: 21977 RVA: 0x001863AC File Offset: 0x001845AC
	public bool IsNewsMessage
	{
		get
		{
			return this.messageType == InboxMessageType.news || this.messageType == InboxMessageType.upgrade_reward;
		}
	}

	// Token: 0x17000A09 RID: 2569
	// (get) Token: 0x060055DA RID: 21978 RVA: 0x001863C8 File Offset: 0x001845C8
	public bool IsCustomerSupportReward
	{
		get
		{
			return this.messageType == InboxMessageType.add_resource;
		}
	}

	// Token: 0x17000A0A RID: 2570
	// (get) Token: 0x060055DB RID: 21979 RVA: 0x001863D4 File Offset: 0x001845D4
	public bool IsOfferWallReward
	{
		get
		{
			return this.messageType == InboxMessageType.offer_wall;
		}
	}

	// Token: 0x17000A0B RID: 2571
	// (get) Token: 0x060055DC RID: 21980 RVA: 0x001863E0 File Offset: 0x001845E0
	public bool IsTournamentMessage
	{
		get
		{
			return this.messageType == InboxMessageType.tournament_finished || this.messageType == InboxMessageType.tournament_finished_reward || this.messageType == InboxMessageType.tournament_demotion || this.messageType == InboxMessageType.tournament_promotion || this.messageType == InboxMessageType.tournament_goal_completed;
		}
	}

	// Token: 0x0400464E RID: 17998
	public InboxMessageType messageType;

	// Token: 0x0400464F RID: 17999
	public string messageId;

	// Token: 0x04004650 RID: 18000
	public ulong senderId;

	// Token: 0x04004651 RID: 18001
	public string senderName;

	// Token: 0x04004652 RID: 18002
	public ulong receiverId;

	// Token: 0x04004653 RID: 18003
	public string receiverName;

	// Token: 0x04004654 RID: 18004
	public Texture texture;

	// Token: 0x04004655 RID: 18005
	public GameObject visualGO;

	// Token: 0x04004656 RID: 18006
	public bool isNewMessage = true;

	// Token: 0x04004657 RID: 18007
	public bool canBeRemoved;

	// Token: 0x04004658 RID: 18008
	public bool isBeingRemoved;

	// Token: 0x04004659 RID: 18009
	public MessageElement.EmergentNotifType notificationType;

	// Token: 0x0400465A RID: 18010
	public string newsSubject;

	// Token: 0x0400465B RID: 18011
	public string newsBody;

	// Token: 0x0400465C RID: 18012
	public string newsSubjectExt;

	// Token: 0x0400465D RID: 18013
	public string newsBodyExt;

	// Token: 0x0400465E RID: 18014
	public ResourceData resource;

	// Token: 0x0400465F RID: 18015
	public string goalRewardId;

	// Token: 0x04004660 RID: 18016
	public int position;

	// Token: 0x04004661 RID: 18017
	public int points;

	// Token: 0x04004662 RID: 18018
	public MPCategory category;

	// Token: 0x04004663 RID: 18019
	public string nameRoom;

	// Token: 0x02000B33 RID: 2867
	public enum EmergentNotifType
	{
		// Token: 0x04004665 RID: 18021
		BACKEND,
		// Token: 0x04004666 RID: 18022
		DAILY_GOAL,
		// Token: 0x04004667 RID: 18023
		TOURNAMENT_GOAL,
		// Token: 0x04004668 RID: 18024
		DRAGON_CAP
	}
}
