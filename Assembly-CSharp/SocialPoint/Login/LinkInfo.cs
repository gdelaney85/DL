using System;
using SocialPoint.Attributes;

namespace SocialPoint.Login
{
	// Token: 0x0200051E RID: 1310
	public class LinkInfo
	{
		// Token: 0x06002C59 RID: 11353 RVA: 0x000CB08C File Offset: 0x000C928C
		private LinkInfo(LinkInfo other)
		{
			this.Link = other.Link;
			this.Mode = other.Mode;
			this.Token = other.Token;
			this.LinkData = new AttrDic(other.LinkData);
		}

		// Token: 0x06002C5A RID: 11354 RVA: 0x000CB0D4 File Offset: 0x000C92D4
		public LinkInfo(ILink link, LinkMode mode)
		{
			this.Link = link;
			this.Mode = mode;
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06002C5B RID: 11355 RVA: 0x000CB0EC File Offset: 0x000C92EC
		// (set) Token: 0x06002C5C RID: 11356 RVA: 0x000CB0F4 File Offset: 0x000C92F4
		public ILink Link { get; private set; }

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06002C5D RID: 11357 RVA: 0x000CB100 File Offset: 0x000C9300
		// (set) Token: 0x06002C5E RID: 11358 RVA: 0x000CB108 File Offset: 0x000C9308
		public LinkMode Mode { get; private set; }

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06002C5F RID: 11359 RVA: 0x000CB114 File Offset: 0x000C9314
		// (set) Token: 0x06002C60 RID: 11360 RVA: 0x000CB11C File Offset: 0x000C931C
		public string Token { get; set; }

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06002C61 RID: 11361 RVA: 0x000CB128 File Offset: 0x000C9328
		// (set) Token: 0x06002C62 RID: 11362 RVA: 0x000CB130 File Offset: 0x000C9330
		public LinkConfirmType ConfirmType { get; set; }

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06002C63 RID: 11363 RVA: 0x000CB13C File Offset: 0x000C933C
		// (set) Token: 0x06002C64 RID: 11364 RVA: 0x000CB144 File Offset: 0x000C9344
		public AttrDic LinkData { get; set; }

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06002C65 RID: 11365 RVA: 0x000CB150 File Offset: 0x000C9350
		// (set) Token: 0x06002C66 RID: 11366 RVA: 0x000CB158 File Offset: 0x000C9358
		public bool Pending { get; set; }

		// Token: 0x06002C67 RID: 11367 RVA: 0x000CB164 File Offset: 0x000C9364
		public bool MatchesFilter(LinkFilter filter)
		{
			bool result = false;
			switch (this.Mode)
			{
			case LinkMode.Auto:
				result = (filter != LinkFilter.None && filter != LinkFilter.Normal);
				break;
			case LinkMode.Normal:
				result = (filter != LinkFilter.None && filter != LinkFilter.Auto);
				break;
			case LinkMode.Manual:
				result = (filter == LinkFilter.All);
				break;
			}
			return result;
		}
	}
}
