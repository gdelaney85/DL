using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	// Token: 0x02000547 RID: 1351
	public class AndroidStoreProduct
	{
		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06002DEB RID: 11755 RVA: 0x000CF374 File Offset: 0x000CD574
		// (set) Token: 0x06002DEC RID: 11756 RVA: 0x000CF37C File Offset: 0x000CD57C
		public string ItemType { get; private set; }

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06002DED RID: 11757 RVA: 0x000CF388 File Offset: 0x000CD588
		// (set) Token: 0x06002DEE RID: 11758 RVA: 0x000CF390 File Offset: 0x000CD590
		public string Sku { get; private set; }

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06002DEF RID: 11759 RVA: 0x000CF39C File Offset: 0x000CD59C
		// (set) Token: 0x06002DF0 RID: 11760 RVA: 0x000CF3A4 File Offset: 0x000CD5A4
		public string Type { get; private set; }

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06002DF1 RID: 11761 RVA: 0x000CF3B0 File Offset: 0x000CD5B0
		// (set) Token: 0x06002DF2 RID: 11762 RVA: 0x000CF3B8 File Offset: 0x000CD5B8
		public string Price { get; private set; }

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06002DF3 RID: 11763 RVA: 0x000CF3C4 File Offset: 0x000CD5C4
		// (set) Token: 0x06002DF4 RID: 11764 RVA: 0x000CF3CC File Offset: 0x000CD5CC
		public string Title { get; private set; }

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06002DF5 RID: 11765 RVA: 0x000CF3D8 File Offset: 0x000CD5D8
		// (set) Token: 0x06002DF6 RID: 11766 RVA: 0x000CF3E0 File Offset: 0x000CD5E0
		public string Description { get; private set; }

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06002DF7 RID: 11767 RVA: 0x000CF3EC File Offset: 0x000CD5EC
		// (set) Token: 0x06002DF8 RID: 11768 RVA: 0x000CF3F4 File Offset: 0x000CD5F4
		public string CurrencyCode { get; private set; }

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06002DF9 RID: 11769 RVA: 0x000CF400 File Offset: 0x000CD600
		// (set) Token: 0x06002DFA RID: 11770 RVA: 0x000CF408 File Offset: 0x000CD608
		public string PriceValue { get; private set; }

		// Token: 0x06002DFB RID: 11771 RVA: 0x000CF414 File Offset: 0x000CD614
		public static List<AndroidStoreProduct> ProductsFromJson(string json)
		{
			return AndroidStoreAttrUtils.AndroidStoreListFromJson<AndroidStoreProduct>(json, new AndroidStoreAttrUtils.AndroidStoreObjectFromAttrDic<AndroidStoreProduct>(AndroidStoreProduct.ProductFromDictionary));
		}

		// Token: 0x06002DFC RID: 11772 RVA: 0x000CF428 File Offset: 0x000CD628
		public static AndroidStoreProduct TransactionFromJson(string json)
		{
			return AndroidStoreAttrUtils.AndroidStoreObjectFromJson<AndroidStoreProduct>(json, new AndroidStoreAttrUtils.AndroidStoreObjectFromAttrDic<AndroidStoreProduct>(AndroidStoreProduct.ProductFromDictionary));
		}

		// Token: 0x06002DFD RID: 11773 RVA: 0x000CF43C File Offset: 0x000CD63C
		public static AndroidStoreProduct ProductFromDictionary(AttrDic data)
		{
			AndroidStoreProduct androidStoreProduct = new AndroidStoreProduct();
			if (data.ContainsKey("itemType"))
			{
				androidStoreProduct.ItemType = data["itemType"].ToString();
			}
			if (data.ContainsKey("sku"))
			{
				androidStoreProduct.Sku = data["sku"].ToString();
			}
			if (data.ContainsKey("type"))
			{
				androidStoreProduct.Type = data["type"].ToString();
			}
			if (data.ContainsKey("price"))
			{
				androidStoreProduct.Price = data["price"].ToString();
			}
			if (data.ContainsKey("title"))
			{
				androidStoreProduct.Title = data["title"].ToString();
			}
			if (data.ContainsKey("description"))
			{
				androidStoreProduct.Description = data["description"].ToString();
			}
			if (data.ContainsKey("currencyCode"))
			{
				androidStoreProduct.CurrencyCode = data["currencyCode"].ToString();
			}
			if (data.ContainsKey("priceValue"))
			{
				try
				{
					float num = float.Parse(data["priceValue"].ToString());
					androidStoreProduct.PriceValue = (num / 1000000f).ToString();
				}
				catch
				{
					androidStoreProduct.PriceValue = string.Empty;
				}
			}
			return androidStoreProduct;
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x000CF5C8 File Offset: 0x000CD7C8
		public override string ToString()
		{
			return string.Format("[AndroidStoreProduct: type = {0}, SKU = {1}, title = {2}, price = {3}, description = {4}, priceValue={5}, currency={6}]", new object[]
			{
				this.ItemType,
				this.Sku,
				this.Title,
				this.Price,
				this.Description,
				this.PriceValue,
				this.CurrencyCode
			});
		}

		// Token: 0x040020AF RID: 8367
		private const string ItemTypeKey = "itemType";

		// Token: 0x040020B0 RID: 8368
		private const string SkuKey = "sku";

		// Token: 0x040020B1 RID: 8369
		private const string TypeKey = "type";

		// Token: 0x040020B2 RID: 8370
		private const string PriceKey = "price";

		// Token: 0x040020B3 RID: 8371
		private const string TitleKey = "title";

		// Token: 0x040020B4 RID: 8372
		private const string DescriptionKey = "description";

		// Token: 0x040020B5 RID: 8373
		private const string CurrencyCodeKey = "currencyCode";

		// Token: 0x040020B6 RID: 8374
		private const string PriceValueKey = "priceValue";
	}
}
