using System;

// Token: 0x02000355 RID: 853
public enum DisconnectCause
{
	// Token: 0x04001564 RID: 5476
	ExceptionOnConnect = 1023,
	// Token: 0x04001565 RID: 5477
	SecurityExceptionOnConnect = 1022,
	// Token: 0x04001566 RID: 5478
	[Obsolete("Replaced by clearer: DisconnectByClientTimeout")]
	TimeoutDisconnect = 1040,
	// Token: 0x04001567 RID: 5479
	DisconnectByClientTimeout = 1040,
	// Token: 0x04001568 RID: 5480
	InternalReceiveException = 1039,
	// Token: 0x04001569 RID: 5481
	[Obsolete("Replaced by clearer: DisconnectByServerTimeout")]
	DisconnectByServer = 1041,
	// Token: 0x0400156A RID: 5482
	DisconnectByServerTimeout = 1041,
	// Token: 0x0400156B RID: 5483
	DisconnectByServerLogic = 1043,
	// Token: 0x0400156C RID: 5484
	DisconnectByServerUserLimit = 1042,
	// Token: 0x0400156D RID: 5485
	Exception = 1026,
	// Token: 0x0400156E RID: 5486
	InvalidRegion = 32756,
	// Token: 0x0400156F RID: 5487
	MaxCcuReached,
	// Token: 0x04001570 RID: 5488
	InvalidAuthentication = 32767,
	// Token: 0x04001571 RID: 5489
	AuthenticationTicketExpired = 32753
}
