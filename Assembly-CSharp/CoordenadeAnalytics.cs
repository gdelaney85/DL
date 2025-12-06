using System;
using UnityEngine;

// Token: 0x020008D5 RID: 2261
public class CoordenadeAnalytics
{
	// Token: 0x06003FC1 RID: 16321 RVA: 0x00112384 File Offset: 0x00110584
	public CoordenadeAnalytics(Vector3 position, Vector3 positionDragon, string key, string nameLevel, int numberHits, bool isByDeath)
	{
		this._position = position;
		this._positionDragon = positionDragon;
		this._key = key;
		this._nameLevel = nameLevel;
		this._numberHits = numberHits;
		this._isByDeath = isByDeath;
	}

	// Token: 0x1700084D RID: 2125
	// (get) Token: 0x06003FC2 RID: 16322 RVA: 0x001123F0 File Offset: 0x001105F0
	public Vector3 position
	{
		get
		{
			return this._position;
		}
	}

	// Token: 0x1700084E RID: 2126
	// (get) Token: 0x06003FC3 RID: 16323 RVA: 0x001123F8 File Offset: 0x001105F8
	public string Key
	{
		get
		{
			return this._key;
		}
	}

	// Token: 0x1700084F RID: 2127
	// (get) Token: 0x06003FC4 RID: 16324 RVA: 0x00112400 File Offset: 0x00110600
	public string NameLevel
	{
		get
		{
			return this._nameLevel;
		}
	}

	// Token: 0x17000850 RID: 2128
	// (get) Token: 0x06003FC5 RID: 16325 RVA: 0x00112408 File Offset: 0x00110608
	public int NumberHits
	{
		get
		{
			return this._numberHits;
		}
	}

	// Token: 0x17000851 RID: 2129
	// (get) Token: 0x06003FC6 RID: 16326 RVA: 0x00112410 File Offset: 0x00110610
	public bool IsByDeath
	{
		get
		{
			return this._isByDeath;
		}
	}

	// Token: 0x17000852 RID: 2130
	// (get) Token: 0x06003FC7 RID: 16327 RVA: 0x00112418 File Offset: 0x00110618
	public Vector3 PositionDragon
	{
		get
		{
			return this._positionDragon;
		}
	}

	// Token: 0x06003FC8 RID: 16328 RVA: 0x00112420 File Offset: 0x00110620
	public void UpdateHits(int hits)
	{
		this._numberHits += hits;
	}

	// Token: 0x04003236 RID: 12854
	private Vector3 _position = Vector3.zero;

	// Token: 0x04003237 RID: 12855
	private Vector3 _positionDragon = Vector3.zero;

	// Token: 0x04003238 RID: 12856
	private string _key = string.Empty;

	// Token: 0x04003239 RID: 12857
	private string _nameLevel = string.Empty;

	// Token: 0x0400323A RID: 12858
	private int _numberHits;

	// Token: 0x0400323B RID: 12859
	private bool _isByDeath;
}
