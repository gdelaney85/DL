using System;

// Token: 0x02000AF9 RID: 2809
public class CollectableItemData
{
	// Token: 0x0600533F RID: 21311 RVA: 0x0017ECE4 File Offset: 0x0017CEE4
	public CollectableItemData(int id, int type, string prefab, string spriteEnabled, string spriteDisabled, int world)
	{
		this._id = id;
		this._type = type;
		this._prefab = prefab;
		this._spriteEnabled = spriteEnabled;
		this._spriteDisabled = spriteDisabled;
		this._world = world;
	}

	// Token: 0x1700094B RID: 2379
	// (get) Token: 0x06005340 RID: 21312 RVA: 0x0017ED1C File Offset: 0x0017CF1C
	public int Id
	{
		get
		{
			return this._id;
		}
	}

	// Token: 0x1700094C RID: 2380
	// (get) Token: 0x06005341 RID: 21313 RVA: 0x0017ED24 File Offset: 0x0017CF24
	public int Type
	{
		get
		{
			return this._type;
		}
	}

	// Token: 0x1700094D RID: 2381
	// (get) Token: 0x06005342 RID: 21314 RVA: 0x0017ED2C File Offset: 0x0017CF2C
	public string Prefab
	{
		get
		{
			return this._prefab;
		}
	}

	// Token: 0x1700094E RID: 2382
	// (get) Token: 0x06005343 RID: 21315 RVA: 0x0017ED34 File Offset: 0x0017CF34
	public string SpriteEnabled
	{
		get
		{
			return this._spriteEnabled;
		}
	}

	// Token: 0x1700094F RID: 2383
	// (get) Token: 0x06005344 RID: 21316 RVA: 0x0017ED3C File Offset: 0x0017CF3C
	public string SpriteDisabled
	{
		get
		{
			return this._spriteDisabled;
		}
	}

	// Token: 0x17000950 RID: 2384
	// (get) Token: 0x06005345 RID: 21317 RVA: 0x0017ED44 File Offset: 0x0017CF44
	public int World
	{
		get
		{
			return this._world;
		}
	}

	// Token: 0x040043C0 RID: 17344
	private int _id;

	// Token: 0x040043C1 RID: 17345
	private int _type;

	// Token: 0x040043C2 RID: 17346
	private string _prefab;

	// Token: 0x040043C3 RID: 17347
	private string _spriteEnabled;

	// Token: 0x040043C4 RID: 17348
	private string _spriteDisabled;

	// Token: 0x040043C5 RID: 17349
	private int _world;

	// Token: 0x02000AFA RID: 2810
	public enum CollectableItemType
	{
		// Token: 0x040043C7 RID: 17351
		TYPE_A,
		// Token: 0x040043C8 RID: 17352
		TYPE_B,
		// Token: 0x040043C9 RID: 17353
		TYPE_C,
		// Token: 0x040043CA RID: 17354
		TYPE_D,
		// Token: 0x040043CB RID: 17355
		TYPE_E,
		// Token: 0x040043CC RID: 17356
		TYPE_F,
		// Token: 0x040043CD RID: 17357
		KEY,
		// Token: 0x040043CE RID: 17358
		OTHER
	}
}
