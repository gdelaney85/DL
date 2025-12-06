using System;

namespace SocialPoint.Social
{
	// Token: 0x0200057C RID: 1404
	public class GameCenterScore
	{
		// Token: 0x06003052 RID: 12370 RVA: 0x000D5784 File Offset: 0x000D3984
		public GameCenterScore(string category, long value)
		{
			this.Category = category;
			this.Value = value;
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06003053 RID: 12371 RVA: 0x000D579C File Offset: 0x000D399C
		// (set) Token: 0x06003054 RID: 12372 RVA: 0x000D57A4 File Offset: 0x000D39A4
		public string Category { get; private set; }

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06003055 RID: 12373 RVA: 0x000D57B0 File Offset: 0x000D39B0
		// (set) Token: 0x06003056 RID: 12374 RVA: 0x000D57B8 File Offset: 0x000D39B8
		public long Value { get; private set; }
	}
}
