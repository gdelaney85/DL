using System;
using System.Collections.Generic;
using SocialPoint.Base;

namespace SocialPoint.Social
{
	// Token: 0x02000576 RID: 1398
	public class EmptyGameCenter : IGameCenter
	{
		// Token: 0x06003027 RID: 12327 RVA: 0x000D5424 File Offset: 0x000D3624
		public EmptyGameCenter(string userName)
		{
			this._user = new GameCenterUser(userName, string.Empty, string.Empty, GameCenterUser.AgeGroup.Unknown);
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x000D545C File Offset: 0x000D365C
		public override void UpdateScore(GameCenterScore score, GameCenterScoreDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(score, null);
			}
		}

		// Token: 0x06003029 RID: 12329 RVA: 0x000D546C File Offset: 0x000D366C
		public override void UpdateAchievement(GameCenterAchievement achievement, GameCenterAchievementDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(achievement, null);
			}
		}

		// Token: 0x0600302A RID: 12330 RVA: 0x000D547C File Offset: 0x000D367C
		public override void ResetAchievements(ErrorDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(null);
			}
		}

		// Token: 0x0600302B RID: 12331 RVA: 0x000D548C File Offset: 0x000D368C
		public override void Login(ErrorDelegate cbk)
		{
			this.CreateLoginSessionUID();
			base.TrackLoginStartEvent(this.GetLoginSessionUID());
			this._isConnected = true;
			if (cbk != null)
			{
				cbk(null);
			}
			base.NotifyStateChanged();
			base.TrackLoginEndEvent(this.GetLoginSessionUID(), EmptyGameCenter.States.LoggedIn.ToString());
			this.ClearLoginSessionUID();
		}

		// Token: 0x0600302C RID: 12332 RVA: 0x000D54E4 File Offset: 0x000D36E4
		public override void LoadPhoto(string playerId, uint size, GameCenterPhotoDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(null, null);
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x0600302D RID: 12333 RVA: 0x000D54F4 File Offset: 0x000D36F4
		public override GameCenterUser User
		{
			get
			{
				return this._user;
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x0600302E RID: 12334 RVA: 0x000D54FC File Offset: 0x000D36FC
		public override List<GameCenterUser> Friends
		{
			get
			{
				return this._friends;
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x0600302F RID: 12335 RVA: 0x000D5504 File Offset: 0x000D3704
		public override bool IsConnected
		{
			get
			{
				return this._isConnected;
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06003030 RID: 12336 RVA: 0x000D550C File Offset: 0x000D370C
		public override bool IsConnecting
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06003031 RID: 12337 RVA: 0x000D5510 File Offset: 0x000D3710
		public override bool HasError
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003032 RID: 12338 RVA: 0x000D5514 File Offset: 0x000D3714
		private void CreateLoginSessionUID()
		{
			this._loginSessionUID = SocialEventTracker.CreateLoginSessionUID();
		}

		// Token: 0x06003033 RID: 12339 RVA: 0x000D5524 File Offset: 0x000D3724
		private void ClearLoginSessionUID()
		{
			this._loginSessionUID = string.Empty;
		}

		// Token: 0x06003034 RID: 12340 RVA: 0x000D5534 File Offset: 0x000D3734
		private string GetLoginSessionUID()
		{
			return this._loginSessionUID;
		}

		// Token: 0x040021F0 RID: 8688
		private bool _isConnected;

		// Token: 0x040021F1 RID: 8689
		private GameCenterUser _user;

		// Token: 0x040021F2 RID: 8690
		private List<GameCenterUser> _friends = new List<GameCenterUser>();

		// Token: 0x040021F3 RID: 8691
		private string _loginSessionUID;

		// Token: 0x02000577 RID: 1399
		public enum States
		{
			// Token: 0x040021F5 RID: 8693
			LoggedIn,
			// Token: 0x040021F6 RID: 8694
			LoggingIn,
			// Token: 0x040021F7 RID: 8695
			LoggedOut,
			// Token: 0x040021F8 RID: 8696
			Error
		}
	}
}
