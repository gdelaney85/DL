using System;
using SocialPoint.Attributes;

// Token: 0x02000DB0 RID: 3504
public class ItemUserState
{
	// Token: 0x060069A1 RID: 27041 RVA: 0x001EDC90 File Offset: 0x001EBE90
	public ItemUserState(int itemId) : this(itemId, 0)
	{
	}

	// Token: 0x060069A2 RID: 27042 RVA: 0x001EDC9C File Offset: 0x001EBE9C
	public ItemUserState(int itemId, int count)
	{
		this.ItemId = itemId;
		this.Count = count;
	}

	// Token: 0x060069A3 RID: 27043 RVA: 0x001EDCB4 File Offset: 0x001EBEB4
	public ItemUserState(AttrDic node)
	{
		this.ItemId = node["ItemId"].AsValue.ToInt();
		this.Count = node["Count"].AsValue.ToInt();
	}

	// Token: 0x060069A4 RID: 27044 RVA: 0x001EDD00 File Offset: 0x001EBF00
	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("ItemId", this.ItemId);
		attrDic.SetValue("Count", this.Count);
		return attrDic;
	}

	// Token: 0x17000BE3 RID: 3043
	// (get) Token: 0x060069A5 RID: 27045 RVA: 0x001EDD3C File Offset: 0x001EBF3C
	// (set) Token: 0x060069A6 RID: 27046 RVA: 0x001EDD44 File Offset: 0x001EBF44
	public int ItemId { get; private set; }

	// Token: 0x17000BE4 RID: 3044
	// (get) Token: 0x060069A7 RID: 27047 RVA: 0x001EDD50 File Offset: 0x001EBF50
	// (set) Token: 0x060069A8 RID: 27048 RVA: 0x001EDD58 File Offset: 0x001EBF58
	public int Count
	{
		get
		{
			return this._itemsCount;
		}
		set
		{
			this._itemsCount = value;
			if (this._itemsCount < 0)
			{
				this._itemsCount = 0;
			}
		}
	}

	// Token: 0x17000BE5 RID: 3045
	// (get) Token: 0x060069A9 RID: 27049 RVA: 0x001EDD74 File Offset: 0x001EBF74
	public ItemData ItemDataRef
	{
		get
		{
			if (this._itemDataRef == null)
			{
				this._itemDataRef = GameData.Instance.GetItemById(this.ItemId);
			}
			return this._itemDataRef;
		}
	}

	// Token: 0x040059DD RID: 23005
	private const string ItemIdAttrKey = "ItemId";

	// Token: 0x040059DE RID: 23006
	private const string ItemCountAttrKey = "Count";

	// Token: 0x040059DF RID: 23007
	private int _itemsCount;

	// Token: 0x040059E0 RID: 23008
	private ItemData _itemDataRef;
}
