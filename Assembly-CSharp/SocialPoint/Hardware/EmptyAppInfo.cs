using System;

namespace SocialPoint.Hardware
{
	// Token: 0x020004EB RID: 1259
	public class EmptyAppInfo : IAppInfo
	{
		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x060029CC RID: 10700 RVA: 0x000C3104 File Offset: 0x000C1304
		// (set) Token: 0x060029CD RID: 10701 RVA: 0x000C310C File Offset: 0x000C130C
		public string SeedId { get; set; }

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x060029CE RID: 10702 RVA: 0x000C3118 File Offset: 0x000C1318
		// (set) Token: 0x060029CF RID: 10703 RVA: 0x000C3120 File Offset: 0x000C1320
		public string Id { get; set; }

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x060029D0 RID: 10704 RVA: 0x000C312C File Offset: 0x000C132C
		// (set) Token: 0x060029D1 RID: 10705 RVA: 0x000C3134 File Offset: 0x000C1334
		public string Version { get; set; }

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x060029D2 RID: 10706 RVA: 0x000C3140 File Offset: 0x000C1340
		// (set) Token: 0x060029D3 RID: 10707 RVA: 0x000C3148 File Offset: 0x000C1348
		public string ShortVersion { get; set; }

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x060029D4 RID: 10708 RVA: 0x000C3154 File Offset: 0x000C1354
		// (set) Token: 0x060029D5 RID: 10709 RVA: 0x000C315C File Offset: 0x000C135C
		public string Language { get; set; }

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x060029D6 RID: 10710 RVA: 0x000C3168 File Offset: 0x000C1368
		public string Country
		{
			get
			{
				return "ES";
			}
		}

		// Token: 0x060029D7 RID: 10711 RVA: 0x000C3170 File Offset: 0x000C1370
		public override string ToString()
		{
			return this.ToString();
		}

		// Token: 0x04001DE1 RID: 7649
		private const string _country = "ES";
	}
}
