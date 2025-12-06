using System;
using UnityEngine;

// Token: 0x0200002E RID: 46
public class NcAutoDestruct : NcEffectBehaviour
{
	// Token: 0x060002C6 RID: 710 RVA: 0x0000FD50 File Offset: 0x0000DF50
	public static NcAutoDestruct CreateAutoDestruct(GameObject baseGameObject, float fLifeTime, float fDestroyTime, bool bSmoothHide, bool bMeshFilterOnlySmoothHide)
	{
		NcAutoDestruct ncAutoDestruct = baseGameObject.AddComponent<NcAutoDestruct>();
		ncAutoDestruct.m_fLifeTime = fLifeTime;
		ncAutoDestruct.m_fSmoothDestroyTime = fDestroyTime;
		ncAutoDestruct.m_bSmoothHide = bSmoothHide;
		ncAutoDestruct.m_bMeshFilterOnlySmoothHide = bMeshFilterOnlySmoothHide;
		if (NcEffectBehaviour.IsActive(baseGameObject))
		{
			ncAutoDestruct.Start();
			ncAutoDestruct.Update();
		}
		return ncAutoDestruct;
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x0000FD9C File Offset: 0x0000DF9C
	private void Awake()
	{
		this.m_bEndNcCurveAnimation = false;
		this.m_fStartTime = 0f;
		this.m_NcCurveAnimation = null;
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x0000FDB8 File Offset: 0x0000DFB8
	private void Start()
	{
		this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
		if (this.m_bEndNcCurveAnimation)
		{
			this.m_NcCurveAnimation = base.GetComponent<NcCurveAnimation>();
		}
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x0000FDE8 File Offset: 0x0000DFE8
	private void Update()
	{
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
					this.AutoDestruct();
				}
			}
		}
		else
		{
			if (0f < this.m_fStartTime && this.m_fStartTime + this.m_fLifeTime <= NcEffectBehaviour.GetEngineTime())
			{
				this.StartDestroy();
			}
			if (this.m_bEndNcCurveAnimation && this.m_NcCurveAnimation != null && 1f <= this.m_NcCurveAnimation.GetElapsedRate())
			{
				this.StartDestroy();
			}
		}
	}

	// Token: 0x060002CA RID: 714 RVA: 0x00010030 File Offset: 0x0000E230
	private void FixedUpdate()
	{
		if (0f < this.m_fStartDestroyTime)
		{
			return;
		}
		bool flag = false;
		if (this.m_CollisionType == NcAutoDestruct.CollisionType.NONE)
		{
			return;
		}
		if (this.m_CollisionType == NcAutoDestruct.CollisionType.COLLISION)
		{
			if (Physics.CheckSphere(base.transform.position, this.m_fCollisionRadius, this.m_CollisionLayer))
			{
				flag = true;
			}
		}
		else if (this.m_CollisionType == NcAutoDestruct.CollisionType.WORLD_Y && base.transform.position.y <= this.m_fDestructPosY)
		{
			flag = true;
		}
		if (flag)
		{
			this.StartDestroy();
		}
	}

	// Token: 0x060002CB RID: 715 RVA: 0x000100D0 File Offset: 0x0000E2D0
	private void StartDestroy()
	{
		if (this.m_fSmoothDestroyTime <= 0f)
		{
			this.AutoDestruct();
		}
		else
		{
			this.m_fStartDestroyTime = NcEffectBehaviour.GetEngineTime();
			if (this.m_bDisableEmit)
			{
				base.DisableEmit();
			}
		}
	}

	// Token: 0x060002CC RID: 716 RVA: 0x0001010C File Offset: 0x0000E30C
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
		this.m_fLifeTime /= fSpeedRate;
		this.m_fSmoothDestroyTime /= fSpeedRate;
	}

	// Token: 0x060002CD RID: 717 RVA: 0x0001012C File Offset: 0x0000E32C
	public override void OnSetReplayState()
	{
		base.OnSetReplayState();
		if (0f < this.m_fSmoothDestroyTime && this.m_bSmoothHide)
		{
			this.m_NcEffectInitBackup = new NcEffectInitBackup();
			if (this.m_bMeshFilterOnlySmoothHide)
			{
				this.m_NcEffectInitBackup.BackupMeshColor(base.gameObject, true);
			}
			else
			{
				this.m_NcEffectInitBackup.BackupMaterialColor(base.gameObject, true);
			}
		}
	}

	// Token: 0x060002CE RID: 718 RVA: 0x0001019C File Offset: 0x0000E39C
	public override void OnResetReplayStage(bool bClearOldParticle)
	{
		base.OnResetReplayStage(bClearOldParticle);
		this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
		this.m_fStartDestroyTime = 0f;
		if (0f < this.m_fSmoothDestroyTime && this.m_bSmoothHide && this.m_NcEffectInitBackup != null)
		{
			if (this.m_bMeshFilterOnlySmoothHide)
			{
				this.m_NcEffectInitBackup.RestoreMeshColor();
			}
			else
			{
				this.m_NcEffectInitBackup.RestoreMaterialColor();
			}
		}
	}

	// Token: 0x060002CF RID: 719 RVA: 0x00010214 File Offset: 0x0000E414
	private void AutoDestruct()
	{
		if (this.m_bReplayState)
		{
			NcEffectBehaviour.SetActiveRecursively(base.gameObject, false);
		}
		else
		{
			UnityEngine.Object.DestroyObject(base.gameObject);
		}
	}

	// Token: 0x0400038B RID: 907
	public float m_fLifeTime = 2f;

	// Token: 0x0400038C RID: 908
	public float m_fSmoothDestroyTime;

	// Token: 0x0400038D RID: 909
	public bool m_bDisableEmit = true;

	// Token: 0x0400038E RID: 910
	public bool m_bSmoothHide = true;

	// Token: 0x0400038F RID: 911
	public bool m_bMeshFilterOnlySmoothHide;

	// Token: 0x04000390 RID: 912
	protected bool m_bEndNcCurveAnimation;

	// Token: 0x04000391 RID: 913
	public NcAutoDestruct.CollisionType m_CollisionType;

	// Token: 0x04000392 RID: 914
	public LayerMask m_CollisionLayer = -1;

	// Token: 0x04000393 RID: 915
	public float m_fCollisionRadius = 0.3f;

	// Token: 0x04000394 RID: 916
	public float m_fDestructPosY = 0.2f;

	// Token: 0x04000395 RID: 917
	protected float m_fStartTime;

	// Token: 0x04000396 RID: 918
	protected float m_fStartDestroyTime;

	// Token: 0x04000397 RID: 919
	protected NcCurveAnimation m_NcCurveAnimation;

	// Token: 0x0200002F RID: 47
	public enum CollisionType
	{
		// Token: 0x04000399 RID: 921
		NONE,
		// Token: 0x0400039A RID: 922
		COLLISION,
		// Token: 0x0400039B RID: 923
		WORLD_Y
	}
}
