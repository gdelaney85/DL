using System;

namespace SocialPoint.Purchase
{
	// Token: 0x02000553 RID: 1363
	public struct Product
	{
		// Token: 0x06002E73 RID: 11891 RVA: 0x000D04D8 File Offset: 0x000CE6D8
		public Product(string id, string locale, float price, string currency, string formattedPrice)
		{
			this.Id = id;
			this.Locale = locale;
			this.Price = price;
			this.Currency = currency;
			this.FormattedPrice = formattedPrice;
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06002E74 RID: 11892 RVA: 0x000D050C File Offset: 0x000CE70C
		// (set) Token: 0x06002E75 RID: 11893 RVA: 0x000D0514 File Offset: 0x000CE714
		public string Id { get; private set; }

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06002E76 RID: 11894 RVA: 0x000D0520 File Offset: 0x000CE720
		// (set) Token: 0x06002E77 RID: 11895 RVA: 0x000D0528 File Offset: 0x000CE728
		public string Locale { get; private set; }

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06002E78 RID: 11896 RVA: 0x000D0534 File Offset: 0x000CE734
		// (set) Token: 0x06002E79 RID: 11897 RVA: 0x000D053C File Offset: 0x000CE73C
		public float Price { get; private set; }

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06002E7A RID: 11898 RVA: 0x000D0548 File Offset: 0x000CE748
		// (set) Token: 0x06002E7B RID: 11899 RVA: 0x000D0550 File Offset: 0x000CE750
		public string Currency { get; private set; }

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06002E7C RID: 11900 RVA: 0x000D055C File Offset: 0x000CE75C
		// (set) Token: 0x06002E7D RID: 11901 RVA: 0x000D0564 File Offset: 0x000CE764
		public string FormattedPrice { get; private set; }

		// Token: 0x06002E7E RID: 11902 RVA: 0x000D0570 File Offset: 0x000CE770
		public override string ToString()
		{
			return string.Format("[Product details: Id = {0}, Locale = {1}, Price = {2}, Currency = {3}, FormattedPrice = {4}]", new object[]
			{
				this.Id,
				this.Locale,
				this.Price,
				this.Currency,
				this.FormattedPrice
			});
		}
	}
}
