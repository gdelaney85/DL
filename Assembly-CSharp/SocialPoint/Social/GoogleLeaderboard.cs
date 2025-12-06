using System;
using System.Collections.Generic;
using UnityEngine.SocialPlatforms;

namespace SocialPoint.Social
{
	// Token: 0x02000586 RID: 1414
	public class GoogleLeaderboard
	{
		// Token: 0x060030C0 RID: 12480 RVA: 0x000D6334 File Offset: 0x000D4534
		public GoogleLeaderboard(string id, bool friendsOnly, bool playerCentered, TimeScope scope)
		{
			this.Id = id;
			this.FriendsOnly = friendsOnly;
			this.PlayerCentered = playerCentered;
			this.Scope = scope;
			this.Scores = new List<GoogleLeaderboardScoreEntry>();
		}

		// Token: 0x060030C1 RID: 12481 RVA: 0x000D6370 File Offset: 0x000D4570
		public GoogleLeaderboard(string id, long score)
		{
			this.Id = id;
			this.UserScore = score;
			this.Scores = new List<GoogleLeaderboardScoreEntry>();
		}

		// Token: 0x060030C2 RID: 12482 RVA: 0x000D639C File Offset: 0x000D459C
		public GoogleLeaderboard(string id, string title, long score, bool friendsOnly, bool playerCentered, TimeScope scope)
		{
			this.Id = id;
			this.Title = title;
			this.UserScore = score;
			this.FriendsOnly = friendsOnly;
			this.PlayerCentered = playerCentered;
			this.Scope = scope;
			this.Scores = new List<GoogleLeaderboardScoreEntry>();
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x060030C3 RID: 12483 RVA: 0x000D63E8 File Offset: 0x000D45E8
		// (set) Token: 0x060030C4 RID: 12484 RVA: 0x000D63F0 File Offset: 0x000D45F0
		public string Id { get; private set; }

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x060030C5 RID: 12485 RVA: 0x000D63FC File Offset: 0x000D45FC
		// (set) Token: 0x060030C6 RID: 12486 RVA: 0x000D6404 File Offset: 0x000D4604
		public string Title { get; private set; }

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x060030C7 RID: 12487 RVA: 0x000D6410 File Offset: 0x000D4610
		// (set) Token: 0x060030C8 RID: 12488 RVA: 0x000D6418 File Offset: 0x000D4618
		public bool FriendsOnly { get; private set; }

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x060030C9 RID: 12489 RVA: 0x000D6424 File Offset: 0x000D4624
		// (set) Token: 0x060030CA RID: 12490 RVA: 0x000D642C File Offset: 0x000D462C
		public bool PlayerCentered { get; private set; }

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x060030CB RID: 12491 RVA: 0x000D6438 File Offset: 0x000D4638
		// (set) Token: 0x060030CC RID: 12492 RVA: 0x000D6440 File Offset: 0x000D4640
		public long UserScore { get; private set; }

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x060030CD RID: 12493 RVA: 0x000D644C File Offset: 0x000D464C
		// (set) Token: 0x060030CE RID: 12494 RVA: 0x000D6454 File Offset: 0x000D4654
		public TimeScope Scope { get; private set; }

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x060030CF RID: 12495 RVA: 0x000D6460 File Offset: 0x000D4660
		// (set) Token: 0x060030D0 RID: 12496 RVA: 0x000D6468 File Offset: 0x000D4668
		public List<GoogleLeaderboardScoreEntry> Scores { get; private set; }
	}
}
