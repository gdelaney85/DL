using System;

// Token: 0x02000AF4 RID: 2804
public class AssetBundleData
{
	// Token: 0x060052E6 RID: 21222 RVA: 0x0017E7BC File Offset: 0x0017C9BC
	public AssetBundleData(string name, string prefix, string parent, int version, int packageVersion, long size)
	{
		this._name = name;
		this._prefix = prefix;
		this._parent = parent;
		this._version = version;
		this._packageVersion = packageVersion;
		this._size = size;
	}

	// Token: 0x1700091E RID: 2334
	// (get) Token: 0x060052E7 RID: 21223 RVA: 0x0017E7F4 File Offset: 0x0017C9F4
	public string Name
	{
		get
		{
			return this._name;
		}
	}

	// Token: 0x1700091F RID: 2335
	// (get) Token: 0x060052E8 RID: 21224 RVA: 0x0017E7FC File Offset: 0x0017C9FC
	public string Prefix
	{
		get
		{
			return this._prefix;
		}
	}

	// Token: 0x17000920 RID: 2336
	// (get) Token: 0x060052E9 RID: 21225 RVA: 0x0017E804 File Offset: 0x0017CA04
	public string Parent
	{
		get
		{
			return this._parent;
		}
	}

	// Token: 0x17000921 RID: 2337
	// (get) Token: 0x060052EA RID: 21226 RVA: 0x0017E80C File Offset: 0x0017CA0C
	public int Version
	{
		get
		{
			return this._version;
		}
	}

	// Token: 0x17000922 RID: 2338
	// (get) Token: 0x060052EB RID: 21227 RVA: 0x0017E814 File Offset: 0x0017CA14
	public int PackageVersion
	{
		get
		{
			return this._packageVersion;
		}
	}

	// Token: 0x17000923 RID: 2339
	// (get) Token: 0x060052EC RID: 21228 RVA: 0x0017E81C File Offset: 0x0017CA1C
	public long Size
	{
		get
		{
			return this._size;
		}
	}

	// Token: 0x04004393 RID: 17299
	private string _name;

	// Token: 0x04004394 RID: 17300
	private string _prefix;

	// Token: 0x04004395 RID: 17301
	private string _parent;

	// Token: 0x04004396 RID: 17302
	private int _version;

	// Token: 0x04004397 RID: 17303
	private int _packageVersion;

	// Token: 0x04004398 RID: 17304
	private long _size;
}
