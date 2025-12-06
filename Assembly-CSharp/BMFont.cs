using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002E9 RID: 745
[Serializable]
public class BMFont
{
	// Token: 0x170002C6 RID: 710
	// (get) Token: 0x0600174C RID: 5964 RVA: 0x0005CAF0 File Offset: 0x0005ACF0
	public bool isValid
	{
		get
		{
			return this.mSaved.Count > 0;
		}
	}

	// Token: 0x170002C7 RID: 711
	// (get) Token: 0x0600174D RID: 5965 RVA: 0x0005CB00 File Offset: 0x0005AD00
	// (set) Token: 0x0600174E RID: 5966 RVA: 0x0005CB08 File Offset: 0x0005AD08
	public int charSize
	{
		get
		{
			return this.mSize;
		}
		set
		{
			this.mSize = value;
		}
	}

	// Token: 0x170002C8 RID: 712
	// (get) Token: 0x0600174F RID: 5967 RVA: 0x0005CB14 File Offset: 0x0005AD14
	// (set) Token: 0x06001750 RID: 5968 RVA: 0x0005CB1C File Offset: 0x0005AD1C
	public int baseOffset
	{
		get
		{
			return this.mBase;
		}
		set
		{
			this.mBase = value;
		}
	}

	// Token: 0x170002C9 RID: 713
	// (get) Token: 0x06001751 RID: 5969 RVA: 0x0005CB28 File Offset: 0x0005AD28
	// (set) Token: 0x06001752 RID: 5970 RVA: 0x0005CB30 File Offset: 0x0005AD30
	public int texWidth
	{
		get
		{
			return this.mWidth;
		}
		set
		{
			this.mWidth = value;
		}
	}

	// Token: 0x170002CA RID: 714
	// (get) Token: 0x06001753 RID: 5971 RVA: 0x0005CB3C File Offset: 0x0005AD3C
	// (set) Token: 0x06001754 RID: 5972 RVA: 0x0005CB44 File Offset: 0x0005AD44
	public int texHeight
	{
		get
		{
			return this.mHeight;
		}
		set
		{
			this.mHeight = value;
		}
	}

	// Token: 0x170002CB RID: 715
	// (get) Token: 0x06001755 RID: 5973 RVA: 0x0005CB50 File Offset: 0x0005AD50
	public int glyphCount
	{
		get
		{
			return (!this.isValid) ? 0 : this.mSaved.Count;
		}
	}

	// Token: 0x170002CC RID: 716
	// (get) Token: 0x06001756 RID: 5974 RVA: 0x0005CB70 File Offset: 0x0005AD70
	// (set) Token: 0x06001757 RID: 5975 RVA: 0x0005CB78 File Offset: 0x0005AD78
	public string spriteName
	{
		get
		{
			return this.mSpriteName;
		}
		set
		{
			this.mSpriteName = value;
		}
	}

	// Token: 0x170002CD RID: 717
	// (get) Token: 0x06001758 RID: 5976 RVA: 0x0005CB84 File Offset: 0x0005AD84
	public List<BMGlyph> glyphs
	{
		get
		{
			return this.mSaved;
		}
	}

	// Token: 0x06001759 RID: 5977 RVA: 0x0005CB8C File Offset: 0x0005AD8C
	public BMGlyph GetGlyph(int index, bool createIfMissing)
	{
		BMGlyph bmglyph = null;
		if (this.mDict.Count == 0)
		{
			int i = 0;
			int count = this.mSaved.Count;
			while (i < count)
			{
				BMGlyph bmglyph2 = this.mSaved[i];
				this.mDict.Add(bmglyph2.index, bmglyph2);
				i++;
			}
		}
		if (!this.mDict.TryGetValue(index, out bmglyph) && createIfMissing)
		{
			bmglyph = new BMGlyph();
			bmglyph.index = index;
			this.mSaved.Add(bmglyph);
			this.mDict.Add(index, bmglyph);
		}
		return bmglyph;
	}

	// Token: 0x0600175A RID: 5978 RVA: 0x0005CC28 File Offset: 0x0005AE28
	public BMGlyph GetGlyph(int index)
	{
		return this.GetGlyph(index, false);
	}

	// Token: 0x0600175B RID: 5979 RVA: 0x0005CC34 File Offset: 0x0005AE34
	public void Clear()
	{
		this.mDict.Clear();
		this.mSaved.Clear();
	}

	// Token: 0x0600175C RID: 5980 RVA: 0x0005CC4C File Offset: 0x0005AE4C
	public void Trim(int xMin, int yMin, int xMax, int yMax)
	{
		if (this.isValid)
		{
			int i = 0;
			int count = this.mSaved.Count;
			while (i < count)
			{
				BMGlyph bmglyph = this.mSaved[i];
				if (bmglyph != null)
				{
					bmglyph.Trim(xMin, yMin, xMax, yMax);
				}
				i++;
			}
		}
	}

	// Token: 0x0400115C RID: 4444
	[HideInInspector]
	[SerializeField]
	private int mSize = 16;

	// Token: 0x0400115D RID: 4445
	[HideInInspector]
	[SerializeField]
	private int mBase;

	// Token: 0x0400115E RID: 4446
	[SerializeField]
	[HideInInspector]
	private int mWidth;

	// Token: 0x0400115F RID: 4447
	[SerializeField]
	[HideInInspector]
	private int mHeight;

	// Token: 0x04001160 RID: 4448
	[SerializeField]
	[HideInInspector]
	private string mSpriteName;

	// Token: 0x04001161 RID: 4449
	[SerializeField]
	[HideInInspector]
	private List<BMGlyph> mSaved = new List<BMGlyph>();

	// Token: 0x04001162 RID: 4450
	private Dictionary<int, BMGlyph> mDict = new Dictionary<int, BMGlyph>();
}
