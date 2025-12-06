using System;
using UnityEngine;

// Token: 0x02000057 RID: 87
public class NcUvAnimation : NcEffectAniBehaviour
{
	// Token: 0x06000414 RID: 1044 RVA: 0x00018CD4 File Offset: 0x00016ED4
	public void SetFixedTileSize(bool bFixedTileSize)
	{
		this.m_bFixedTileSize = bFixedTileSize;
	}

	// Token: 0x06000415 RID: 1045 RVA: 0x00018CE0 File Offset: 0x00016EE0
	public override int GetAnimationState()
	{
		if (!this.m_bRepeat)
		{
			if (!base.enabled || !NcEffectBehaviour.IsActive(base.gameObject) || !base.IsEndAnimation())
			{
			}
		}
		return -1;
	}

	// Token: 0x06000416 RID: 1046 RVA: 0x00018D28 File Offset: 0x00016F28
	public override void ResetAnimation()
	{
		if (!base.enabled)
		{
			base.enabled = true;
		}
		this.Start();
	}

	// Token: 0x06000417 RID: 1047 RVA: 0x00018D44 File Offset: 0x00016F44
	private void Start()
	{
		this.m_Renderer = base.GetComponent<Renderer>();
		if (this.m_Renderer == null || this.m_Renderer.sharedMaterial == null || this.m_Renderer.sharedMaterial.mainTexture == null)
		{
			base.enabled = false;
		}
		else
		{
			base.GetComponent<Renderer>().material.mainTextureScale = new Vector2(this.m_fTilingX, this.m_fTilingY);
			base.AddRuntimeMaterial(base.GetComponent<Renderer>().material);
			float num = this.m_fOffsetX + this.m_fTilingX;
			this.m_RepeatOffset.x = num - (float)((int)num);
			if (this.m_RepeatOffset.x < 0f)
			{
				this.m_RepeatOffset.x = this.m_RepeatOffset.x + 1f;
			}
			num = this.m_fOffsetY + this.m_fTilingY;
			this.m_RepeatOffset.y = num - (float)((int)num);
			if (this.m_RepeatOffset.y < 0f)
			{
				this.m_RepeatOffset.y = this.m_RepeatOffset.y + 1f;
			}
			this.m_EndOffset.x = 1f - (this.m_fTilingX - (float)((int)this.m_fTilingX) + (float)((this.m_fTilingX - (float)((int)this.m_fTilingX) >= 0f) ? 0 : 1));
			this.m_EndOffset.y = 1f - (this.m_fTilingY - (float)((int)this.m_fTilingY) + (float)((this.m_fTilingY - (float)((int)this.m_fTilingY) >= 0f) ? 0 : 1));
			base.InitAnimationTimer();
		}
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x00018EFC File Offset: 0x000170FC
	private void Update()
	{
		if (this.m_Renderer == null || this.m_Renderer.sharedMaterial == null || this.m_Renderer.sharedMaterial.mainTexture == null)
		{
			return;
		}
		if (this.m_bFixedTileSize)
		{
			if (this.m_fScrollSpeedX != 0f && this.m_OriginalScale.x != 0f)
			{
				this.m_fTilingX = this.m_OriginalTiling.x * (base.transform.lossyScale.x / this.m_OriginalScale.x);
			}
			if (this.m_fScrollSpeedY != 0f && this.m_OriginalScale.y != 0f)
			{
				this.m_fTilingY = this.m_OriginalTiling.y * (base.transform.lossyScale.y / this.m_OriginalScale.y);
			}
			base.GetComponent<Renderer>().material.mainTextureScale = new Vector2(this.m_fTilingX, this.m_fTilingY);
		}
		if (this.m_bUseSmoothDeltaTime)
		{
			this.m_fOffsetX += this.m_Timer.GetSmoothDeltaTime() * this.m_fScrollSpeedX;
			this.m_fOffsetY += this.m_Timer.GetSmoothDeltaTime() * this.m_fScrollSpeedY;
		}
		else
		{
			this.m_fOffsetX += this.m_Timer.GetDeltaTime() * this.m_fScrollSpeedX;
			this.m_fOffsetY += this.m_Timer.GetDeltaTime() * this.m_fScrollSpeedY;
		}
		bool flag = false;
		if (!this.m_bRepeat)
		{
			this.m_RepeatOffset.x = this.m_RepeatOffset.x + this.m_Timer.GetDeltaTime() * this.m_fScrollSpeedX;
			if (this.m_RepeatOffset.x < 0f || 1f < this.m_RepeatOffset.x)
			{
				this.m_fOffsetX = this.m_EndOffset.x;
				base.enabled = false;
				flag = true;
			}
			this.m_RepeatOffset.y = this.m_RepeatOffset.y + this.m_Timer.GetDeltaTime() * this.m_fScrollSpeedY;
			if (this.m_RepeatOffset.y < 0f || 1f < this.m_RepeatOffset.y)
			{
				this.m_fOffsetY = this.m_EndOffset.y;
				base.enabled = false;
				flag = true;
			}
		}
		this.m_Renderer.material.mainTextureOffset = new Vector2(this.m_fOffsetX, this.m_fOffsetY);
		if (flag)
		{
			base.OnEndAnimation();
			if (this.m_bAutoDestruct)
			{
				UnityEngine.Object.DestroyObject(base.gameObject);
			}
		}
	}

	// Token: 0x06000419 RID: 1049 RVA: 0x000191D0 File Offset: 0x000173D0
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
		this.m_fScrollSpeedX *= fSpeedRate;
		this.m_fScrollSpeedY *= fSpeedRate;
	}

	// Token: 0x0600041A RID: 1050 RVA: 0x000191F0 File Offset: 0x000173F0
	public override void OnUpdateToolData()
	{
		this.m_OriginalScale = base.transform.lossyScale;
		this.m_OriginalTiling.x = this.m_fTilingX;
		this.m_OriginalTiling.y = this.m_fTilingY;
	}

	// Token: 0x0400052A RID: 1322
	public float m_fScrollSpeedX = 1f;

	// Token: 0x0400052B RID: 1323
	public float m_fScrollSpeedY;

	// Token: 0x0400052C RID: 1324
	public float m_fTilingX = 1f;

	// Token: 0x0400052D RID: 1325
	public float m_fTilingY = 1f;

	// Token: 0x0400052E RID: 1326
	public float m_fOffsetX;

	// Token: 0x0400052F RID: 1327
	public float m_fOffsetY;

	// Token: 0x04000530 RID: 1328
	public bool m_bUseSmoothDeltaTime;

	// Token: 0x04000531 RID: 1329
	public bool m_bFixedTileSize;

	// Token: 0x04000532 RID: 1330
	public bool m_bRepeat = true;

	// Token: 0x04000533 RID: 1331
	public bool m_bAutoDestruct;

	// Token: 0x04000534 RID: 1332
	protected Vector3 m_OriginalScale = default(Vector3);

	// Token: 0x04000535 RID: 1333
	protected Vector2 m_OriginalTiling = default(Vector2);

	// Token: 0x04000536 RID: 1334
	protected Vector2 m_EndOffset = default(Vector2);

	// Token: 0x04000537 RID: 1335
	protected Vector2 m_RepeatOffset = default(Vector2);

	// Token: 0x04000538 RID: 1336
	protected Renderer m_Renderer;
}
