using System;
using UnityEngine;

// Token: 0x020002EB RID: 747
[Serializable]
public class BMSymbol
{
	// Token: 0x170002CE RID: 718
	// (get) Token: 0x06001762 RID: 5986 RVA: 0x0005CE64 File Offset: 0x0005B064
	public int length
	{
		get
		{
			if (this.mLength == 0)
			{
				this.mLength = this.sequence.Length;
			}
			return this.mLength;
		}
	}

	// Token: 0x170002CF RID: 719
	// (get) Token: 0x06001763 RID: 5987 RVA: 0x0005CE94 File Offset: 0x0005B094
	public int offsetX
	{
		get
		{
			return this.mOffsetX;
		}
	}

	// Token: 0x170002D0 RID: 720
	// (get) Token: 0x06001764 RID: 5988 RVA: 0x0005CE9C File Offset: 0x0005B09C
	public int offsetY
	{
		get
		{
			return this.mOffsetY;
		}
	}

	// Token: 0x170002D1 RID: 721
	// (get) Token: 0x06001765 RID: 5989 RVA: 0x0005CEA4 File Offset: 0x0005B0A4
	public int width
	{
		get
		{
			return this.mWidth;
		}
	}

	// Token: 0x170002D2 RID: 722
	// (get) Token: 0x06001766 RID: 5990 RVA: 0x0005CEAC File Offset: 0x0005B0AC
	public int height
	{
		get
		{
			return this.mHeight;
		}
	}

	// Token: 0x170002D3 RID: 723
	// (get) Token: 0x06001767 RID: 5991 RVA: 0x0005CEB4 File Offset: 0x0005B0B4
	public int advance
	{
		get
		{
			return this.mAdvance;
		}
	}

	// Token: 0x170002D4 RID: 724
	// (get) Token: 0x06001768 RID: 5992 RVA: 0x0005CEBC File Offset: 0x0005B0BC
	public Rect uvRect
	{
		get
		{
			return this.mUV;
		}
	}

	// Token: 0x06001769 RID: 5993 RVA: 0x0005CEC4 File Offset: 0x0005B0C4
	public void MarkAsChanged()
	{
		this.mIsValid = false;
	}

	// Token: 0x0600176A RID: 5994 RVA: 0x0005CED0 File Offset: 0x0005B0D0
	public bool Validate(UIAtlas atlas)
	{
		if (atlas == null)
		{
			return false;
		}
		if (!this.mIsValid)
		{
			if (string.IsNullOrEmpty(this.spriteName))
			{
				return false;
			}
			this.mSprite = ((!(atlas != null)) ? null : atlas.GetSprite(this.spriteName));
			if (this.mSprite != null)
			{
				Texture texture = atlas.texture;
				if (texture == null)
				{
					this.mSprite = null;
				}
				else
				{
					this.mUV = new Rect((float)this.mSprite.x, (float)this.mSprite.y, (float)this.mSprite.width, (float)this.mSprite.height);
					this.mUV = NGUIMath.ConvertToTexCoords(this.mUV, texture.width, texture.height);
					this.mOffsetX = this.mSprite.paddingLeft;
					this.mOffsetY = this.mSprite.paddingTop;
					this.mWidth = this.mSprite.width;
					this.mHeight = this.mSprite.height;
					this.mAdvance = this.mSprite.width + (this.mSprite.paddingLeft + this.mSprite.paddingRight);
					this.mIsValid = true;
				}
			}
		}
		return this.mSprite != null;
	}

	// Token: 0x0400116D RID: 4461
	public string sequence;

	// Token: 0x0400116E RID: 4462
	public string spriteName;

	// Token: 0x0400116F RID: 4463
	private UISpriteData mSprite;

	// Token: 0x04001170 RID: 4464
	private bool mIsValid;

	// Token: 0x04001171 RID: 4465
	private int mLength;

	// Token: 0x04001172 RID: 4466
	private int mOffsetX;

	// Token: 0x04001173 RID: 4467
	private int mOffsetY;

	// Token: 0x04001174 RID: 4468
	private int mWidth;

	// Token: 0x04001175 RID: 4469
	private int mHeight;

	// Token: 0x04001176 RID: 4470
	private int mAdvance;

	// Token: 0x04001177 RID: 4471
	private Rect mUV;
}
