using System;
using UnityEngine;

// Token: 0x02000321 RID: 801
public class UI2DSpriteAnimation : MonoBehaviour
{
	// Token: 0x17000359 RID: 857
	// (get) Token: 0x06001A32 RID: 6706 RVA: 0x000731DC File Offset: 0x000713DC
	public bool isPlaying
	{
		get
		{
			return base.enabled;
		}
	}

	// Token: 0x1700035A RID: 858
	// (get) Token: 0x06001A33 RID: 6707 RVA: 0x000731E4 File Offset: 0x000713E4
	// (set) Token: 0x06001A34 RID: 6708 RVA: 0x000731EC File Offset: 0x000713EC
	public int framesPerSecond
	{
		get
		{
			return this.framerate;
		}
		set
		{
			this.framerate = value;
		}
	}

	// Token: 0x06001A35 RID: 6709 RVA: 0x000731F8 File Offset: 0x000713F8
	public void Play()
	{
		if (this.frames != null && this.frames.Length > 0)
		{
			if (!base.enabled && !this.loop)
			{
				int num = (this.framerate <= 0) ? (this.mIndex - 1) : (this.mIndex + 1);
				if (num < 0 || num >= this.frames.Length)
				{
					this.mIndex = ((this.framerate >= 0) ? 0 : (this.frames.Length - 1));
				}
			}
			base.enabled = true;
			this.UpdateSprite();
		}
	}

	// Token: 0x06001A36 RID: 6710 RVA: 0x0007329C File Offset: 0x0007149C
	public void Pause()
	{
		base.enabled = false;
	}

	// Token: 0x06001A37 RID: 6711 RVA: 0x000732A8 File Offset: 0x000714A8
	public void ResetToBeginning()
	{
		this.mIndex = ((this.framerate >= 0) ? 0 : (this.frames.Length - 1));
		this.UpdateSprite();
	}

	// Token: 0x06001A38 RID: 6712 RVA: 0x000732E0 File Offset: 0x000714E0
	private void Start()
	{
		this.Play();
	}

	// Token: 0x06001A39 RID: 6713 RVA: 0x000732E8 File Offset: 0x000714E8
	private void Update()
	{
		if (this.frames == null || this.frames.Length == 0)
		{
			base.enabled = false;
		}
		else if (this.framerate != 0)
		{
			float num = (!this.ignoreTimeScale) ? Time.time : RealTime.time;
			if (this.mUpdate < num)
			{
				this.mUpdate = num;
				int num2 = (this.framerate <= 0) ? (this.mIndex - 1) : (this.mIndex + 1);
				if (!this.loop && (num2 < 0 || num2 >= this.frames.Length))
				{
					base.enabled = false;
					return;
				}
				this.mIndex = NGUIMath.RepeatIndex(num2, this.frames.Length);
				this.UpdateSprite();
			}
		}
	}

	// Token: 0x06001A3A RID: 6714 RVA: 0x000733B8 File Offset: 0x000715B8
	private void UpdateSprite()
	{
		if (this.mUnitySprite == null && this.mNguiSprite == null)
		{
			this.mUnitySprite = base.GetComponent<SpriteRenderer>();
			this.mNguiSprite = base.GetComponent<UI2DSprite>();
			if (this.mUnitySprite == null && this.mNguiSprite == null)
			{
				base.enabled = false;
				return;
			}
		}
		float num = (!this.ignoreTimeScale) ? Time.time : RealTime.time;
		if (this.framerate != 0)
		{
			this.mUpdate = num + Mathf.Abs(1f / (float)this.framerate);
		}
		if (this.mUnitySprite != null)
		{
			this.mUnitySprite.sprite = this.frames[this.mIndex];
		}
		else if (this.mNguiSprite != null)
		{
			this.mNguiSprite.nextSprite = this.frames[this.mIndex];
		}
	}

	// Token: 0x04001317 RID: 4887
	[SerializeField]
	protected int framerate = 20;

	// Token: 0x04001318 RID: 4888
	public bool ignoreTimeScale = true;

	// Token: 0x04001319 RID: 4889
	public bool loop = true;

	// Token: 0x0400131A RID: 4890
	public Sprite[] frames;

	// Token: 0x0400131B RID: 4891
	private SpriteRenderer mUnitySprite;

	// Token: 0x0400131C RID: 4892
	private UI2DSprite mNguiSprite;

	// Token: 0x0400131D RID: 4893
	private int mIndex;

	// Token: 0x0400131E RID: 4894
	private float mUpdate;
}
