using System;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x020000F9 RID: 249
	public struct PlayGamesClientConfiguration
	{
		// Token: 0x0600089A RID: 2202 RVA: 0x00022FF0 File Offset: 0x000211F0
		private PlayGamesClientConfiguration(PlayGamesClientConfiguration.Builder builder)
		{
			this.mEnableSavedGames = builder.HasEnableSaveGames();
			this.mInvitationDelegate = builder.GetInvitationDelegate();
			this.mMatchDelegate = builder.GetMatchDelegate();
			this.mPermissionRationale = builder.GetPermissionRationale();
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x00023044 File Offset: 0x00021244
		public bool EnableSavedGames
		{
			get
			{
				return this.mEnableSavedGames;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x0002304C File Offset: 0x0002124C
		public InvitationReceivedDelegate InvitationDelegate
		{
			get
			{
				return this.mInvitationDelegate;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x00023054 File Offset: 0x00021254
		public MatchDelegate MatchDelegate
		{
			get
			{
				return this.mMatchDelegate;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x0002305C File Offset: 0x0002125C
		public string PermissionRationale
		{
			get
			{
				return this.mPermissionRationale;
			}
		}

		// Token: 0x04000730 RID: 1840
		public static readonly PlayGamesClientConfiguration DefaultConfiguration = new PlayGamesClientConfiguration.Builder().Build();

		// Token: 0x04000731 RID: 1841
		private readonly bool mEnableSavedGames;

		// Token: 0x04000732 RID: 1842
		private readonly InvitationReceivedDelegate mInvitationDelegate;

		// Token: 0x04000733 RID: 1843
		private readonly MatchDelegate mMatchDelegate;

		// Token: 0x04000734 RID: 1844
		private readonly string mPermissionRationale;

		// Token: 0x020000FA RID: 250
		public class Builder
		{
			// Token: 0x060008A1 RID: 2209 RVA: 0x000230C0 File Offset: 0x000212C0
			public PlayGamesClientConfiguration.Builder EnableSavedGames()
			{
				this.mEnableSaveGames = true;
				return this;
			}

			// Token: 0x060008A2 RID: 2210 RVA: 0x000230CC File Offset: 0x000212CC
			public PlayGamesClientConfiguration.Builder WithInvitationDelegate(InvitationReceivedDelegate invitationDelegate)
			{
				this.mInvitationDelegate = Misc.CheckNotNull<InvitationReceivedDelegate>(invitationDelegate);
				return this;
			}

			// Token: 0x060008A3 RID: 2211 RVA: 0x000230DC File Offset: 0x000212DC
			public PlayGamesClientConfiguration.Builder WithMatchDelegate(MatchDelegate matchDelegate)
			{
				this.mMatchDelegate = Misc.CheckNotNull<MatchDelegate>(matchDelegate);
				return this;
			}

			// Token: 0x060008A4 RID: 2212 RVA: 0x000230EC File Offset: 0x000212EC
			public PlayGamesClientConfiguration.Builder WithPermissionRationale(string rationale)
			{
				this.mRationale = rationale;
				return this;
			}

			// Token: 0x060008A5 RID: 2213 RVA: 0x000230F8 File Offset: 0x000212F8
			public PlayGamesClientConfiguration Build()
			{
				return new PlayGamesClientConfiguration(this);
			}

			// Token: 0x060008A6 RID: 2214 RVA: 0x00023100 File Offset: 0x00021300
			internal bool HasEnableSaveGames()
			{
				return this.mEnableSaveGames;
			}

			// Token: 0x060008A7 RID: 2215 RVA: 0x00023108 File Offset: 0x00021308
			internal MatchDelegate GetMatchDelegate()
			{
				return this.mMatchDelegate;
			}

			// Token: 0x060008A8 RID: 2216 RVA: 0x00023110 File Offset: 0x00021310
			internal InvitationReceivedDelegate GetInvitationDelegate()
			{
				return this.mInvitationDelegate;
			}

			// Token: 0x060008A9 RID: 2217 RVA: 0x00023118 File Offset: 0x00021318
			internal string GetPermissionRationale()
			{
				return this.mRationale;
			}

			// Token: 0x04000735 RID: 1845
			private bool mEnableSaveGames;

			// Token: 0x04000736 RID: 1846
			private InvitationReceivedDelegate mInvitationDelegate = delegate(Invitation A_0, bool A_1)
			{
			};

			// Token: 0x04000737 RID: 1847
			private MatchDelegate mMatchDelegate = delegate(TurnBasedMatch A_0, bool A_1)
			{
			};

			// Token: 0x04000738 RID: 1848
			private string mRationale;
		}
	}
}
