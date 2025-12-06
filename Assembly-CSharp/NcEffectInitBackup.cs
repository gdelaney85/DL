using System;
using UnityEngine;

// Token: 0x02000040 RID: 64
public class NcEffectInitBackup
{
	// Token: 0x0600034E RID: 846 RVA: 0x00013104 File Offset: 0x00011304
	public void BackupTransform(Transform targetTrans)
	{
		this.m_Transform = targetTrans;
		this.m_NcTansform = new NcTransformTool(this.m_Transform);
	}

	// Token: 0x0600034F RID: 847 RVA: 0x00013120 File Offset: 0x00011320
	public void RestoreTransform()
	{
		this.m_NcTansform.CopyToLocalTransform(this.m_Transform);
	}

	// Token: 0x06000350 RID: 848 RVA: 0x00013134 File Offset: 0x00011334
	public void BackupMaterialColor(GameObject targetObj, bool bRecursively)
	{
		if (targetObj == null)
		{
			return;
		}
		if (bRecursively)
		{
			this.m_SavedMaterialColor = NcEffectInitBackup.SAVE_TYPE.RECURSIVELY;
		}
		else
		{
			this.m_SavedMaterialColor = NcEffectInitBackup.SAVE_TYPE.ONE;
		}
		Transform transform = targetObj.transform;
		if (this.m_SavedMaterialColor == NcEffectInitBackup.SAVE_TYPE.RECURSIVELY)
		{
			this.m_MaterialColorRenderers = transform.GetComponentsInChildren<Renderer>(true);
			this.m_MaterialColorColorNames = new string[this.m_MaterialColorRenderers.Length];
			this.m_MaterialColorSaveValues = new Vector4[this.m_MaterialColorRenderers.Length];
			for (int i = 0; i < this.m_MaterialColorRenderers.Length; i++)
			{
				Renderer renderer = this.m_MaterialColorRenderers[i];
				this.m_MaterialColorColorNames[i] = NcEffectInitBackup.GetMaterialColorName(renderer.sharedMaterial);
				if (this.m_MaterialColorColorNames[i] != null)
				{
					this.m_MaterialColorSaveValues[i] = renderer.material.GetColor(this.m_MaterialColorColorNames[i]);
				}
			}
		}
		else
		{
			this.m_MaterialColorRenderer = transform.GetComponent<Renderer>();
			if (this.m_MaterialColorRenderer != null)
			{
				this.m_MaterialColorColorName = NcEffectInitBackup.GetMaterialColorName(this.m_MaterialColorRenderer.sharedMaterial);
				if (this.m_MaterialColorColorName != null)
				{
					this.m_MaterialColorSaveValue = this.m_MaterialColorRenderer.material.GetColor(this.m_MaterialColorColorName);
				}
			}
		}
	}

	// Token: 0x06000351 RID: 849 RVA: 0x0001327C File Offset: 0x0001147C
	public void RestoreMaterialColor()
	{
		if (this.m_SavedMaterialColor == NcEffectInitBackup.SAVE_TYPE.NONE)
		{
			return;
		}
		if (this.m_SavedMaterialColor == NcEffectInitBackup.SAVE_TYPE.RECURSIVELY)
		{
			for (int i = 0; i < this.m_MaterialColorRenderers.Length; i++)
			{
				if (this.m_MaterialColorRenderers[i] != null && this.m_MaterialColorColorNames[i] != null)
				{
					this.m_MaterialColorRenderers[i].material.SetColor(this.m_MaterialColorColorNames[i], this.m_MaterialColorSaveValues[i]);
				}
			}
		}
		else if (this.m_MaterialColorRenderers != null)
		{
			this.m_MaterialColorColorName = NcEffectInitBackup.GetMaterialColorName(this.m_MaterialColorRenderer.sharedMaterial);
			if (this.m_MaterialColorColorName != null)
			{
				this.m_MaterialColorRenderer.material.SetColor(this.m_MaterialColorColorName, this.m_MaterialColorSaveValue);
			}
		}
	}

	// Token: 0x06000352 RID: 850 RVA: 0x0001335C File Offset: 0x0001155C
	public void BackupUvAnimation(NcUvAnimation uvAniCom)
	{
		if (uvAniCom == null)
		{
			return;
		}
		this.m_NcUvAnimation = uvAniCom;
		this.m_UvAniSaveValue = new Vector2(this.m_NcUvAnimation.m_fScrollSpeedX, this.m_NcUvAnimation.m_fScrollSpeedY);
	}

	// Token: 0x06000353 RID: 851 RVA: 0x00013394 File Offset: 0x00011594
	public void RestoreUvAnimation()
	{
		if (this.m_NcUvAnimation == null)
		{
			return;
		}
		this.m_NcUvAnimation.m_fScrollSpeedX = this.m_UvAniSaveValue.x;
		this.m_NcUvAnimation.m_fScrollSpeedY = this.m_UvAniSaveValue.y;
	}

