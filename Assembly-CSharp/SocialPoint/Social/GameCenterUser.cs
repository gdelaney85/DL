using System;

namespace SocialPoint.Social
{
	// Token: 0x0200057A RID: 1402
	public class GameCenterUser
	{
		// Token: 0x06003043 RID: 12355 RVA: 0x000D5660 File Offset: 0x000D3860
		public GameCenterUser(string id = "", string alias = "", string displayName = "", GameCenterUser.AgeGroup age = GameCenterUser.AgeGroup.Unknown)
		{
			this.UserId = id;
			this.Alias = alias;
			this.DisplayName = displayName;
			this.Age = age;
			this.Verification = new GameCenterUserVerification();
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06003044 RID: 12356 RVA: 0x000D569C File Offset: 0x000D389C
		// (set) Token: 0x06003045 RID: 12357 RVA: 0x000D56A4 File Offset: 0x000D38A4
		public string UserId { get; private set; }

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06003046 RID: 12358 RVA: 0x000D56B0 File Offset: 0x000D38B0
		// (set) Token: 0x06003047 RID: 12359 RVA: 0x000D56B8 File Offset: 0x000D38B8
		public string Alias { get; private set; }

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06003048 RID: 12360 RVA: 0x000D56C4 File Offset: 0x000D38C4
		// (set) Token: 0x06003049 RID: 12361 RVA: 0x000D56CC File Offset: 0x000D38CC
		public string DisplayName { get; private set; }

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x0600304A RID: 12362 RVA: 0x000D56D8 File Offset: 0x000D38D8
		// (set) Token: 0x0600304B RID: 12363 RVA: 0x000D56E0 File Offset: 0x000D38E0
		public GameCenterUser.AgeGroup Age { get; private set; }

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x0600304C RID: 12364 RVA: 0x000D56EC File Offset: 0x000D38EC
		// (set) Token: 0x0600304D RID: 12365 RVA: 0x000D56F4 File Offset: 0x000D38F4
		public GameCenterUserVerification Verification { get; set; }

		// Token: 0x0600304E RID: 12366 RVA: 0x000D5700 File Offset: 0x000D3900
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			GameCenterUser gameCenterUser = obj as GameCenterUser;
			return gameCenterUser != null && this == gameCenterUser;
		}

		// Token: 0x0600304F RID: 12367 RVA: 0x000D572C File Offset: 0x000D392C
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06003050 RID: 12368 RVA: 0x000D5730 File Offset: 0x000D3930
		public static bool operator ==(GameCenterUser lu, GameCenterUser ru)
		{
			if (object.ReferenceEquals(lu, null))
			{
				return object.ReferenceEquals(ru, null);
			}
			return !object.ReferenceEquals(ru, null) && lu.UserId == ru.UserId;
		}

		// Token: 0x06003051 RID: 12369 RVA: 0x000D5778 File Offset: 0x000D3978
		public static bool operator !=(GameCenterUser lu, GameCenterUser ru)
		{
			return !(lu == ru);
		}

		// Token: 0x0200057B RID: 1403
		public enum AgeGroup
		{
			// Token: 0x04002203 RID: 8707
			Unknown,
			// Token: 0x04002204 RID: 8708
			Underage,
			// Token: 0x04002205 RID: 8709
			Adult
		}
	}
}
