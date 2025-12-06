using System;

namespace SocialPoint.Social
{
	// Token: 0x02000579 RID: 1401
	public class GameCenterUserVerification
	{
		// Token: 0x06003038 RID: 12344 RVA: 0x000D5584 File Offset: 0x000D3784
		public GameCenterUserVerification()
		{
		}

		// Token: 0x06003039 RID: 12345 RVA: 0x000D558C File Offset: 0x000D378C
		public GameCenterUserVerification(string url, byte[] signature, byte[] salt, ulong time)
		{
			this.Url = url;
			this.Signature = signature;
			this.Salt = salt;
			this.Time = time;
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x0600303A RID: 12346 RVA: 0x000D55BC File Offset: 0x000D37BC
		// (set) Token: 0x0600303B RID: 12347 RVA: 0x000D55C4 File Offset: 0x000D37C4
		public string Url { get; private set; }

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x0600303C RID: 12348 RVA: 0x000D55D0 File Offset: 0x000D37D0
		// (set) Token: 0x0600303D RID: 12349 RVA: 0x000D55D8 File Offset: 0x000D37D8
		public byte[] Signature { get; private set; }

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x0600303E RID: 12350 RVA: 0x000D55E4 File Offset: 0x000D37E4
		// (set) Token: 0x0600303F RID: 12351 RVA: 0x000D55EC File Offset: 0x000D37EC
		public byte[] Salt { get; private set; }

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06003040 RID: 12352 RVA: 0x000D55F8 File Offset: 0x000D37F8
		// (set) Token: 0x06003041 RID: 12353 RVA: 0x000D5600 File Offset: 0x000D3800
		public ulong Time { get; private set; }

		// Token: 0x06003042 RID: 12354 RVA: 0x000D560C File Offset: 0x000D380C
		public override string ToString()
		{
			return string.Format("[GameCenterUserVerification: Url={0}, Signature={1}, Salt={2}, Time={3}]", new object[]
			{
				this.Url,
				this.Signature.ToString(),
				this.Salt.ToString(),
				this.Time.ToString()
			});
		}
	}
}
