using System;
using UnityEngine;

// Token: 0x02000A4E RID: 2638
public class AnimatedSprite : MonoBehaviour
{
	// Token: 0x06004DC5 RID: 19909 RVA: 0x0015D45C File Offset: 0x0015B65C
	private void Start()
	{
		this.StartAnimation();
	}

	// Token: 0x06004DC6 RID: 19910 RVA: 0x0015D464 File Offset: 0x0015B664
	private void Update()
	{
		if (this._animationStarted)
		{
			this._frameTime += Time.deltaTime;
			if (this._frameTime > this.TimePerFrame)
			{
				this._frameCounter = (this._frameCounter + 1) % this.NumberOfFrames;
				this.SetUVForFrame(this._frameCounter);
				this._frameTime = 0f;
			}
		}
	}

	// Token: 0x06004DC7 RID: 19911 RVA: 0x0015D4CC File Offset: 0x0015B6CC
	public void StartAnimation()
	{
		this._frameCounter = 0;
		this._frameTime = 0f;
		this._animationStarted = true;
		this.SetUVForFrame(0);
	}

	// Token: 0x06004DC8 RID: 19912 RVA: 0x0015D4FC File Offset: 0x0015B6FC
	private void SetUVForFrame(int frame)
	{
		int num = this._frameCounter % this.FramesPerRow;
		int num2 = this._frameCounter / this.FramesPerRow;
		Rect uvRect = new Rect((float)num * this.UVSize.x, 1f - (float)(num2 + 1) * this.UVSize.y, this.UVSize.x, this.UVSize.y);
		base.GetComponent<UITexture>().uvRect = uvRect;
	}

	// Token: 0x04003CF9 RID: 15609
	public int NumberOfFrames;

	// Token: 0x04003CFA RID: 15610
	public float TimePerFrame;

	// Token: 0x04003CFB RID: 15611
	public int FramesPerRow;

	// Token: 0x04003CFC RID: 15612
	public Vector2 UVSize;

	// Token: 0x04003CFD RID: 15613
	private int _frameCounter;

	// Token: 0x04003CFE RID: 15614
	private bool _animationStarted;

	// Token: 0x04003CFF RID: 15615
	private float _frameTime;
}
