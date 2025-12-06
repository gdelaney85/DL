using System;
using UnityEngine;

// Token: 0x02000049 RID: 73
public class NcSpriteAnimation : NcEffectAniBehaviour
{
	// Token: 0x0600039C RID: 924 RVA: 0x00015980 File Offset: 0x00013B80
	public override int GetAnimationState()
	{
		if (!base.enabled || !NcEffectBehaviour.IsActive(base.gameObject))
		{
			return -1;
		}
		if (this.m_fStartTime == 0f || !base.IsEndAnimation())
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x0600039D RID: 925 RVA: 0x000159C8 File Offset: 0x00013BC8
	public float GetDurationTime()
	{
		return (float)((this.m_PlayMode != NcSpriteAnimation.PLAYMODE.PINGPONG) ? this.m_nFrameCount : (this.m_nFrameCount * 2 - 1)) / this.m_fFps;
	}

	// Token: 0x0600039E RID: 926 RVA: 0x000159F4 File Offset: 0x00013BF4
	public int GetShowIndex()
	{
		return this.m_nLastIndex + this.m_nStartFrame;
	}

	// Token: 0x0600039F RID: 927 RVA: 0x00015A04 File Offset: 0x00013C04
	public void SetBreakLoop()
	{
		this.m_bBreakLoop = true;
	}

	// Token: 0x060003A0 RID: 928 RVA: 0x00015A10 File Offset: 0x00013C10
	public bool IsInPartLoop()
	{
		return this.m_bInPartLoop;
	}

	// Token: 0x060003A1 RID: 929 RVA: 0x00015A18 File Offset: 0x00013C18
	public override void ResetAnimation()
	{
		this.m_nLastIndex = -1;
		this.m_nLastSeqIndex = -1;
		if (!base.enabled)
		{
			base.enabled = true;
		}
		this.Start();
	}

	// Token: 0x060003A2 RID: 930 RVA: 0x00015A4C File Offset: 0x00013C4C
	public void SetSelectFrame(int nSelFrame)
	{
		this.m_nSelectFrame = nSelFrame;
		this.SetIndex(this.m_nSelectFrame);
	}

	// Token: 0x060003A3 RID: 931 RVA: 0x00015A64 File Offset: 0x00013C64
	public bool IsEmptyFrame()
	{
		return this.m_NcSpriteFrameInfos[this.m_nSelectFrame].m_bEmptyFrame;
	}

	// Token: 0x060003A4 RID: 932 RVA: 0x00015A78 File Offset: 0x00013C78
	public int GetMaxFrameCount()
	{
		if (this.m_TextureType == NcSpriteAnimation.TEXTURE_TYPE.TileTexture)
		{
			return this.m_nTilingX * this.m_nTilingY;
		}
		return this.m_NcSpriteFrameInfos.Length;
	}

	// Token: 0x060003A5 RID: 933 RVA: 0x00015A9C File Offset: 0x00013C9C
	public int GetValidFrameCount()
	{
		if (this.m_TextureType == NcSpriteAnimation.TEXTURE_TYPE.TileTexture)
		{
			return this.m_nTilingX * this.m_nTilingY - this.m_nStartFrame;
		}
		return this.m_NcSpriteFrameInfos.Length - this.m_nStartFrame;
	}

	// Token: 0x060003A6 RID: 934 RVA: 0x00015AD0 File Offset: 0x00013CD0
	private void Awake()
	{
		if (this.m_NcSpriteFactoryPrefab == null && base.gameObject.GetComponent<NcSpriteFactory>() != null)
		{
			this.m_NcSpriteFactoryPrefab = base.gameObject;
		}
		if (this.m_NcSpriteFactoryPrefab && this.m_NcSpriteFactoryPrefab.GetComponent<NcSpriteFactory>() != null)
		{
			this.m_NcSpriteFactoryCom = this.m_NcSpriteFactoryPrefab.GetComponent<NcSpriteFactory>();
		}
		if (this.m_MeshFilter == null && base.gameObject.GetComponent<MeshFilter>() != null)
		{
			this.m_MeshFilter = base.gameObject.GetComponent<MeshFilter>();
		}
		if (this.m_nLoopFrameCount == 0)
		{
			this.m_nLoopFrameCount = this.m_nFrameCount - this.m_nLoopStartFrame;
		}
		this.m_Renderer = base.GetComponent<Renderer>();
	}

	// Token: 0x060003A7 RID: 935 RVA: 0x00015BAC File Offset: 0x00013DAC
	private void ResetLocalValue()
	{
		this.m_size = new Vector2(1f / (float)this.m_nTilingX, 1f / (float)this.m_nTilingY);
		this.m_Renderer = base.GetComponent<Renderer>();
		this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
		this.m_nFrameCount = ((this.m_nFrameCount > 0) ? this.m_nFrameCount : (this.m_nTilingX * this.m_nTilingY));
		this.m_nLastIndex = -999;
		this.m_nLastSeqIndex = -1;
		this.m_bInPartLoop = false;
		this.m_bBreakLoop = false;
	}

	// Token: 0x060003A8 RID: 936 RVA: 0x00015C40 File Offset: 0x00013E40
	private void Start()
	{
		this.ResetLocalValue();
		if (this.m_Renderer == null)
		{
			base.enabled = false;
			return;
		}
		if (this.m_PlayMode == NcSpriteAnimation.PLAYMODE.SELECT)
		{
			this.SetIndex(this.m_nSelectFrame);
		}
		else
		{
			if (0f < this.m_fDelayTime)
			{
				this.m_Renderer.enabled = false;
				return;
			}
			if (this.m_PlayMode == NcSpriteAnimation.PLAYMODE.RANDOM)
			{
				this.SetIndex(UnityEngine.Random.Range(0, this.m_nFrameCount - 1));
			}
			else
			{
				base.InitAnimationTimer();
				if (this.m_bLoopRandom)
				{
					this.m_Timer.Reset(UnityEngine.Random.value);
				}
				this.SetIndex(0);
			}
		}
	}

	// Token: 0x060003A9 RID: 937 RVA: 0x00015CF4 File Offset: 0x00013EF4
	private void Update()
	{
		if (this.m_PlayMode == NcSpriteAnimation.PLAYMODE.SELECT)
		{
			return;
		}
		if (this.m_Renderer == null || this.m_nTilingX * this.m_nTilingY == 0)
		{
			return;
		}
		if (this.m_fDelayTime != 0f)
		{
			if (NcEffectBehaviour.GetEngineTime() < this.m_fStartTime + this.m_fDelayTime)
			{
				return;
			}
			this.m_fDelayTime = 0f;
			base.InitAnimationTimer();
			this.m_Renderer.enabled = true;
		}
		if (this.m_PlayMode != NcSpriteAnimation.PLAYMODE.RANDOM)
		{
			int num = (int)(this.m_Timer.GetTime() * this.m_fFps);
			if (num == 0 && this.m_NcSpriteFactoryCom != null)
			{
				this.m_NcSpriteFactoryCom.OnAnimationStartFrame(this);
			}
			if (this.m_NcSpriteFactoryCom != null && this.m_nFrameCount <= 0)
			{
				this.m_NcSpriteFactoryCom.OnAnimationLastFrame(this, 0);
			}
			else
			{
				if (((this.m_PlayMode != NcSpriteAnimation.PLAYMODE.PINGPONG) ? this.m_nFrameCount : (this.m_nFrameCount * 2 - 1)) <= num)
				{
					if (!this.m_bLoop)
					{
						if (this.m_NcSpriteFactoryCom != null && this.m_NcSpriteFactoryCom.OnAnimationLastFrame(this, 1))
						{
							return;
						}
						this.UpdateEndAnimation();
						return;
					}
					else if (this.m_PlayMode == NcSpriteAnimation.PLAYMODE.PINGPONG)
					{
						if (this.m_NcSpriteFactoryCom != null && num % (this.m_nFrameCount * 2 - 2) == 1 && this.m_NcSpriteFactoryCom.OnAnimationLastFrame(this, num / (this.m_nFrameCount * 2 - 1)))
						{
							return;
						}
					}
					else if (this.m_NcSpriteFactoryCom != null && num % this.m_nFrameCount == 0 && this.m_NcSpriteFactoryCom.OnAnimationLastFrame(this, num / this.m_nFrameCount))
					{
						return;
					}
				}
				this.SetIndex(num);
			}
		}
	}

	// Token: 0x060003AA RID: 938 RVA: 0x00015ED8 File Offset: 0x000140D8
	public void SetSpriteFactoryIndex(int nSpriteFactoryIndex, bool bRunImmediate)
	{
		if (this.m_NcSpriteFactoryCom == null)
		{
			if (!this.m_NcSpriteFactoryPrefab || !(this.m_NcSpriteFactoryPrefab.GetComponent<NcSpriteFactory>() != null))
			{
				return;
			}
			this.m_NcSpriteFactoryCom = this.m_NcSpriteFactoryPrefab.GetComponent<NcSpriteFactory>();
		}
		NcSpriteFactory.NcSpriteNode spriteNode = this.m_NcSpriteFactoryCom.GetSpriteNode(nSpriteFactoryIndex);
		this.m_bBuildSpriteObj = false;
		this.m_bAutoDestruct = false;
		this.m_fUvScale = this.m_NcSpriteFactoryCom.m_fUvScale;
		this.m_nSpriteFactoryIndex = nSpriteFactoryIndex;
		this.m_nStartFrame = 0;
		this.m_nFrameCount = spriteNode.m_nFrameCount;
		this.m_fFps = spriteNode.m_fFps;
		this.m_bLoop = spriteNode.m_bLoop;
		this.m_nLoopStartFrame = spriteNode.m_nLoopStartFrame;
		this.m_nLoopFrameCount = spriteNode.m_nLoopFrameCount;
		this.m_nLoopingCount = spriteNode.m_nLoopingCount;
		this.m_NcSpriteFrameInfos = spriteNode.m_FrameInfos;
		this.ResetLocalValue();
	}

	// Token: 0x060003AB RID: 939 RVA: 0x00015FC8 File Offset: 0x000141C8
	public void SetShowRate(float fShowRate)
	{
		this.m_fShowRate = fShowRate;
		this.UpdateSpriteTexture(this.m_nLastIndex, true);
	}

	// Token: 0x060003AC RID: 940 RVA: 0x00015FE0 File Offset: 0x000141E0
	private int GetPartLoopFrameIndex(int nSeqIndex)
	{
		if (nSeqIndex < 0)
		{
			return -1;
		}
		int num = nSeqIndex - this.m_nLoopStartFrame;
		if (num < 0)
		{
			return nSeqIndex;
		}
		int num2 = num / this.m_nLoopFrameCount;
		if (this.m_nLoopingCount == 0 || num2 < this.m_nLoopingCount)
		{
			return num % this.m_nLoopFrameCount + this.m_nLoopStartFrame;
		}
		return num - this.m_nLoopFrameCount * (this.m_nLoopingCount - 1) + this.m_nLoopStartFrame;
	}

	// Token: 0x060003AD RID: 941 RVA: 0x00016050 File Offset: 0x00014250
	private int GetPartLoopCount(int nSeqIndex)
	{
		if (nSeqIndex < 0)
		{
			return -1;
		}
		int num = nSeqIndex - this.m_nLoopStartFrame;
		if (num < 0)
		{
			return -1;
		}
		int num2 = num / this.m_nLoopFrameCount;
		if (this.m_nLoopingCount == 0 || num2 < this.m_nLoopingCount)
		{
			return num2;
		}
		return this.m_nLoopingCount;
	}

	// Token: 0x060003AE RID: 942 RVA: 0x000160A0 File Offset: 0x000142A0
	private int CalcPartLoopInfo(int nSeqIndex, ref int nLoopCount)
	{
		if (this.m_nLoopFrameCount <= 0)
		{
			return 0;
		}
		if (this.m_bBreakLoop)
		{
			nLoopCount = this.GetPartLoopCount(nSeqIndex);
			this.UpdateEndAnimation();
			this.m_bBreakLoop = false;
			return this.m_nLoopStartFrame + this.m_nLoopFrameCount;
		}
		if (nSeqIndex < this.m_nLoopStartFrame)
		{
			return nSeqIndex;
		}
		this.m_bInPartLoop = true;
		int partLoopCount = this.GetPartLoopCount(this.m_nLastSeqIndex);
		int num = this.GetPartLoopFrameIndex(nSeqIndex);
		nLoopCount = this.GetPartLoopCount(nSeqIndex);
		int num2 = 0;
		int i = partLoopCount;
		while (i < Mathf.Min(nLoopCount, this.m_nLoopFrameCount - 1))
		{
			if (base.transform.parent != null)
			{
				base.transform.parent.SendMessage("OnSpriteAnimationLoopStart", nLoopCount, SendMessageOptions.DontRequireReceiver);
			}
			i++;
			num2++;
		}
		if (0 < this.m_nLoopingCount && this.m_nLoopingCount <= nLoopCount)
		{
			this.m_bInPartLoop = false;
			if (base.transform.parent != null)
			{
				base.transform.parent.SendMessage("OnSpriteAnimationLoopEnd", nLoopCount, SendMessageOptions.DontRequireReceiver);
			}
			if (this.m_nFrameCount <= num)
			{
				num = this.m_nFrameCount - 1;
				this.UpdateEndAnimation();
			}
		}
		return num;
	}

	// Token: 0x060003AF RID: 943 RVA: 0x000161E8 File Offset: 0x000143E8
	private void UpdateEndAnimation()
	{
		base.enabled = false;
		base.OnEndAnimation();
		if (this.m_bAutoDestruct)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x060003B0 RID: 944 RVA: 0x00016210 File Offset: 0x00014410
	private void SetIndex(int nSeqIndex)
	{
		if (this.m_Renderer != null)
		{
			this.m_nLastSeqIndex = nSeqIndex;
			int num = nSeqIndex;
			int nLoopCount = nSeqIndex / this.m_nFrameCount;
			switch (this.m_PlayMode)
			{
			case NcSpriteAnimation.PLAYMODE.DEFAULT:
				if (this.m_bLoop)
				{
					num = this.CalcPartLoopInfo(nSeqIndex, ref nLoopCount) % this.m_nFrameCount;
				}
				else
				{
					num = nSeqIndex % this.m_nFrameCount;
				}
				break;
			case NcSpriteAnimation.PLAYMODE.INVERSE:
				num = this.m_nFrameCount - num % this.m_nFrameCount - 1;
				break;
			case NcSpriteAnimation.PLAYMODE.PINGPONG:
				nLoopCount = num / (this.m_nFrameCount * 2 - ((num != 0) ? 2 : 1));
				num %= this.m_nFrameCount * 2 - ((num != 0) ? 2 : 1);
				if (this.m_nFrameCount <= num)
				{
					num = this.m_nFrameCount - num % this.m_nFrameCount - 2;
				}
				break;
			case NcSpriteAnimation.PLAYMODE.SELECT:
				num = nSeqIndex % this.m_nFrameCount;
				break;
			}
			if (num == this.m_nLastIndex)
			{
				return;
			}
			if (this.m_TextureType == NcSpriteAnimation.TEXTURE_TYPE.TileTexture)
			{
				int num2 = (num + this.m_nStartFrame) % this.m_nTilingX;
				int num3 = (num + this.m_nStartFrame) / this.m_nTilingX;
				Vector2 mainTextureOffset = new Vector2((float)num2 * this.m_size.x, 1f - this.m_size.y - (float)num3 * this.m_size.y);
				if (!this.UpdateMeshUVsByTileTexture(new Rect(mainTextureOffset.x, mainTextureOffset.y, this.m_size.x, this.m_size.y)))
				{
					this.m_Renderer.material.mainTextureOffset = mainTextureOffset;
					this.m_Renderer.material.mainTextureScale = this.m_size;
					base.AddRuntimeMaterial(this.m_Renderer.material);
				}
			}
			else if (this.m_TextureType == NcSpriteAnimation.TEXTURE_TYPE.TrimTexture)
			{
				this.UpdateSpriteTexture(num, true);
			}
			else if (this.m_TextureType == NcSpriteAnimation.TEXTURE_TYPE.SpriteFactory)
			{
				this.UpdateFactoryTexture(num, true);
			}
			if (this.m_NcSpriteFactoryCom != null)
			{
				this.m_NcSpriteFactoryCom.OnAnimationChangingFrame(this, this.m_nLastIndex, num, nLoopCount);
			}
			this.m_nLastIndex = num;
		}
	}

	// Token: 0x060003B1 RID: 945 RVA: 0x00016454 File Offset: 0x00014654
	private void UpdateSpriteTexture(int nSelIndex, bool bShowEffect)
	{
		nSelIndex += this.m_nStartFrame;
		if (this.m_NcSpriteFrameInfos == null || nSelIndex < 0 || this.m_NcSpriteFrameInfos.Length <= nSelIndex)
		{
			return;
		}
		this.CreateBuiltInPlane(nSelIndex);
		this.UpdateBuiltInPlane(nSelIndex);
	}

	// Token: 0x060003B2 RID: 946 RVA: 0x00016490 File Offset: 0x00014690
	private void UpdateFactoryTexture(int nSelIndex, bool bShowEffect)
	{
		nSelIndex += this.m_nStartFrame;
		if (this.m_NcSpriteFrameInfos == null || nSelIndex < 0 || this.m_NcSpriteFrameInfos.Length <= nSelIndex)
		{
			return;
		}
		if (!this.UpdateFactoryMaterial())
		{
			return;
		}
		if (!this.m_NcSpriteFactoryCom.IsValidFactory())
		{
			return;
		}
		this.CreateBuiltInPlane(nSelIndex);
		this.UpdateBuiltInPlane(nSelIndex);
	}

	// Token: 0x060003B3 RID: 947 RVA: 0x000164F4 File Offset: 0x000146F4
	public bool UpdateFactoryMaterial()
	{
		if (this.m_NcSpriteFactoryPrefab == null)
		{
			return false;
		}
		if (this.m_NcSpriteFactoryPrefab.GetComponent<Renderer>() == null || this.m_NcSpriteFactoryPrefab.GetComponent<Renderer>().sharedMaterial == null || this.m_NcSpriteFactoryPrefab.GetComponent<Renderer>().sharedMaterial.mainTexture == null)
		{
			return false;
		}
		if (base.GetComponent<Renderer>() == null)
		{
			return false;
		}
		if (this.m_NcSpriteFactoryCom == null)
		{
			return false;
		}
		if (this.m_nSpriteFactoryIndex < 0 || this.m_NcSpriteFactoryCom.GetSpriteNodeCount() <= this.m_nSpriteFactoryIndex)
		{
			return false;
		}
		if (this.m_NcSpriteFactoryCom.m_SpriteType != NcSpriteFactory.SPRITE_TYPE.NcSpriteAnimation && this.m_NcSpriteFactoryCom.m_SpriteType != NcSpriteFactory.SPRITE_TYPE.Auto)
		{
			return false;
		}
		base.GetComponent<Renderer>().sharedMaterial = this.m_NcSpriteFactoryPrefab.GetComponent<Renderer>().sharedMaterial;
		return true;
	}

	// Token: 0x060003B4 RID: 948 RVA: 0x000165F4 File Offset: 0x000147F4
	private void CreateBuiltInPlane(int nSelIndex)
	{
		if (this.m_bCreateBuiltInPlane)
		{
			return;
		}
		this.m_bCreateBuiltInPlane = true;
		if (this.m_MeshFilter == null)
		{
			if (base.gameObject.GetComponent<MeshFilter>() != null)
			{
				this.m_MeshFilter = base.gameObject.GetComponent<MeshFilter>();
			}
			else
			{
				this.m_MeshFilter = base.gameObject.AddComponent<MeshFilter>();
			}
		}
		NcSpriteFactory.CreatePlane(this.m_MeshFilter, this.m_fUvScale, this.m_NcSpriteFrameInfos[nSelIndex], this.m_TextureType != NcSpriteAnimation.TEXTURE_TYPE.TileTexture && this.m_bTrimCenterAlign, this.m_AlignType, this.m_MeshType, this.m_fShowRate);
	}

	// Token: 0x060003B5 RID: 949 RVA: 0x000166A4 File Offset: 0x000148A4
	private void UpdateBuiltInPlane(int nSelIndex)
	{
		NcSpriteFactory.UpdatePlane(this.m_MeshFilter, this.m_fUvScale, this.m_NcSpriteFrameInfos[nSelIndex], this.m_TextureType != NcSpriteAnimation.TEXTURE_TYPE.TileTexture && this.m_bTrimCenterAlign, this.m_AlignType, this.m_fShowRate);
		NcSpriteFactory.UpdateMeshUVs(this.m_MeshFilter, this.m_NcSpriteFrameInfos[nSelIndex].m_TextureUvOffset, this.m_AlignType, this.m_fShowRate);
	}

	// Token: 0x060003B6 RID: 950 RVA: 0x00016714 File Offset: 0x00014914
	private bool UpdateMeshUVsByTileTexture(Rect uv)
	{
		if (this.m_MeshFilter != null && this.m_MeshUVsByTileTexture == null)
		{
			return false;
		}
		if (this.m_MeshFilter == null)
		{
			this.m_MeshFilter = (MeshFilter)base.gameObject.GetComponent(typeof(MeshFilter));
		}
		if (this.m_MeshFilter == null || this.m_MeshFilter.sharedMesh == null)
		{
			return false;
		}
		if (this.m_MeshUVsByTileTexture == null)
		{
			for (int i = 0; i < this.m_MeshFilter.sharedMesh.uv.Length; i++)
			{
				if (this.m_MeshFilter.sharedMesh.uv[i].x != 0f && this.m_MeshFilter.sharedMesh.uv[i].x != 1f)
				{
					return false;
				}
				if (this.m_MeshFilter.sharedMesh.uv[i].y != 0f && this.m_MeshFilter.sharedMesh.uv[i].y != 1f)
				{
					return false;
				}
			}
			this.m_MeshUVsByTileTexture = this.m_MeshFilter.sharedMesh.uv;
		}
		Vector2[] array = new Vector2[this.m_MeshUVsByTileTexture.Length];
		for (int j = 0; j < this.m_MeshUVsByTileTexture.Length; j++)
		{
			if (this.m_MeshUVsByTileTexture[j].x == 0f)
			{
				array[j].x = uv.x;
			}
			if (this.m_MeshUVsByTileTexture[j].y == 0f)
			{
				array[j].y = uv.y;
			}
			if (this.m_MeshUVsByTileTexture[j].x == 1f)
			{
				array[j].x = uv.x + uv.width;
			}
			if (this.m_MeshUVsByTileTexture[j].y == 1f)
			{
				array[j].y = uv.y + uv.height;
			}
		}
		this.m_MeshFilter.mesh.uv = array;
		return true;
	}

	// Token: 0x060003B7 RID: 951 RVA: 0x00016978 File Offset: 0x00014B78
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
		this.m_fDelayTime *= fSpeedRate;
		this.m_fFps *= fSpeedRate;
	}

	// Token: 0x0400048E RID: 1166
	public NcSpriteAnimation.TEXTURE_TYPE m_TextureType;

	// Token: 0x0400048F RID: 1167
	public NcSpriteAnimation.PLAYMODE m_PlayMode;

	// Token: 0x04000490 RID: 1168
	public float m_fDelayTime;

	// Token: 0x04000491 RID: 1169
	public int m_nStartFrame;

	// Token: 0x04000492 RID: 1170
	public int m_nFrameCount;

	// Token: 0x04000493 RID: 1171
	public int m_nSelectFrame;

	// Token: 0x04000494 RID: 1172
	public bool m_bLoop = true;

	// Token: 0x04000495 RID: 1173
	public int m_nLoopStartFrame;

	// Token: 0x04000496 RID: 1174
	public int m_nLoopFrameCount;

	// Token: 0x04000497 RID: 1175
	public int m_nLoopingCount;

	// Token: 0x04000498 RID: 1176
	public bool m_bLoopRandom;

	// Token: 0x04000499 RID: 1177
	public bool m_bAutoDestruct;

	// Token: 0x0400049A RID: 1178
	public float m_fFps = 10f;

	// Token: 0x0400049B RID: 1179
	public int m_nTilingX = 2;

	// Token: 0x0400049C RID: 1180
	public int m_nTilingY = 2;

	// Token: 0x0400049D RID: 1181
	public GameObject m_NcSpriteFactoryPrefab;

	// Token: 0x0400049E RID: 1182
	protected NcSpriteFactory m_NcSpriteFactoryCom;

	// Token: 0x0400049F RID: 1183
	public NcSpriteFactory.NcFrameInfo[] m_NcSpriteFrameInfos;

	// Token: 0x040004A0 RID: 1184
	public float m_fUvScale = 1f;

	// Token: 0x040004A1 RID: 1185
	public int m_nSpriteFactoryIndex;

	// Token: 0x040004A2 RID: 1186
	public NcSpriteFactory.MESH_TYPE m_MeshType;

	// Token: 0x040004A3 RID: 1187
	public NcSpriteFactory.ALIGN_TYPE m_AlignType = NcSpriteFactory.ALIGN_TYPE.CENTER;

	// Token: 0x040004A4 RID: 1188
	public float m_fShowRate = 1f;

	// Token: 0x040004A5 RID: 1189
	public bool m_bTrimCenterAlign;

	// Token: 0x040004A6 RID: 1190
	protected bool m_bCreateBuiltInPlane;

	// Token: 0x040004A7 RID: 1191
	[HideInInspector]
	public bool m_bBuildSpriteObj;

	// Token: 0x040004A8 RID: 1192
	[HideInInspector]
	public bool m_bNeedRebuildAlphaChannel;

	// Token: 0x040004A9 RID: 1193
	[HideInInspector]
	public AnimationCurve m_curveAlphaWeight;

	// Token: 0x040004AA RID: 1194
	protected Vector2 m_size;

	// Token: 0x040004AB RID: 1195
	protected Renderer m_Renderer;

	// Token: 0x040004AC RID: 1196
	protected float m_fStartTime;

	// Token: 0x040004AD RID: 1197
	protected int m_nLastIndex = -999;

	// Token: 0x040004AE RID: 1198
	protected int m_nLastSeqIndex = -1;

	// Token: 0x040004AF RID: 1199
	protected bool m_bInPartLoop;

	// Token: 0x040004B0 RID: 1200
	protected bool m_bBreakLoop;

	// Token: 0x040004B1 RID: 1201
	protected Vector2[] m_MeshUVsByTileTexture;

	// Token: 0x0200004A RID: 74
	public enum TEXTURE_TYPE
	{
		// Token: 0x040004B3 RID: 1203
		TileTexture,
		// Token: 0x040004B4 RID: 1204
		TrimTexture,
		// Token: 0x040004B5 RID: 1205
		SpriteFactory
	}

	// Token: 0x0200004B RID: 75
	public enum PLAYMODE
	{
		// Token: 0x040004B7 RID: 1207
		DEFAULT,
		// Token: 0x040004B8 RID: 1208
		INVERSE,
		// Token: 0x040004B9 RID: 1209
		PINGPONG,
		// Token: 0x040004BA RID: 1210
		RANDOM,
		// Token: 0x040004BB RID: 1211
		SELECT
	}
}
