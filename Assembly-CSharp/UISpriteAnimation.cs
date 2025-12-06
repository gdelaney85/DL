using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000342 RID: 834
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Sprite Animation")]
[RequireComponent(typeof(UISprite))]
public class UISpriteAnimation : MonoBehaviour
{
	// Token: 0x170003ED RID: 1005
	// (get) Token: 0x06001C02 RID: 7170 RVA: 0x000825DC File Offset: 0x000807DC
	public int frames
	{
		get
		{
			return this.mSpriteNames.Count;
		}
	}

	// Token: 0x170003EE RID: 1006
	// (get) Token: 0x06001C03 RID: 7171 RVA: 0x000825EC File Offset: 0x000807EC
	// (set) Token: 0x06001C04 RID: 7172 RVA: 0x000825F4 File Offset: 0x000807F4
	public int framesPerSecond
	{
		get
		{
			return this.mFPS;
		}
		set
		{
			this.mFPS = value;
		}
	}

	// Token: 0x170003EF RID: 1007
	// (get) Token: 0x06001C05 RID: 7173 RVA: 0x00082600 File Offset: 0x00080800
	// (set) Token: 0x06001C06 RID: 7174 RVA: 0x00082608 File Offset: 0x00080808
	public string namePrefix
	{
		get
		{
			return this.mPrefix;
		}
		set
		{
			if (this.mPrefix != value)
			{
				this.mPrefix = value;
				this.RebuildSpriteList();
			}
		}
	}

	// Token: 0x170003F0 RID: 1008
	// (get) Token: 0x06001C07 RID: 7175 RVA: 0x00082628 File Offset: 0x00080828
	// (set) Token: 0x06001C08 RID: 7176 RVA: 0x00082630 File Offset: 0x00080830
	public bool loop
	{
		get
		{
			return this.mLoop;
		}
		set
		{
			this.mLoop = value;
		}
	}

	// Token: 0x170003F1 RID: 1009
	// (get) Token: 0x06001C09 RID: 7177 RVA: 0x0008263C File Offset: 0x0008083C
	public bool isPlaying
	{
		get
		{
			return this.mActive;
		}
	}

	// Token: 0x06001C0A RID: 7178 RVA: 0x00082644 File Offset: 0x00080844
	protected virtual void Start()
	{
		this.RebuildSpriteList();
	}

	// Token: 0x06001C0B RID: 7179 RVA: 0x0008264C File Offset: 0x0008084C
	protected virtual void Update()
	{
		if (this.mActive && this.mSpriteNames.Count > 1 && Application.isPlaying && this.mFPS > 0)
		{
			this.mDelta += RealTime.deltaTime;
			float num = 1f / (float)this.mFPS;
			if (num < this.mDelta)
			{
				this.mDelta = ((num <= 0f) ? 0f : (this.mDelta - num));
				if (++this.mIndex >= this.mSpriteNames.Count)
				{
					this.mIndex = 0;
					this.mActive = this.mLoop;
				}
				if (this.mActive)
				{
					this.mSprite.spriteName = this.mSpriteNames[this.mIndex];
					if (this.mSnap)
					{
						this.mSprite.MakePixelPerfect();
					}
				}
			}
		}
	}

	// Token: 0x06001C0C RID: 7180 RVA: 0x0008274C File Offset: 0x0008094C
	public void RebuildSpriteList()
	{
		if (this.mSprite == null)
		{
			this.mSprite = base.GetComponent<UISprite>();
		}
		this.mSpriteNames.Clear();
		if (this.mSprite != null && this.mSprite.atlas != null)
		{
			List<UISpriteData> spriteList = this.mSprite.atlas.spriteList;
			int i = 0;
			int count = spriteList.Count;
			while (i < count)
			{
				UISpriteData uispriteData = spriteList[i];
				if (string.IsNullOrEmpty(this.mPrefix) || uispriteData.name.StartsWith(this.mPrefix))
				{
					this.mSpriteNames.Add(uispriteData.name);
				}
				i++;
			}
			this.mSpriteNames.Sort();
		}
	}

	// Token: 0x06001C0D RID: 7181 RVA: 0x0008281C File Offset: 0x00080A1C
	public void Play()
	{
		this.mActive = true;
	}

	// Token: 0x06001C0E RID: 7182 RVA: 0x00082828 File Offset: 0x00080A28
	public void Pause()
	{
		this.mActive = false;
	}

	// Token: 0x06001C0F RID: 7183 RVA: 0x00082834 File Offset: 0x00080A34
	public void ResetToBeginning()
	{
		this.mActive = true;
		this.mIndex = 0;
		if (this.mSprite != null && this.mSpriteNames.Count > 0)
		{
			this.mSprite.spriteName = this.mSpriteNames[this.mIndex];
			if (this.mSnap)
			{
				this.mSprite.MakePixelPerfect();
			}
		}
	}

	// Token: 0x040014B1 RID: 5297
	[SerializeField]
	[HideInInspector]
	protected int mFPS = 30;

	// Token: 0x040014B2 RID: 5298
	[SerializeField]
	[HideInInspector]
	protected string mPrefix = string.Empty;

	// Token: 0x040014B3 RID: 5299
	[SerializeField]
	[HideInInspector]
	protected bool mLoop = true;

	// Token: 0x040014B4 RID: 5300
	[HideInInspector]
	[SerializeField]
	protected bool mSnap = true;

	// Token: 0x040014B5 RID: 5301
	protected UISprite mSprite;

	// Token: 0x040014B6 RID: 5302
	protected float mDelta;

	// Token: 0x040014B7 RID: 5303
	protected int mIndex;

	// Token: 0x040014B8 RID: 5304
	protected bool mActive = true;

	// Token: 0x040014B9 RID: 5305
	protected List<string> mSpriteNames = new List<string>();
}
