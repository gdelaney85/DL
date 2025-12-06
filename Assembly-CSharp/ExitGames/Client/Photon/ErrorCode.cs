using System;

namespace ExitGames.Client.Photon
{
	// Token: 0x0200035F RID: 863
	public class ErrorCode
	{
		// Token: 0x0400158F RID: 5519
		public const int Ok = 0;

		// Token: 0x04001590 RID: 5520
		public const int OperationNotAllowedInCurrentState = -3;

		// Token: 0x04001591 RID: 5521
		[Obsolete("Use InvalidOperation.")]
		public const int InvalidOperationCode = -2;

		// Token: 0x04001592 RID: 5522
		public const int InvalidOperation = -2;

		// Token: 0x04001593 RID: 5523
		public const int InternalServerError = -1;

		// Token: 0x04001594 RID: 5524
		public const int InvalidAuthentication = 32767;

		// Token: 0x04001595 RID: 5525
		public const int GameIdAlreadyExists = 32766;

		// Token: 0x04001596 RID: 5526
		public const int GameFull = 32765;

		// Token: 0x04001597 RID: 5527
		public const int GameClosed = 32764;

		// Token: 0x04001598 RID: 5528
		[Obsolete("No longer used, cause random matchmaking is no longer a process.")]
		public const int AlreadyMatched = 32763;

		// Token: 0x04001599 RID: 5529
		public const int ServerFull = 32762;

		// Token: 0x0400159A RID: 5530
		public const int UserBlocked = 32761;

		// Token: 0x0400159B RID: 5531
		public const int NoRandomMatchFound = 32760;

		// Token: 0x0400159C RID: 5532
		public const int GameDoesNotExist = 32758;

		// Token: 0x0400159D RID: 5533
		public const int MaxCcuReached = 32757;

		// Token: 0x0400159E RID: 5534
		public const int InvalidRegion = 32756;

		// Token: 0x0400159F RID: 5535
		public const int CustomAuthenticationFailed = 32755;

		// Token: 0x040015A0 RID: 5536
		public const int AuthenticationTicketExpired = 32753;

		// Token: 0x040015A1 RID: 5537
		public const int PluginReportedError = 32752;

		// Token: 0x040015A2 RID: 5538
		public const int PluginMismatch = 32751;

		// Token: 0x040015A3 RID: 5539
		public const int JoinFailedPeerAlreadyJoined = 32750;

		// Token: 0x040015A4 RID: 5540
		public const int JoinFailedFoundInactiveJoiner = 32749;

		// Token: 0x040015A5 RID: 5541
		public const int JoinFailedWithRejoinerNotFound = 32748;

		// Token: 0x040015A6 RID: 5542
		public const int JoinFailedFoundExcludedUserId = 32747;

		// Token: 0x040015A7 RID: 5543
		public const int JoinFailedFoundActiveJoiner = 32746;

		// Token: 0x040015A8 RID: 5544
		public const int HttpLimitReached = 32745;

		// Token: 0x040015A9 RID: 5545
		public const int ExternalHttpCallFailed = 32744;

		// Token: 0x040015AA RID: 5546
		public const int SlotError = 32742;
	}
}
