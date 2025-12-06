using System;
using UnityEngine;

// Token: 0x02000429 RID: 1065
[ExecuteInEditMode]
public class SkeletonUtilitySubmeshRenderer : MonoBehaviour
{
	// Token: 0x0600237E RID: 9086 RVA: 0x000AAC68 File Offset: 0x000A8E68
	private void Awake()
	{
		this.cachedRenderer = base.GetComponent<Renderer>();
		this.filter = base.GetComponent<MeshFilter>();
		this.sharedMaterials = new Material[0];
	}

	// Token: 0x0600237F RID: 9087 RVA: 0x000AAC9C File Offset: 0x000A8E9C
	public void SetMesh(Renderer parentRenderer, Mesh mesh, Material mat)
	{
		if (this.cachedRenderer == null)
		{
			return;
		}
		this.cachedRenderer.enabled = true;
		this.filter.sharedMesh = mesh;
		if (this.cachedRenderer.sharedMaterials.Length != parentRenderer.sharedMaterials.Length)
		{
			this.sharedMaterials = parentRenderer.sharedMaterials;
		}
		for (int i = 0; i < this.sharedMaterials.Length; i++)
		{
			if (i == this.submeshIndex)
			{
				this.sharedMaterials[i] = mat;
			}
			else
			{
				this.sharedMaterials[i] = this.hiddenPassMaterial;
			}
		}
		this.cachedRenderer.sharedMaterials = this.sharedMaterials;
	}

	// Token: 0x04001AB0 RID: 6832
	[NonSerialized]
	public Mesh mesh;

	// Token: 0x04001AB1 RID: 6833
	public int submeshIndex;

	// Token: 0x04001AB2 RID: 6834
	public Material hiddenPassMaterial;

	// Token: 0x04001AB3 RID: 6835
	private Renderer cachedRenderer;

	// Token: 0x04001AB4 RID: 6836
	private MeshFilter filter;

	// Token: 0x04001AB5 RID: 6837
	private Material[] sharedMaterials;
}
