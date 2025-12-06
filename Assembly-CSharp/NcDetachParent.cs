using System;
using UnityEngine;

// Token: 0x0200003A RID: 58
public class NcDetachParent : NcEffectBehaviour
{
	// Token: 0x0600030F RID: 783 RVA: 0x00012064 File Offset: 0x00010264
	public void SetDestroyValue(bool bParentHideToStart, bool bStartDisableEmit, float fSmoothDestroyTime, bool bSmoothHide, bool bMeshFilterOnlySmoothHide)
	{
		this.m_bParentHideToStartDestroy = bParentHideToStart;
		this.m_bDisableEmit = bStartDisableEmit;
		this.m_bSmoothHide = bSmoothHide;
		this.m_fSmoothDestroyTime = fSmoothDestroyTime;
		this.m_bMeshFilterOnlySmoothHide = bMeshFilterOnlySmoothHide;
	}

	// Token: 0x06000310 RID: 784 RVA: 0x0001208C File Offset: 0x0001028C
	protected override void OnDestroy()
	{
		if (this.m_ncDetachObject != null)
		{
			UnityEngine.Object.Destroy(this.m_ncDetachObject);
		}
		base.OnDestroy();
	}

	// Token: 0x06000311 RID: 785 RVA: 0x000120BC File Offset: 0x000102BC
	private void Update()
	{
		if (!this.m_bStartDetach)
		{
			this.m_bStartDetach = true;
			if (base.transform.parent != null)
			{
				this.m_ParentGameObject = base.transform.parent.gameObject;
				this.m_ncDetachObject = NcDetachObject.Create(this.m_ParentGameObject, base.transform.gameObject);
			}
			GameObject rootInstanceEffect = NcEffectBehaviour.GetRootInstanceEffect();
			if (this.m_bFollowParentTransform)
			{
				this.m_OriginalPos.SetLocalTransform(base.transform);
				base.ChangeParent(rootInstanceEffect.transform, base.transform, false, null);
				this.m_OriginalPos.CopyToLocalTransform(base.transform);
			}
			else
			{
				base.ChangeParent(rootInstanceEffect.transform, base.transform, false, null);
			}
			if (!this.m_bParentHideToStartDestroy)
			{
				this.StartDestroy();
			}
		}
		if (0f < this.m_fStartDestroyTime)
		{
			if (0f < this.m_fSmoothDestroyTime)
			{
				if (this.m_bSmoothHide)
				{
					float num = 1f - (NcEffectBehaviour.GetEngineTime() - this.m_fStartDestroyTime) / this.m_fSmoothDestroyTime;
					if (num < 0f)
					{
						num = 0f;
					}
					if (this.m_bMeshFilterOnlySmoothHide)
					{
						MeshFilter[] componentsInChildren = base.transform.GetComponentsInChildren<MeshFilter>(true);
						for (int i = 0; i < componentsInChildren.Length; i++)
						{
							Color[] array = componentsInChildren[i].mesh.colors;
							if (array.Length == 0)
							{
								array = new Color[componentsInChildren[i].mesh.vertices.Length];
								for (int j = 0; j < array.Length; j++)
								{
									array[j] = Color.white;
								}
							}
							for (int k = 0; k < array.Length; k++)
							{
								Color color = array[k];
								color.a = Mathf.Min(color.a, num);
								array[k] = color;
							}
							componentsInChildren[i].mesh.colors = array;
						}
					}
					else
					{
						foreach (Renderer renderer in base.transform.GetComponentsInChildren<Renderer>(true))
						{
							string materialColorName = NcEffectBehaviour.GetMaterialColorName(renderer.sharedMaterial);
							if (materialColorName != null)
							{
								Color color2 = renderer.material.GetColor(materialColorName);
								color2.a = Mathf.Min(color2.a, num);
								renderer.material.SetColor(materialColorName, color2);
							}
						}
					}
				}
				if (this.m_fStartDestroyTime + this.m_fSmoothDestroyTime < NcEffectBehaviour.GetEngineTime())
				{
					UnityEngine.Object.Destroy(base.gameObject);
				}
			}
		}
		else if (this.m_bParentHideToStartDestroy && (this.m_ParentGameObject == null || !NcEffectBehaviour.IsActive(this.m_ParentGameObject)))
		{
			this.StartDestroy();
		}
		if (this.m_bFollowParentTransform && this.m_ParentGameObject != null && this.m_ParentGameObject.transform != null)
		{
			NcTransformTool ncTransformTool = new NcTransformTool();
			ncTransformTool.SetTransform(this.m_OriginalPos);
			ncTransformTool.AddTransform(this.m_ParentGameObject.transform);
			ncTransformTool.CopyToLocalTransform(base.transform);
		}
	}

	// Token: 0x06000312 RID: 786 RVA: 0x0001240C File Offset: 0x0001060C
	private void StartDestroy()
	{
		this.m_fStartDestroyTime = NcEffectBehaviour.GetEngineTime();
		if (this.m_bDisableEmit)
		{
			base.DisableEmit();
		}
	}

	// Token: 0x06000313 RID: 787 RVA: 0x0001242C File Offset: 0x0001062C
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
		this.m_fSmoothDestroyTime /= fSpeedRate;
	}

	// Token: 0x040003E8 RID: 1000
	public bool m_bFollowParentTransform = true;

	// Token: 0x040003E9 RID: 1001
	public bool m_bParentHideToStartDestroy = true;

	// Token: 0x040003EA RID: 1002
	public float m_fSmoothDestroyTime = 2f;

	// Token: 0x040003EB RID: 1003
	public bool m_bDisableEmit = true;

	// Token: 0x040003EC RID: 1004
	public bool m_bSmoothHide = true;

	// Token: 0x040003ED RID: 1005
	public bool m_bMeshFilterOnlySmoothHide;

	// Token: 0x040003EE RID: 1006
	protected bool m_bStartDetach;

	// Token: 0x040003EF RID: 1007
	protected float m_fStartDestroyTime;

	// Token: 0x040003F0 RID: 1008
	protected GameObject m_ParentGameObject;

	// Token: 0x040003F1 RID: 1009
	protected NcDetachObject m_ncDetachObject;

	// Token: 0x040003F2 RID: 1010
	protected NcTransformTool m_OriginalPos = new NcTransformTool();
}
