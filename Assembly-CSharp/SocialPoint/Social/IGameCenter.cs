using System;
using System.Collections.Generic;
using SocialPoint.Base;

namespace SocialPoint.Social
{
	// Token: 0x0200057E RID: 1406
	public abstract class IGameCenter
	{
		// Token: 0x14000082 RID: 130
		// (add) Token: 0x0600305E RID: 12382 RVA: 0x000D5814 File Offset: 0x000D3A14
		// (remove) Token: 0x0600305F RID: 12383 RVA: 0x000D5830 File Offset: 0x000D3A30
		public event GameCenterStateChangeDelegate StateChangeEvent;

		// Token: 0x14000083 RID: 131
		// (add) Token: 0x06003060 RID: 12384 RVA: 0x000D584C File Offset: 0x000D3A4C
		// (remove) Token: 0x06003061 RID: 12385 RVA: 0x000D5868 File Offset: 0x000D3A68
		public event TrackEventDelegate TrackEvent;

		// Token: 0x06003062 RID: 12386 RVA: 0x000D5884 File Offset: 0x000D3A84
		protected void NotifyStateChanged()
		{
			if (this.StateChangeEvent != null)
			{
				this.StateChangeEvent();
			}
		}

		// Token: 0x06003063 RID: 12387 RVA: 0x000D589C File Offset: 0x000D3A9C
		protected void TrackLoginStartEvent(string uid)
		{
			SocialEventTracker.TrackLoginStartEvent(uid, "gc", this.TrackEvent);
		}

		// Token: 0x06003064 RID: 12388 RVA: 0x000D58B0 File Offset: 0x000D3AB0
		protected void TrackLoginEndEvent(string uid, string result)
		{
			SocialEventTracker.TrackLoginEndEvent(uid, result, "gc", this.TrackEvent);
		}

		// Token: 0x06003065 RID: 12389
		public abstract void UpdateScore(GameCenterScore score, GameCenterScoreDelegate cbk);

		// Token: 0x06003066 RID: 12390
		public abstract void UpdateAchievement(GameCenterAchievement achievement, GameCenterAchievementDelegate cbk);

		// Token: 0x06003067 RID: 12391
		public abstract void ResetAchievements(ErrorDelegate cbk);

		// Token: 0x06003068 RID: 12392
		public abstract void Login(ErrorDelegate cbk);

		// Token: 0x06003069 RID: 12393
		public abstract void LoadPhoto(string playerId, uint size, GameCenterPhotoDelegate cbk);

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x0600306A RID: 12394
		public abstract GameCenterUser User { get; }

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x0600306B RID: 12395
		public abstract List<GameCenterUser> Friends { get; }

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x0600306C RID: 12396
		public abstract bool IsConnected { get; }

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x0600306D RID: 12397
		public abstract bool IsConnecting { get; }

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x0600306E RID: 12398
		public abstract bool HasError { get; }

		// Token: 0x0400220A RID: 8714
		public static readonly int ErrorLoginCancelled = 2;
	}
}
