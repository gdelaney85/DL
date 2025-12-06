using System;
using System.Collections.Generic;

// Token: 0x020002EA RID: 746
[Serializable]
public class BMGlyph
{
	// Token: 0x0600175E RID: 5982 RVA: 0x0005CCA8 File Offset: 0x0005AEA8
	public int GetKerning(int previousChar)
	{
		if (this.kerning != null && previousChar != 0)
		{
			int i = 0;
			int count = this.kerning.Count;
			while (i < count)
			{
				if (this.kerning[i] == previousChar)
				{
					return this.kerning[i + 1];
				}
				i += 2;
			}
		}
		return 0;
	}

	// Token: 0x0600175F RID: 5983 RVA: 0x0005CD08 File Offset: 0x0005AF08
	public void SetKerning(int previousChar, int amount)
	{
		if (this.kerning == null)
		{
			this.kerning = new List<int>();
		}
		for (int i = 0; i < this.kerning.Count; i += 2)
		{
			if (this.kerning[i] == previousChar)
			{
				this.kerning[i + 1] = amount;
				return;
			}
		}
		this.kerning.Add(previousChar);
		this.kerning.Add(amount);
	}

	// Token: 0x06001760 RID: 5984 RVA: 0x0005CD84 File Offset: 0x0005AF84
	public void Trim(int xMin, int yMin, int xMax, int yMax)
	{
		int num = this.x + this.width;
		int num2 = this.y + this.height;
		if (this.x < xMin)
		{
			int num3 = xMin - this.x;
			this.x += num3;
			this.width -= num3;
			this.offsetX += num3;
		}
		if (this.y < yMin)
		{
			int num4 = yMin - this.y;
			this.y += num4;
			this.height -= num4;
			this.offsetY += num4;
		}
		if (num > xMax)
		{
			this.width -= num - xMax;
		}
		if (num2 > yMax)
		{
			this.height -= num2 - yMax;
		}
	}

	// Token: 0x04001163 RID: 4451
	public int index;

	// Token: 0x04001164 RID: 4452
	public int x;

	// Token: 0x04001165 RID: 4453
	public int y;

	// Token: 0x04001166 RID: 4454
	public int width;

	// Token: 0x04001167 RID: 4455
	public int height;

	// Token: 0x04001168 RID: 4456
	public int offsetX;

	// Token: 0x04001169 RID: 4457
	public int offsetY;

	// Token: 0x0400116A RID: 4458
	public int advance;

	// Token: 0x0400116B RID: 4459
	public int channel;

	// Token: 0x0400116C RID: 4460
	public List<int> kerning;
}
