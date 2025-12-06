using System;
using UnityEngine;

// Token: 0x02000042 RID: 66
public class NcParticleEmit : NcEffectBehaviour
{
	// Token: 0x0600035A RID: 858 RVA: 0x00013730 File Offset: 0x00011930
	public override int GetAnimationState()
	{
		if (this.m_bEnabled && base.enabled && NcEffectBehaviour.IsActive(base.gameObject) && this.m_ParticlePrefab != null)
		{
			if (this.m_AttachType == NcParticleEmit.AttachType.Active && ((this.m_nRepeatCount == 0 && this.m_nCreateCount < 1) || (0f < this.m_fRepeatTime && this.m_nRepeatCount == 0) || (0 < this.m_nRepeatCount && this.m_nCreateCount < this.m_nRepeatCount)))
			{
				return 1;
			}
			if (this.m_AttachType == NcParticleEmit.AttachType.Destroy)
			{
				return 1;
			}
		}
		return 0;
	}

	// Token: 0x0600035B RID: 859 RVA: 0x000137E0 File Offset: 0x000119E0
	public void UpdateImmediately()
	{
		this.Update();
	}

	// Token: 0x0600035C RID: 860 RVA: 0x000137E8 File Offset: 0x000119E8
	public void EmitSharedParticle()
	{
		this.CreateAttachSharedParticle();
	}

	// Token: 0x0600035D RID: 861 RVA: 0x000137F0 File Offset: 0x000119F0
	public GameObject GetInstanceObject()
	{
		if (this.m_CreateGameObject == null)
		{
			this.UpdateImmediately();
		}
		return this.m_CreateGameObject;
	}

	// Token: 0x0600035E RID: 862 RVA: 0x00013810 File Offset: 0x00011A10
	public void SetEnable(bool bEnable)
	{
		this.m_bEnabled = bEnable;
	}

	// Token: 0x0600035F RID: 863 RVA: 0x0001381C File Offset: 0x00011A1C
	private void Awake()
	{
		this.m_bEnabled = (base.enabled && NcEffectBehaviour.IsActive(base.gameObject) && base.GetComponent<NcDontActive>() == null);
	}

	// Token: 0x06000360 RID: 864 RVA: 0x0001385C File Offset: 0x00011A5C
	private void Start()
	{
	}

	// Token: 0x06000361 RID: 865 RVA: 0x00013860 File Offset: 0x00011A60
	private void Update()
	{
		if (this.m_ParticlePrefab == null)
		{
			return;
		}
		if (this.m_AttachType == NcParticleEmit.AttachType.Active)
		{
			if (!this.m_bStartAttach)
			{
				this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
				this.m_bStartAttach = true;
			}
			if (this.m_fStartTime + this.m_fDelayTime <= NcEffectBehaviour.GetEngineTime())
			{
				this.CreateAttachPrefab();
				if ((0f < this.m_fRepeatTime && this.m_nRepeatCount == 0) || this.m_nCreateCount < this.m_nRepeatCount)
				{
					this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
					this.m_fDelayTime = this.m_fRepeatTime;
				}
				else
				{
					base.enabled = false;
				}
			}
		}
	}

	// Token: 0x06000362 RID: 866 RVA: 0x00013914 File Offset: 0x00011B14
	protected override void OnDestroy()
	{
		if (this.m_bEnabled && NcEffectBehaviour.IsSafe() && this.m_AttachType == NcParticleEmit.AttachType.Destroy && this.m_ParticlePrefab != null)
		{
			this.CreateAttachPrefab();
		}
		base.OnDestroy();
	}

	// Token: 0x06000363 RID: 867 RVA: 0x00013960 File Offset: 0x00011B60
	private void CreateAttachPrefab()
	{
		this.m_nCreateCount++;
		this.CreateAttachSharedParticle();
		if ((this.m_fRepeatTime == 0f || this.m_AttachType == NcParticleEmit.AttachType.Destroy) && 0 < this.m_nRepeatCount && this.m_nCreateCount < this.m_nRepeatCount)
		{
			this.CreateAttachPrefab();
		}
	}

	// Token: 0x06000364 RID: 868 RVA: 0x000139C0 File Offset: 0x00011BC0
	private void CreateAttachSharedParticle()
	{
		if (this.m_CreateGameObject == null)
		{
			this.m_CreateGameObject = NsSharedManager.inst.GetSharedParticleGameObject(this.m_ParticlePrefab);
		}
		if (this.m_CreateGameObject == null)
		{
			return;
		}
		Vector3 vector = base.transform.position + this.m_AddStartPos + this.m_ParticlePrefab.transform.position;
		this.m_CreateGameObject.transform.position = new Vector3(UnityEngine.Random.Range(-this.m_RandomRange.x, this.m_RandomRange.x) + vector.x, UnityEngine.Random.Range(-this.m_RandomRange.y, this.m_RandomRange.y) + vector.y, UnityEngine.Random.Range(-this.m_RandomRange.z, this.m_RandomRange.z) + vector.z);
		if (this.m_CreateGameObject.GetComponent<ParticleEmitter>() != null)
		{
			this.m_CreateGameObject.GetComponent<ParticleEmitter>().Emit(this.m_EmitCount);
		}
		else
		{
			if (this.m_ps == null)
			{
				this.m_ps = this.m_CreateGameObject.GetComponent<ParticleSystem>();
			}
			if (this.m_ps != null)
			{
				this.m_ps.Emit(this.m_EmitCount);
			}
		}
	}

	// Token: 0x06000365 RID: 869 RVA: 0x00013B28 File Offset: 0x00011D28
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
		this.m_fDelayTime /= fSpeedRate;
		this.m_fRepeatTime /= fSpeedRate;
	}

	// Token: 0x0400041E RID: 1054
	public NcParticleEmit.AttachType m_AttachType;

	// Token: 0x0400041F RID: 1055
	public float m_fDelayTime;

	// Token: 0x04000420 RID: 1056
	public float m_fRepeatTime;

	// Token: 0x04000421 RID: 1057
	public int m_nRepeatCount;

	// Token: 0x04000422 RID: 1058
	public GameObject m_ParticlePrefab;

	// Token: 0x04000423 RID: 1059
	public int m_EmitCount = 10;

	// Token: 0x04000424 RID: 1060
	public Vector3 m_AddStartPos = Vector3.zero;

	// Token: 0x04000425 RID: 1061
	public Vector3 m_RandomRange = Vector3.zero;

	// Token: 0x04000426 RID: 1062
	protected float m_fStartTime;

	// Token: 0x04000427 RID: 1063
	protected int m_nCreateCount;

	// Token: 0x04000428 RID: 1064
	protected bool m_bStartAttach;

	// Token: 0x04000429 RID: 1065
	protected GameObject m_CreateGameObject;

	// Token: 0x0400042A RID: 1066
	protected bool m_bEnabled;

	// Token: 0x0400042B RID: 1067
	protected ParticleSystem m_ps;

	// Token: 0x02000043 RID: 67
	public enum AttachType
	{
		// Token: 0x0400042D RID: 1069
		Active,
		// Token: 0x0400042E RID: 1070
		Destroy
	}
}
