using System;

// Token: 0x02000354 RID: 852
public enum PeerState
{
	// Token: 0x0400154E RID: 5454
	Uninitialized,
	// Token: 0x0400154F RID: 5455
	PeerCreated,
	// Token: 0x04001550 RID: 5456
	Queued,
	// Token: 0x04001551 RID: 5457
	Authenticated,
	// Token: 0x04001552 RID: 5458
	JoinedLobby,
	// Token: 0x04001553 RID: 5459
	DisconnectingFromMasterserver,
	// Token: 0x04001554 RID: 5460
	ConnectingToGameserver,
	// Token: 0x04001555 RID: 5461
	ConnectedToGameserver,
	// Token: 0x04001556 RID: 5462
	Joining,
	// Token: 0x04001557 RID: 5463
	Joined,
	// Token: 0x04001558 RID: 5464
	Leaving,
	// Token: 0x04001559 RID: 5465
	DisconnectingFromGameserver,
	// Token: 0x0400155A RID: 5466
	ConnectingToMasterserver,
	// Token: 0x0400155B RID: 5467
	QueuedComingFromGameserver,
	// Token: 0x0400155C RID: 5468
	Disconnecting,
	// Token: 0x0400155D RID: 5469
	Disconnected,
	// Token: 0x0400155E RID: 5470
	ConnectedToMaster,
	// Token: 0x0400155F RID: 5471
	ConnectingToNameServer,
	// Token: 0x04001560 RID: 5472
	ConnectedToNameServer,
	// Token: 0x04001561 RID: 5473
	DisconnectingFromNameServer,
	// Token: 0x04001562 RID: 5474
	Authenticating
}
