using System;

// Token: 0x02000AF3 RID: 2803
public class AssetBundleConfigData
{
	// Token: 0x060052E1 RID: 21217 RVA: 0x0017E774 File Offset: 0x0017C974
	public AssetBundleConfigData(string staticsIntUrl, string staticsProdIosUrl, string staticsProdAndroidUrl, int expirationDelay)
	{
		this._staticsIntUrl = staticsIntUrl;
		this._staticsProdIosUrl = staticsProdIosUrl;
		this._staticsProdAndroidUrl = staticsProdAndroidUrl;
		this._expirationDelay = expirationDelay;
	}

	// Token: 0x1700091A RID: 2330
	// (get) Token: 0x060052E2 RID: 21218 RVA: 0x0017E79C File Offset: 0x0017C99C
	public string StaticsIntUrl
	{
		get
		{
			return this._staticsIntUrl;
		}
	}

	// Token: 0x1700091B RID: 2331
	// (get) Token: 0x060052E3 RID: 21219 RVA: 0x0017E7A4 File Offset: 0x0017C9A4
	public string StaticsProdIosUrl
	{
		get
		{
			return this._staticsProdIosUrl;
		}
	}

	// Token: 0x1700091C RID: 2332
	// (get) Token: 0x060052E4 RID: 21220 RVA: 0x0017E7AC File Offset: 0x0017C9AC
	public string StaticsProdAndroidUrl
	{
		get
		{
			return this._staticsProdAndroidUrl;
		}
	}

	// Token: 0x1700091D RID: 2333
	// (get) Token: 0x060052E5 RID: 21221 RVA: 0x0017E7B4 File Offset: 0x0017C9B4
	public int ExpirationDelay
	{
		get
		{
			return this._expirationDelay;
		}
	}

	// Token: 0x0400438F RID: 17295
	private string _staticsIntUrl;

	// Token: 0x04004390 RID: 17296
	private string _staticsProdIosUrl;

	// Token: 0x04004391 RID: 17297
	private string _staticsProdAndroidUrl;

	// Token: 0x04004392 RID: 17298
	private int _expirationDelay;
}
