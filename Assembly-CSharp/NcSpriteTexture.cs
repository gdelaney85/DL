using System;
using UnityEngine;

// Token: 0x02000053 RID: 83
public class NcSpriteTexture : NcEffectBehaviour
{
	// Token: 0x060003E1 RID: 993 RVA: 0x00017E14 File Offset: 0x00016014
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
	}

	// Token: 0x060003E2 RID: 994 RVA: 0x00017E8C File Offset: 0x0001608C
	private void Start()
	{
		this.UpdateSpriteTexture(true);
	}

	// Token: 0x060003E3 RID: 995 RVA: 0x00017E98 File Offset: 0x00016098
	public void SetSpriteFactoryIndex(int nSpriteFactoryIndex, int nFrameIndex, bool bRunImmediate)
	{
		if (this.m_NcSpriteFactoryCom == null)
		{
			if (!this.m_NcSpriteFactoryPrefab || !(this.m_NcSpriteFactoryPrefab.GetComponent<NcSpriteFactory>() != null))
			{
				return;
			}
			this.m_NcSpriteFactoryCom = this.m_NcSpriteFactoryPrefab.GetComponent<NcSpriteFactory>();
		}
		this.m_nSpriteFactoryIndex = nSpriteFactoryIndex;
		if (!this.m_NcSpriteFactoryCom.IsValidFactory())
		{
			return;
		}
		this.m_NcSpriteFrameInfos = this.m_NcSpriteFactoryCom.GetSpriteNode(nSpriteFactoryIndex).m_FrameInfos;
		this.m_nFrameIndex = ((0 > nFrameIndex) ? this.m_nFrameIndex : nFrameIndex);
		this.m_nFrameIndex = ((this.m_NcSpriteFrameInfos.Length != 0 && this.m_NcSpriteFrameInfos.Length > this.m_nFrameIndex) ? this.m_nFrameIndex : 0);
		this.m_fUvScale = this.m_NcSpriteFactoryCom.m_fUvScale;
		if (bRunImmediate)
		{
			this.UpdateSpriteTexture(bRunImmediate);
		}
	}

	// Token: 0x060003E4 RID: 996 RVA: 0x00017F8C File Offset: 0x0001618C
	public void SetShowRate(float fShowRate)
	{
		this.m_fShowRate = fShowRate;
		this.UpdateSpriteTexture(true);
	}

	// Token: 0x060003E5 RID: 997 RVA: 0x00017F9C File Offset: 0x0001619C
	private void UpdateSpriteTexture(bool bShowEffect)
	{
		if (!this.UpdateSpriteMaterial())
		{
			return;
		}
		if (!this.m_NcSpriteFactoryCom.IsValidFactory())
		{
			return;
		}
		if (this.m_NcSpriteFrameInfos.Length == 0)
		{
			this.SetSpriteFactoryIndex(this.m_nSpriteFactoryIndex, this.m_nFrameIndex, false);
		}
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
		NcSpriteFactory.CreatePlane(this.m_MeshFilter, this.m_fUvScale, this.m_NcSpriteFrameInfos[this.m_nFrameIndex], false, this.m_AlignType, this.m_MeshType, this.m_fShowRate);
		NcSpriteFactory.UpdateMeshUVs(this.m_MeshFilter, this.m_NcSpriteFrameInfos[this.m_nFrameIndex].m_TextureUvOffset, this.m_AlignType, this.m_fShowRate);
		if (bShowEffect)
		{
			this.m_EffectObject = this.m_NcSpriteFactoryCom.CreateSpriteEffect(this.m_nSpriteFactoryIndex, base.transform);
		}
	}

	// Token: 0x060003E6 RID: 998 RVA: 0x000180B4 File Offset: 0x000162B4
	public bool UpdateSpriteMaterial()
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
		if (this.m_NcSpriteFactoryCom.m_SpriteType != NcSpriteFactory.SPRITE_TYPE.NcSpriteTexture && this.m_NcSpriteFactoryCom.m_SpriteType != NcSpriteFactory.SPRITE_TYPE.Auto)
		{
			return false;
		}
		base.GetComponent<Renderer>().sharedMaterial = this.m_NcSpriteFactoryPrefab.GetComponent<Renderer>().sharedMaterial;
		return true;
	}

	// Token: 0x060003E7 RID: 999 RVA: 0x000181B0 File Offset: 0x000163B0
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x000181B4 File Offset: 0x000163B4
	public override void OnUpdateToolData()
	{
	}

	// Token: 0x0400050B RID: 1291
	public GameObject m_NcSpriteFactoryPrefab;

	// Token: 0x0400050C RID: 1292
	protected NcSpriteFactory m_NcSpriteFactoryCom;

	// Token: 0x0400050D RID: 1293
	public NcSpriteFactory.NcFrameInfo[] m_NcSpriteFrameInfos;

	// Token: 0x0400050E RID: 1294
	public float m_fUvScale = 1f;

	// Token: 0x0400050F RID: 1295
	public int m_nSpriteFactoryIndex;

	// Token: 0x04000510 RID: 1296
	public int m_nFrameIndex;

	// Token: 0x04000511 RID: 1297
	public NcSpriteFactory.MESH_TYPE m_MeshType;

	// Token: 0x04000512 RID: 1298
	public NcSpriteFactory.ALIGN_TYPE m_AlignType = NcSpriteFactory.ALIGN_TYPE.CENTER;

	// Token: 0x04000513 RID: 1299
	public float m_fShowRate = 1f;

	// Token: 0x04000514 RID: 1300
	protected GameObject m_EffectObject;
}
