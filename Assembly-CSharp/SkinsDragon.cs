using System;

// Token: 0x02000B11 RID: 2833
public class SkinsDragon
{
	// Token: 0x060053DD RID: 21469 RVA: 0x001802E8 File Offset: 0x0017E4E8
	public SkinsDragon(int idDragon, int idSkin, CostDragon costD, string type, float bonus, string prefab, string texture, string shader, string secondaryTexture, string thumb, string name, int skinUnique, int tier, float overBright, float reflectionAmount, string secondaryShader, bool inStore)
	{
		this._dragonID = idDragon;
		this._skinID = idSkin;
		this._cost = costD;
		this._bonusType = (DragonBonusEffects)((int)Enum.Parse(typeof(DragonBonusEffects), type.ToUpper()));
		this._bonus = bonus;
		this._prefab = prefab;
		this._texture = texture;
		this._shader = shader;
		this._secondaryTexture = secondaryTexture;
		this._thumb = thumb;
		this._name = name;
		this._skinUnique = skinUnique;
		this._tier = (DragonTier)tier;
		this._overBright = overBright;
		this._reflectionAmount = reflectionAmount;
		this._secondaryShader = secondaryShader;
		this._inStore = inStore;
	}

	// Token: 0x17000993 RID: 2451
	// (get) Token: 0x060053DE RID: 21470 RVA: 0x0018039C File Offset: 0x0017E59C
	public int DragonID
	{
		get
		{
			return this._dragonID;
		}
	}

	// Token: 0x17000994 RID: 2452
	// (get) Token: 0x060053DF RID: 21471 RVA: 0x001803A4 File Offset: 0x0017E5A4
	public int SkinID
	{
		get
		{
			return this._skinID;
		}
	}

	// Token: 0x17000995 RID: 2453
	// (get) Token: 0x060053E0 RID: 21472 RVA: 0x001803AC File Offset: 0x0017E5AC
	public int SkinUniqueID
	{
		get
		{
			return this._skinUnique;
		}
	}

	// Token: 0x17000996 RID: 2454
	// (get) Token: 0x060053E1 RID: 21473 RVA: 0x001803B4 File Offset: 0x0017E5B4
	public CostDragon Cost
	{
		get
		{
			return this._cost;
		}
	}

	// Token: 0x17000997 RID: 2455
	// (get) Token: 0x060053E2 RID: 21474 RVA: 0x001803BC File Offset: 0x0017E5BC
	public DragonBonusEffects BonusType
	{
		get
		{
			return this._bonusType;
		}
	}

	// Token: 0x17000998 RID: 2456
	// (get) Token: 0x060053E3 RID: 21475 RVA: 0x001803C4 File Offset: 0x0017E5C4
	public float Bonus
	{
		get
		{
			return this._bonus;
		}
	}

	// Token: 0x17000999 RID: 2457
	// (get) Token: 0x060053E4 RID: 21476 RVA: 0x001803CC File Offset: 0x0017E5CC
	public string Prefab
	{
		get
		{
			return this._prefab;
		}
	}

	// Token: 0x1700099A RID: 2458
	// (get) Token: 0x060053E5 RID: 21477 RVA: 0x001803D4 File Offset: 0x0017E5D4
	public string Texture
	{
		get
		{
			return this._texture;
		}
	}

	// Token: 0x1700099B RID: 2459
	// (get) Token: 0x060053E6 RID: 21478 RVA: 0x001803DC File Offset: 0x0017E5DC
	public string Shader
	{
		get
		{
			return this._shader;
		}
	}

	// Token: 0x1700099C RID: 2460
	// (get) Token: 0x060053E7 RID: 21479 RVA: 0x001803E4 File Offset: 0x0017E5E4
	public string SecondaryTexture
	{
		get
		{
			return this._secondaryTexture;
		}
	}

	// Token: 0x1700099D RID: 2461
	// (get) Token: 0x060053E8 RID: 21480 RVA: 0x001803EC File Offset: 0x0017E5EC
	public string SecondaryShader
	{
		get
		{
			return this._secondaryShader;
		}
	}

	// Token: 0x1700099E RID: 2462
	// (get) Token: 0x060053E9 RID: 21481 RVA: 0x001803F4 File Offset: 0x0017E5F4
	public string Thumb
	{
		get
		{
			return this._thumb;
		}
	}

	// Token: 0x1700099F RID: 2463
	// (get) Token: 0x060053EA RID: 21482 RVA: 0x001803FC File Offset: 0x0017E5FC
	public string Name
	{
		get
		{
			return this._name;
		}
	}

	// Token: 0x170009A0 RID: 2464
	// (get) Token: 0x060053EB RID: 21483 RVA: 0x00180404 File Offset: 0x0017E604
	public DragonTier Tier
	{
		get
		{
			return this._tier;
		}
	}

	// Token: 0x170009A1 RID: 2465
	// (get) Token: 0x060053EC RID: 21484 RVA: 0x0018040C File Offset: 0x0017E60C
	public float OverBright
	{
		get
		{
			return this._overBright;
		}
	}

	// Token: 0x170009A2 RID: 2466
	// (get) Token: 0x060053ED RID: 21485 RVA: 0x00180414 File Offset: 0x0017E614
	public float ReflectionAmount
	{
		get
		{
			return this._reflectionAmount;
		}
	}

	// Token: 0x170009A3 RID: 2467
	// (get) Token: 0x060053EE RID: 21486 RVA: 0x0018041C File Offset: 0x0017E61C
	public bool InStore
	{
		get
		{
			return this._inStore;
		}
	}

	// Token: 0x060053EF RID: 21487 RVA: 0x00180424 File Offset: 0x0017E624
	public float GetSkinBonus()
	{
		return this.Bonus * 100f;
	}

	// Token: 0x04004433 RID: 17459
	public const int DefaultDragonSkinId = 0;

	// Token: 0x04004434 RID: 17460
	private int _dragonID;

	// Token: 0x04004435 RID: 17461
	private int _skinID;

	// Token: 0x04004436 RID: 17462
	private int _skinUnique;

	// Token: 0x04004437 RID: 17463
	private CostDragon _cost;

	// Token: 0x04004438 RID: 17464
	private DragonBonusEffects _bonusType;

	// Token: 0x04004439 RID: 17465
	private float _bonus;

	// Token: 0x0400443A RID: 17466
	private string _prefab;

	// Token: 0x0400443B RID: 17467
	private string _shader;

	// Token: 0x0400443C RID: 17468
	private string _secondaryTexture;

	// Token: 0x0400443D RID: 17469
	private string _texture;

	// Token: 0x0400443E RID: 17470
	private string _thumb;

	// Token: 0x0400443F RID: 17471
	private string _name;

	// Token: 0x04004440 RID: 17472
	private DragonTier _tier;

	// Token: 0x04004441 RID: 17473
	private float _overBright;

	// Token: 0x04004442 RID: 17474
	private float _reflectionAmount;

	// Token: 0x04004443 RID: 17475
	private string _secondaryShader;

	// Token: 0x04004444 RID: 17476
	private bool _inStore;
}
