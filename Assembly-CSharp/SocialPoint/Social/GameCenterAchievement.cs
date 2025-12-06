using System;

namespace SocialPoint.Social
{
	// Token: 0x0200057D RID: 1405
	public class GameCenterAchievement
	{
		// Token: 0x06003057 RID: 12375 RVA: 0x000D57C4 File Offset: 0x000D39C4
		public GameCenterAchievement(string id, double percent)
		{
			this.Id = id;
			this.Percent = percent;
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06003058 RID: 12376 RVA: 0x000D57DC File Offset: 0x000D39DC
		// (set) Token: 0x06003059 RID: 12377 RVA: 0x000D57E4 File Offset: 0x000D39E4
		public string Id { get; private set; }

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x0600305A RID: 12378 RVA: 0x000D57F0 File Offset: 0x000D39F0
		// (set) Token: 0x0600305B RID: 12379 RVA: 0x000D57F8 File Offset: 0x000D39F8
		public double Percent { get; private set; }
	}
}
