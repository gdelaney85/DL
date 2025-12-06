using System;
using System.Collections.Generic;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Social
{
	// Token: 0x0200058B RID: 1419
	public interface IGoogle
	{
		// Token: 0x14000086 RID: 134
		// (add) Token: 0x060030E5 RID: 12517
		// (remove) Token: 0x060030E6 RID: 12518
		event GoogleStateChangeDelegate StateChangeEvent;

		// Token: 0x14000087 RID: 135
		// (add) Token: 0x060030E7 RID: 12519
		// (remove) Token: 0x060030E8 RID: 12520
		event TrackEventDelegate TrackEvent;

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x060030E9 RID: 12521
		GoogleUser User { get; }

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x060030EA RID: 12522
		bool IsConnected { get; }

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x060030EB RID: 12523
		List<GoogleUser> Friends { get; }

		// Token: 0x060030EC RID: 12524
		void Login(bool silent, ErrorDelegate cbk = null);

		// Token: 0x060030ED RID: 12525
		void Logout(ErrorDelegate cbk);

		// Token: 0x060030EE RID: 12526
		void UpdateAchievement(GoogleAchievement achievement, GoogleAchievementDelegate cbk = null);

		// Token: 0x060030EF RID: 12527
		void ResetAchievement(GoogleAchievement achi, GoogleAchievementDelegate cbk = null);

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x060030F0 RID: 12528
		IEnumerable<GoogleAchievement> Achievements { get; }

		// Token: 0x060030F1 RID: 12529
		void ShowAchievementsUI();

		// Token: 0x060030F2 RID: 12530
		void LoadLeaderboard(GoogleLeaderboard ldb, uint rowCount, GoogleLeaderboardDelegate cbk);

		// Token: 0x060030F3 RID: 12531
		void UpdateLeaderboard(GoogleLeaderboard ldb, GoogleLeaderboardDelegate cbk = null);

		// Token: 0x060030F4 RID: 12532
		void ShowLeaderboardsUI(string id = null);

		// Token: 0x060030F5 RID: 12533
		void IncrementEvent(string id, uint quantity = 1U);

		// Token: 0x060030F6 RID: 12534
		void ShowViewQuestsUI(GoogleQuestEventDelegate cbk = null);

		// Token: 0x060030F7 RID: 12535
		string GetAccessToken();

		// Token: 0x060030F8 RID: 12536
		Texture2D GetUserPhoto(string userID);
	}
}
