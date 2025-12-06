using System;
using UnityEngine;

// Token: 0x02000008 RID: 8
[AddComponentMenu("ControlFreak-Demos-CS/SwipeMenuCS")]
public class SwipeMenuCS : MonoBehaviour
{
	// Token: 0x06000044 RID: 68 RVA: 0x0000456C File Offset: 0x0000276C
	public void Init(int itemCount, int curItem, float windowSize, float dpi, bool cyclical)
	{
		this.complete = false;
		this.justCompleted = false;
		this.pressed = false;
		this.selected = false;
		this.windowSize = Mathf.Max(2f, windowSize);
		this.dpi = Mathf.Max(40f, dpi);
		this.itemCount = Mathf.Max(1, itemCount);
		this.curItem = Mathf.Clamp(curItem, 0, this.itemCount - 1);
		this.displayPos = (this.targetPos = (this.curPos = (float)this.curItem * this.windowSize));
	}

	// Token: 0x06000045 RID: 69 RVA: 0x00004600 File Offset: 0x00002800
	public void SetWindowSize(float windowSize, float dpi)
	{
		if (this.windowSize != windowSize || this.dpi != dpi)
		{
			this.displayPos = (this.targetPos = (float)this.curItem * this.windowSize);
			this.windowSize = windowSize;
			this.dpi = dpi;
			this.pressed = false;
		}
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00004658 File Offset: 0x00002858
	public int GetCurItem()
	{
		return this.curItem;
	}

	// Token: 0x06000047 RID: 71 RVA: 0x00004660 File Offset: 0x00002860
	public bool Completed()
	{
		return this.complete;
	}

	// Token: 0x06000048 RID: 72 RVA: 0x00004668 File Offset: 0x00002868
	public bool JustCompleted()
	{
		return this.justCompleted;
	}

	// Token: 0x06000049 RID: 73 RVA: 0x00004670 File Offset: 0x00002870
	public bool Selected()
	{
		return this.selected;
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00004678 File Offset: 0x00002878
	public bool Pressed()
	{
		return this.pressed;
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00004680 File Offset: 0x00002880
	public float GetTimeSinceSelection()
	{
		return this.timeSinceSelection;
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00004688 File Offset: 0x00002888
	public void OnPress()
	{
		if (this.selected)
		{
			return;
		}
		this.pressed = true;
	}

	// Token: 0x0600004D RID: 77 RVA: 0x000046A0 File Offset: 0x000028A0
	public void OnRelease(float vel)
	{
		if (this.selected)
		{
			return;
		}
		this.pressed = false;
		float num = this.curPos - (float)this.curItem * this.windowSize;
		if (Mathf.Abs(num) > this.windowSize * 0.5f)
		{
			this.curItem = Mathf.RoundToInt(this.curPos / this.windowSize);
		}
		else if (Mathf.Abs(num) > this.minChangeDragInches * this.dpi)
		{
			this.curItem += ((num <= 0f) ? -1 : 1);
		}
		else
		{
			int value = Mathf.FloorToInt(vel / (this.swipeSpeedInchesPerSec * this.dpi));
			this.curItem += Mathf.Clamp(value, -1, 1);
		}
		if (this.cyclical)
		{
			if (this.curItem >= this.itemCount)
			{
				this.curItem %= this.itemCount;
			}
			else if (this.curItem < 0)
			{
				this.curItem = this.curItem % this.itemCount + this.itemCount;
			}
		}
		else
		{
			this.curItem = Mathf.Clamp(this.curItem, 0, this.itemCount - 1);
		}
		this.targetPos = (float)this.curItem * this.windowSize;
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00004800 File Offset: 0x00002A00
	public void OnTap()
	{
		if (this.selected)
		{
			return;
		}
		this.complete = false;
		this.justCompleted = false;
		this.timeSinceSelection = 0f;
		this.selected = true;
		this.pressed = false;
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00004838 File Offset: 0x00002A38
	public void Move(float delta)
	{
		if (this.selected)
		{
			return;
		}
		this.curPos += delta;
	}

	// Token: 0x06000050 RID: 80 RVA: 0x00004854 File Offset: 0x00002A54
	public void UpdateMenu()
	{
		if (this.selected)
		{
			this.justCompleted = false;
			if (!this.complete)
			{
				if (this.timeSinceSelection >= this.completionDuration)
				{
					this.complete = true;
					this.justCompleted = true;
				}
				else
				{
					this.timeSinceSelection += Time.deltaTime;
				}
			}
		}
		if (!this.pressed)
		{
			this.curPos = this.targetPos;
		}
		this.displayPos = Mathf.SmoothDamp(this.displayPos, this.curPos, ref this.dampVel, this.snapBackTime);
	}

	// Token: 0x0400009D RID: 157
	public float snapBackTime = 0.2f;

	// Token: 0x0400009E RID: 158
	public float completionDuration = 1f;

	// Token: 0x0400009F RID: 159
	public bool cyclical = true;

	// Token: 0x040000A0 RID: 160
	private float targetPos;

	// Token: 0x040000A1 RID: 161
	public float swipeSpeedInchesPerSec = 1f;

	// Token: 0x040000A2 RID: 162
	public float minChangeDragInches = 1f;

	// Token: 0x040000A3 RID: 163
	[NonSerialized]
	public float displayPos;

	// Token: 0x040000A4 RID: 164
	[NonSerialized]
	public float windowSize = 100f;

	// Token: 0x040000A5 RID: 165
	[NonSerialized]
	public float curPos;

	// Token: 0x040000A6 RID: 166
	private float dpi = 72f;

	// Token: 0x040000A7 RID: 167
	private float dampVel;

	// Token: 0x040000A8 RID: 168
	[NonSerialized]
	public int curItem;

	// Token: 0x040000A9 RID: 169
	[NonSerialized]
	public int itemCount;

	// Token: 0x040000AA RID: 170
	private bool pressed;

	// Token: 0x040000AB RID: 171
	private bool selected;

	// Token: 0x040000AC RID: 172
	private bool complete;

	// Token: 0x040000AD RID: 173
	private bool justCompleted;

	// Token: 0x040000AE RID: 174
	private float timeSinceSelection;
}
