using System;
using UnityEngine;

// Token: 0x02000054 RID: 84
public class NcTilingTexture : NcEffectBehaviour
{
	// Token: 0x060003EA RID: 1002 RVA: 0x00018200 File Offset: 0x00016400
	private void Start()
	{
		if (base.GetComponent<Renderer>() != null && base.GetComponent<Renderer>().material != null)
		{
			base.GetComponent<Renderer>().material.mainTextureScale = new Vector2(this.m_fTilingX, this.m_fTilingY);
			base.GetComponent<Renderer>().material.mainTextureOffset = new Vector2(this.m_fOffsetX, this.m_fOffsetY);
			base.AddRuntimeMaterial(base.GetComponent<Renderer>().material);
		}
	}

	// Token: 0x060003EB RID: 1003 RVA: 0x00018288 File Offset: 0x00016488
	private void Update()
	{
		if (this.m_bFixedTileSize)
		{
			if (this.m_OriginalScale.x != 0f)
			{
				this.m_fTilingX = this.m_OriginalTiling.x * (base.transform.lossyScale.x / this.m_OriginalScale.x);
			}
			if (this.m_OriginalScale.y != 0f)
			{
				this.m_fTilingY = this.m_OriginalTiling.y * (base.transform.lossyScale.y / this.m_OriginalScale.y);
			}
			base.GetComponent<Renderer>().material.mainTextureScale = new Vector2(this.m_fTilingX, this.m_fTilingY);
		}
	}

	// Token: 0x060003EC RID: 1004 RVA: 0x00018350 File Offset: 0x00016550
	public override void OnUpdateToolData()
	{
		this.m_OriginalScale = base.transform.lossyScale;
		this.m_OriginalTiling.x = this.m_fTilingX;
		this.m_OriginalTiling.y = this.m_fTilingY;
	}

	// Token: 0x04000515 RID: 1301
	public float m_fTilingX = 2f;

	// Token: 0x04000516 RID: 1302
	public float m_fTilingY = 2f;

	// Token: 0x04000517 RID: 1303
	public float m_fOffsetX;

	// Token: 0x04000518 RID: 1304
	public float m_fOffsetY;

	// Token: 0x04000519 RID: 1305
	public bool m_bFixedTileSize;

	// Token: 0x0400051A RID: 1306
	protected Vector3 m_OriginalScale = default(Vector3);

	// Token: 0x0400051B RID: 1307
	protected Vector2 m_OriginalTiling = default(Vector2);
}
