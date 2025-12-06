using System;

// Token: 0x02000343 RID: 835
[Serializable]
public class UISpriteData
{
	// Token: 0x170003F2 RID: 1010
	// (get) Token: 0x06001C11 RID: 7185 RVA: 0x000828B8 File Offset: 0x00080AB8
	public bool hasBorder
	{
		get
		{
			return (this.borderLeft | this.borderRight | this.borderTop | this.borderBottom) != 0;
		}
	}

	// Token: 0x170003F3 RID: 1011
	// (get) Token: 0x06001C12 RID: 7186 RVA: 0x000828DC File Offset: 0x00080ADC
	public bool hasPadding
	{
		get
		{
			return (this.paddingLeft | this.paddingRight | this.paddingTop | this.paddingBottom) != 0;
		}
	}

	// Token: 0x06001C13 RID: 7187 RVA: 0x00082900 File Offset: 0x00080B00
	public void SetRect(int x, int y, int width, int height)
	{
		this.x = x;
		this.y = y;
		this.width = width;
		this.height = height;
	}

	// Token: 0x06001C14 RID: 7188 RVA: 0x00082920 File Offset: 0x00080B20
	public void SetPadding(int left, int bottom, int right, int top)
	{
		this.paddingLeft = left;
		this.paddingBottom = bottom;
		this.paddingRight = right;
		this.paddingTop = top;
	}

	// Token: 0x06001C15 RID: 7189 RVA: 0x00082940 File Offset: 0x00080B40
	public void SetBorder(int left, int bottom, int right, int top)
	{
		this.borderLeft = left;
		this.borderBottom = bottom;
		this.borderRight = right;
		this.borderTop = top;
	}

	// Token: 0x06001C16 RID: 7190 RVA: 0x00082960 File Offset: 0x00080B60
	public void CopyFrom(UISpriteData sd)
	{
		this.name = sd.name;
		this.x = sd.x;
		this.y = sd.y;
		this.width = sd.width;
		this.height = sd.height;
		this.borderLeft = sd.borderLeft;
		this.borderRight = sd.borderRight;
		this.borderTop = sd.borderTop;
		this.borderBottom = sd.borderBottom;
		this.paddingLeft = sd.paddingLeft;
		this.paddingRight = sd.paddingRight;
		this.paddingTop = sd.paddingTop;
		this.paddingBottom = sd.paddingBottom;
	}

	// Token: 0x06001C17 RID: 7191 RVA: 0x00082A0C File Offset: 0x00080C0C
	public void CopyBorderFrom(UISpriteData sd)
	{
		this.borderLeft = sd.borderLeft;
		this.borderRight = sd.borderRight;
		this.borderTop = sd.borderTop;
		this.borderBottom = sd.borderBottom;
	}

	// Token: 0x040014BA RID: 5306
	public string name = "Sprite";

	// Token: 0x040014BB RID: 5307
	public int x;

	// Token: 0x040014BC RID: 5308
	public int y;

	// Token: 0x040014BD RID: 5309
	public int width;

	// Token: 0x040014BE RID: 5310
	public int height;

	// Token: 0x040014BF RID: 5311
	public int borderLeft;

	// Token: 0x040014C0 RID: 5312
	public int borderRight;

	// Token: 0x040014C1 RID: 5313
	public int borderTop;

	// Token: 0x040014C2 RID: 5314
	public int borderBottom;

	// Token: 0x040014C3 RID: 5315
	public int paddingLeft;

	// Token: 0x040014C4 RID: 5316
	public int paddingRight;

	// Token: 0x040014C5 RID: 5317
	public int paddingTop;

	// Token: 0x040014C6 RID: 5318
	public int paddingBottom;
}