	// Token: 0x06000354 RID: 852 RVA: 0x000133E0 File Offset: 0x000115E0
	public void BackupMeshColor(GameObject targetObj, bool bRecursively)
	{
		if (targetObj == null)
		{
			return;
		}
		if (bRecursively)
		{
			this.m_SavedMeshColor = NcEffectInitBackup.SAVE_TYPE.RECURSIVELY;
		}
		else
		{
			this.m_SavedMeshColor = NcEffectInitBackup.SAVE_TYPE.ONE;
		}
		if (this.m_SavedMeshColor == NcEffectInitBackup.SAVE_TYPE.RECURSIVELY)
		{
			this.m_MeshColorMeshFilters = targetObj.GetComponentsInChildren<MeshFilter>(true);
			this.m_MeshColorSaveValues = new Vector4[this.m_MeshColorMeshFilters.Length];
			if (this.m_MeshColorMeshFilters == null || this.m_MeshColorMeshFilters.Length < 0)
			{
				return;
			}
			for (int i = 0; i < this.m_MeshColorMeshFilters.Length; i++)
			{
				this.m_MeshColorSaveValues[i] = this.GetMeshColor(this.m_MeshColorMeshFilters[i]);
			}
		}
		else
		{
			this.m_MeshColorMeshFilter = targetObj.GetComponent<MeshFilter>();
			this.m_MeshColorSaveValue = this.GetMeshColor(this.m_MeshColorMeshFilter);
		}
	}

	// Token: 0x06000355 RID: 853 RVA: 0x000134C0 File Offset: 0x000116C0
	public void RestoreMeshColor()
	{
		if (this.m_SavedMeshColor == NcEffectInitBackup.SAVE_TYPE.NONE)
		{
			return;
		}
		if (this.m_SavedMeshColor == NcEffectInitBackup.SAVE_TYPE.RECURSIVELY)
		{
			if (this.m_MeshColorMeshFilters == null || this.m_MeshColorMeshFilters.Length < 0)
			{
				return;
			}
			for (int i = 0; i < this.m_MeshColorMeshFilters.Length; i++)
			{
				this.SetMeshColor(this.m_MeshColorMeshFilters[i], this.m_MeshColorSaveValues[i]);
			}
		}
		else
		{
			this.SetMeshColor(this.m_MeshColorMeshFilter, this.m_MeshColorSaveValue);
		}
	}

	// Token: 0x06000356 RID: 854 RVA: 0x00013558 File Offset: 0x00011758
	protected Color GetMeshColor(MeshFilter mFilter)
	{
		if (mFilter == null || mFilter.mesh == null)
		{
			return Color.white;
		}
		Color[] array = mFilter.mesh.colors;
		if (array.Length == 0)
		{
			array = new Color[mFilter.mesh.vertices.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Color.white;
			}
			mFilter.mesh.colors = array;
			return Color.white;
		}
		return array[0];
	}

	// Token: 0x06000357 RID: 855 RVA: 0x000135F4 File Offset: 0x000117F4
	protected void SetMeshColor(MeshFilter mFilter, Color tarColor)
	{
		if (mFilter == null || mFilter.mesh == null)
		{
			return;
		}
		Color[] array = mFilter.mesh.colors;
		if (array.Length == 0)
		{
			array = new Color[mFilter.mesh.vertices.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Color.white;
			}
		}
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = tarColor;
		}
		mFilter.mesh.colors = array;
	}

	// Token: 0x06000358 RID: 856 RVA: 0x00013698 File Offset: 0x00011898
	protected static string GetMaterialColorName(Material mat)
	{
		string[] array = new string[]
		{
			"_Color",
			"_TintColor",
			"_EmisColor"
		};
		if (mat != null)
		{
			foreach (string text in array)
			{
				if (mat.HasProperty(text))
				{
					return text;
				}
			}
		}
		return null;
	}

	// Token: 0x0400040A RID: 1034
	protected NcEffectInitBackup.SAVE_TYPE m_SavedMaterialColor;

	// Token: 0x0400040B RID: 1035
	protected Renderer m_MaterialColorRenderer;

	// Token: 0x0400040C RID: 1036
	protected string m_MaterialColorColorName;

	// Token: 0x0400040D RID: 1037
	protected Vector4 m_MaterialColorSaveValue;

	// Token: 0x0400040E RID: 1038
	protected Renderer[] m_MaterialColorRenderers;

	// Token: 0x0400040F RID: 1039
	protected string[] m_MaterialColorColorNames;

	// Token: 0x04000410 RID: 1040
	protected Vector4[] m_MaterialColorSaveValues;

	// Token: 0x04000411 RID: 1041
	protected NcEffectInitBackup.SAVE_TYPE m_SavedMeshColor;

	// Token: 0x04000412 RID: 1042
	protected MeshFilter m_MeshColorMeshFilter;

	// Token: 0x04000413 RID: 1043
	protected Vector4 m_MeshColorSaveValue;

	// Token: 0x04000414 RID: 1044
	protected MeshFilter[] m_MeshColorMeshFilters;

	// Token: 0x04000415 RID: 1045
	protected Vector4[] m_MeshColorSaveValues;

	// Token: 0x04000416 RID: 1046
	protected NcUvAnimation m_NcUvAnimation;

	// Token: 0x04000417 RID: 1047
	protected Vector2 m_UvAniSaveValue;

	// Token: 0x04000418 RID: 1048
	protected Transform m_Transform;

	// Token: 0x04000419 RID: 1049
	protected NcTransformTool m_NcTansform;

	// Token: 0x02000041 RID: 65
	protected enum SAVE_TYPE
	{
		// Token: 0x0400041B RID: 1051
		NONE,
		// Token: 0x0400041C RID: 1052
		ONE,
		// Token: 0x0400041D RID: 1053
		RECURSIVELY
	}
}
