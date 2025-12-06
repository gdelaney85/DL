using System;
using UnityEngine;

namespace SocialPoint.Social
{
	// Token: 0x02000583 RID: 1411
	public class GoogleUser
	{
		// Token: 0x060030A3 RID: 12451 RVA: 0x000D61AC File Offset: 0x000D43AC
		public GoogleUser(string id = "", string displayName = "", string photoUrl = "", GoogleUser.AgeGroup age = GoogleUser.AgeGroup.Unknown)
		{
			this.UserId = id;
			this.Name = displayName;
			this.PhotoUrl = photoUrl;
			this.Age = age;
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x060030A4 RID: 12452 RVA: 0x000D61DC File Offset: 0x000D43DC
		// (set) Token: 0x060030A5 RID: 12453 RVA: 0x000D61E4 File Offset: 0x000D43E4
		public string UserId { get; private set; }

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x060030A6 RID: 12454 RVA: 0x000D61F0 File Offset: 0x000D43F0
		// (set) Token: 0x060030A7 RID: 12455 RVA: 0x000D61F8 File Offset: 0x000D43F8
		public string Name { get; private set; }

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x060030A8 RID: 12456 RVA: 0x000D6204 File Offset: 0x000D4404
		// (set) Token: 0x060030A9 RID: 12457 RVA: 0x000D620C File Offset: 0x000D440C
		public string PhotoUrl { get; private set; }

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x060030AA RID: 12458 RVA: 0x000D6218 File Offset: 0x000D4418
		// (set) Token: 0x060030AB RID: 12459 RVA: 0x000D6220 File Offset: 0x000D4420
		public GoogleUser.AgeGroup Age { get; private set; }

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x060030AC RID: 12460 RVA: 0x000D622C File Offset: 0x000D442C
		// (set) Token: 0x060030AD RID: 12461 RVA: 0x000D6234 File Offset: 0x000D4434
		public Texture2D Image { get; private set; }

		// Token: 0x02000584 RID: 1412
		public enum AgeGroup
		{
			// Token: 0x0400222B RID: 8747
			Unknown,
			// Token: 0x0400222C RID: 8748
			Underage,
			// Token: 0x0400222D RID: 8749
			Adult
		}
	}
}
