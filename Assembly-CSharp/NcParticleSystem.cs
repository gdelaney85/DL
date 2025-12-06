using System;
using System.Reflection;
using UnityEngine;

// Token: 0x02000046 RID: 70
public class NcParticleSystem : NcEffectBehaviour
{
	// Token: 0x06000374 RID: 884 RVA: 0x00014400 File Offset: 0x00012600
	public void SetDisableEmit()
	{
		this.m_bDisabledEmit = true;
	}

	// Token: 0x06000375 RID: 885 RVA: 0x0001440C File Offset: 0x0001260C
	public bool IsShuriken()
	{
		return base.GetComponent<ParticleSystem>() != null;
	}

	// Token: 0x06000376 RID: 886 RVA: 0x0001441C File Offset: 0x0001261C
	public bool IsLegacy()
	{
		return base.GetComponent<ParticleEmitter>() != null && base.GetComponent<ParticleEmitter>().enabled;
	}

	// Token: 0x06000377 RID: 887 RVA: 0x00014448 File Offset: 0x00012648
	public override int GetAnimationState()
	{
		if (!base.enabled || !NcEffectBehaviour.IsActive(base.gameObject))
		{
			return -1;
		}
		if (this.m_bBurst)
		{
			if (0 >= this.m_nBurstRepeatCount)
			{
				return 1;
			}
			if (this.m_nCreateCount < this.m_nBurstRepeatCount)
			{
				return 1;
			}
			return 0;
		}
		else
		{
			if (0f < this.m_fStartDelayTime)
			{
				return 1;
			}
			if (0f >= this.m_fEmitTime || this.m_fSleepTime > 0f)
			{
				return -1;
			}
			if (this.m_nCreateCount < 1)
			{
				return 1;
			}
			return 0;
		}
	}

	// Token: 0x06000378 RID: 888 RVA: 0x000144E4 File Offset: 0x000126E4
	public bool IsMeshParticleEmitter()
	{
		return this.m_bMeshParticleEmitter;
	}

	// Token: 0x06000379 RID: 889 RVA: 0x000144EC File Offset: 0x000126EC
	public void ResetParticleEmit(bool bClearOldParticle)
	{
		this.m_bDisabledEmit = false;
		this.m_OldPos = base.transform.position;
		this.Init();
		if (bClearOldParticle && this.m_pe != null)
		{
			this.m_pe.ClearParticles();
		}
		if (this.m_bBurst || 0f < this.m_fStartDelayTime)
		{
			this.SetEnableParticle(false);
		}
		else
		{
			this.SetEnableParticle(true);
		}
	}

	// Token: 0x0600037A RID: 890 RVA: 0x00014568 File Offset: 0x00012768
	private void Awake()
	{
		if (this.IsShuriken())
		{
			this.m_ps = base.GetComponent<ParticleSystem>();
		}
		else
		{
			this.m_pe = base.GetComponent<ParticleEmitter>();
			this.m_pa = base.GetComponent<ParticleAnimator>();
			this.m_pr = base.GetComponent<ParticleRenderer>();
			if (this.m_pe != null)
			{
				this.m_bMeshParticleEmitter = this.m_pe.ToString().Contains("MeshParticleEmitter");
			}
		}
	}

	// Token: 0x0600037B RID: 891 RVA: 0x000145E4 File Offset: 0x000127E4
	private void OnEnable()
	{
		if (this.m_bScaleWithTransform)
		{
			this.AddRenderEventCall();
		}
		this.m_OldPos = base.transform.position;
	}

	// Token: 0x0600037C RID: 892 RVA: 0x00014614 File Offset: 0x00012814
	private void OnDisable()
	{
		if (this.m_bScaleWithTransform)
		{
			this.RemoveRenderEventCall();
		}
	}

	// Token: 0x0600037D RID: 893 RVA: 0x00014628 File Offset: 0x00012828
	private void Init()
	{
		this.m_bSleep = false;
		this.m_nCreateCount = 0;
		this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
		this.m_fEmitStartTime = 0f;
	}

	// Token: 0x0600037E RID: 894 RVA: 0x0001465C File Offset: 0x0001285C
	private void Start()
	{
		if (this.m_bDisabledEmit)
		{
			return;
		}
		this.m_bStart = true;
		this.Init();
		if (this.IsShuriken())
		{
			this.ShurikenInitParticle();
		}
		else
		{
			this.LegacyInitParticle();
		}
		if (this.m_bBurst || 0f < this.m_fStartDelayTime)
		{
			this.SetEnableParticle(false);
		}
	}

	// Token: 0x0600037F RID: 895 RVA: 0x000146C0 File Offset: 0x000128C0
	private void Update()
	{
		if (this.m_bDisabledEmit)
		{
			return;
		}
		if (this.m_fEmitStartTime == 0f)
		{
			if (0f < this.m_fStartDelayTime)
			{
				if (this.m_fStartTime + this.m_fStartDelayTime <= NcEffectBehaviour.GetEngineTime())
				{
					this.m_fEmitStartTime = NcEffectBehaviour.GetEngineTime();
					this.m_fDurationStartTime = NcEffectBehaviour.GetEngineTime();
					this.SetEnableParticle(true);
				}
				return;
			}
			this.m_fEmitStartTime = NcEffectBehaviour.GetEngineTime();
			this.m_fDurationStartTime = NcEffectBehaviour.GetEngineTime();
		}
		if (this.m_bBurst)
		{
			if (this.m_fDurationStartTime <= NcEffectBehaviour.GetEngineTime())
			{
				if (this.m_nBurstRepeatCount == 0 || this.m_nCreateCount < this.m_nBurstRepeatCount)
				{
					this.m_fDurationStartTime = this.m_fBurstRepeatTime + NcEffectBehaviour.GetEngineTime();
					this.m_nCreateCount++;
					if (this.IsShuriken())
					{
						this.m_ps.Emit(this.m_fBurstEmissionCount);
					}
					else if (this.m_pe != null)
					{
						this.m_pe.Emit(this.m_fBurstEmissionCount);
					}
				}
			}
		}
		else if (this.m_bSleep)
		{
			if (this.m_fEmitStartTime + this.m_fEmitTime + this.m_fSleepTime < NcEffectBehaviour.GetEngineTime())
			{
				this.SetEnableParticle(true);
				this.m_fEmitStartTime = NcEffectBehaviour.GetEngineTime();
				this.m_bSleep = false;
			}
		}
		else if (0f < this.m_fEmitTime && this.m_fEmitStartTime + this.m_fEmitTime < NcEffectBehaviour.GetEngineTime())
		{
			this.m_nCreateCount++;
			this.SetEnableParticle(false);
			if (0f < this.m_fSleepTime)
			{
				this.m_bSleep = true;
			}
			else
			{
				this.SetDisableEmit();
			}
		}
	}

	// Token: 0x06000380 RID: 896 RVA: 0x00014890 File Offset: 0x00012A90
	private void FixedUpdate()
	{
		if (this.m_ParticleDestruct != NcParticleSystem.ParticleDestruct.NONE)
		{
			bool flag = false;
			if (this.IsShuriken())
			{
				if (this.m_ps != null)
				{
					this.AllocateParticleSystem(ref this.m_BufColliderOriParts);
					this.AllocateParticleSystem(ref this.m_BufColliderConParts);
					this.m_ps.GetParticles(this.m_BufColliderOriParts);
					this.m_ps.GetParticles(this.m_BufColliderConParts);
					this.ShurikenScaleParticle(this.m_BufColliderConParts, this.m_ps.particleCount, this.m_bScaleWithTransform, true);
					for (int i = 0; i < this.m_ps.particleCount; i++)
					{
						bool flag2 = false;
						Vector3 position;
						if (this.m_bWorldSpace)
						{
							position = this.m_BufColliderConParts[i].position;
						}
						else
						{
							position = base.transform.TransformPoint(this.m_BufColliderConParts[i].position);
						}
						if (this.m_ParticleDestruct == NcParticleSystem.ParticleDestruct.COLLISION)
						{
							if (Physics.CheckSphere(position, this.m_fCollisionRadius, this.m_CollisionLayer))
							{
								flag2 = true;
							}
						}
						else if (this.m_ParticleDestruct == NcParticleSystem.ParticleDestruct.WORLD_Y && position.y <= this.m_fDestructPosY)
						{
							flag2 = true;
						}
						if (flag2 && 0f < this.m_BufColliderOriParts[i].lifetime)
						{
							this.m_BufColliderOriParts[i].lifetime = 0f;
							flag = true;
							this.CreateAttachPrefab(position, this.m_BufColliderConParts[i].size * this.m_fPrefabScale);
						}
					}
					if (flag)
					{
						this.m_ps.SetParticles(this.m_BufColliderOriParts, this.m_ps.particleCount);
					}
				}
			}
			else if (this.m_pe != null)
			{
				Particle[] particles = this.m_pe.particles;
				Particle[] particles2 = this.m_pe.particles;
				this.LegacyScaleParticle(particles2, this.m_bScaleWithTransform, true);
				for (int j = 0; j < particles2.Length; j++)
				{
					bool flag3 = false;
					Vector3 position;
					if (this.m_bWorldSpace)
					{
						position = particles2[j].position;
					}
					else
					{
						position = base.transform.TransformPoint(particles2[j].position);
					}
					if (this.m_ParticleDestruct == NcParticleSystem.ParticleDestruct.COLLISION)
					{
						if (Physics.CheckSphere(position, this.m_fCollisionRadius, this.m_CollisionLayer))
						{
							flag3 = true;
						}
					}
					else if (this.m_ParticleDestruct == NcParticleSystem.ParticleDestruct.WORLD_Y && position.y <= this.m_fDestructPosY)
					{
						flag3 = true;
					}
					if (flag3 && 0f < particles[j].energy)
					{
						particles[j].energy = 0f;
						flag = true;
						this.CreateAttachPrefab(position, particles2[j].size * this.m_fPrefabScale);
					}
				}
				if (flag)
				{
					this.m_pe.particles = particles;
				}
			}
		}
	}

	// Token: 0x06000381 RID: 897 RVA: 0x00014B90 File Offset: 0x00012D90
	private void OnPreRender()
	{
		if (!this.m_bStart)
		{
			return;
		}
		if (this.m_bScaleWithTransform)
		{
			this.m_bScalePreRender = true;
			if (this.IsShuriken())
			{
				this.ShurikenSetRuntimeParticleScale(true);
			}
			else
			{
				this.LegacySetRuntimeParticleScale(true);
			}
		}
	}

	// Token: 0x06000382 RID: 898 RVA: 0x00014BDC File Offset: 0x00012DDC
	private void OnPostRender()
	{
		if (!this.m_bStart)
		{
			return;
		}
		if (this.m_bScalePreRender)
		{
			if (this.IsShuriken())
			{
				this.ShurikenSetRuntimeParticleScale(false);
			}
			else
			{
				this.LegacySetRuntimeParticleScale(false);
			}
		}
		this.m_OldPos = base.transform.position;
		this.m_bScalePreRender = false;
	}

	// Token: 0x06000383 RID: 899 RVA: 0x00014C38 File Offset: 0x00012E38
	private void CreateAttachPrefab(Vector3 position, float size)
	{
		if (this.m_AttachPrefab == null)
		{
			return;
		}
		GameObject gameObject = base.CreateGameObject(this.m_AttachPrefab, this.m_AttachPrefab.transform.position + position, this.m_AttachPrefab.transform.rotation);
		if (gameObject == null)
		{
			return;
		}
		base.ChangeParent(NcEffectBehaviour.GetRootInstanceEffect().transform, gameObject.transform, false, null);
		NcTransformTool.CopyLossyToLocalScale(gameObject.transform.lossyScale * size, gameObject.transform);
		NsEffectManager.AdjustSpeedRuntime(gameObject, this.m_fPrefabSpeed);
		if (0f < this.m_fPrefabLifeTime)
		{
			NcAutoDestruct ncAutoDestruct = gameObject.GetComponent<NcAutoDestruct>();
			if (ncAutoDestruct == null)
			{
				ncAutoDestruct = gameObject.AddComponent<NcAutoDestruct>();
			}
			ncAutoDestruct.m_fLifeTime = this.m_fPrefabLifeTime;
		}
	}

	// Token: 0x06000384 RID: 900 RVA: 0x00014D10 File Offset: 0x00012F10
	private void AddRenderEventCall()
	{
		foreach (Camera camera in Camera.allCameras)
		{
			NsRenderManager nsRenderManager = camera.GetComponent<NsRenderManager>();
			if (nsRenderManager == null)
			{
				nsRenderManager = camera.gameObject.AddComponent<NsRenderManager>();
			}
			nsRenderManager.AddRenderEventCall(this);
		}
	}

	// Token: 0x06000385 RID: 901 RVA: 0x00014D64 File Offset: 0x00012F64
	private void RemoveRenderEventCall()
	{
		foreach (Camera camera in Camera.allCameras)
		{
			NsRenderManager component = camera.GetComponent<NsRenderManager>();
			if (component != null)
			{
				component.RemoveRenderEventCall(this);
			}
		}
	}

	// Token: 0x06000386 RID: 902 RVA: 0x00014DAC File Offset: 0x00012FAC
	private void SetEnableParticle(bool bEnable)
	{
		if (this.m_ps != null)
		{
			this.m_ps.enableEmission = bEnable;
		}
		if (this.m_pe != null)
		{
			this.m_pe.emit = bEnable;
		}
	}

	// Token: 0x06000387 RID: 903 RVA: 0x00014DF4 File Offset: 0x00012FF4
	private void ClearParticle()
	{
		if (this.m_ps != null)
		{
			this.m_ps.Clear(false);
		}
		if (this.m_pe != null)
		{
			this.m_pe.ClearParticles();
		}
	}

	// Token: 0x06000388 RID: 904 RVA: 0x00014E30 File Offset: 0x00013030
	public float GetScaleMinMeshNormalVelocity()
	{
		return this.m_fLegacyMinMeshNormalVelocity * ((!this.m_bScaleWithTransform) ? 1f : NcTransformTool.GetTransformScaleMeanValue(base.transform));
	}

	// Token: 0x06000389 RID: 905 RVA: 0x00014E5C File Offset: 0x0001305C
	public float GetScaleMaxMeshNormalVelocity()
	{
		return this.m_fLegacyMaxMeshNormalVelocity * ((!this.m_bScaleWithTransform) ? 1f : NcTransformTool.GetTransformScaleMeanValue(base.transform));
	}

	// Token: 0x0600038A RID: 906 RVA: 0x00014E88 File Offset: 0x00013088
	private void LegacyInitParticle()
	{
		if (this.m_pe != null)
		{
			this.LegacySetParticle();
		}
	}

	// Token: 0x0600038B RID: 907 RVA: 0x00014EA4 File Offset: 0x000130A4
	private void LegacySetParticle()
	{
		ParticleEmitter pe = this.m_pe;
		ParticleAnimator pa = this.m_pa;
		ParticleRenderer pr = this.m_pr;
		if (pe == null || pr == null)
		{
			return;
		}
		if (this.m_bLegacyRuntimeScale)
		{
			Vector3 b = Vector3.one * this.m_fStartSpeedRate;
			float fStartSpeedRate = this.m_fStartSpeedRate;
			pe.minSize *= this.m_fStartSizeRate;
			pe.maxSize *= this.m_fStartSizeRate;
			pe.minEnergy *= this.m_fStartLifeTimeRate;
			pe.maxEnergy *= this.m_fStartLifeTimeRate;
			pe.minEmission *= this.m_fStartEmissionRate;
			pe.maxEmission *= this.m_fStartEmissionRate;
			pe.worldVelocity = Vector3.Scale(pe.worldVelocity, b);
			pe.localVelocity = Vector3.Scale(pe.localVelocity, b);
			pe.rndVelocity = Vector3.Scale(pe.rndVelocity, b);
			pe.angularVelocity *= fStartSpeedRate;
			pe.rndAngularVelocity *= fStartSpeedRate;
			pe.emitterVelocityScale *= fStartSpeedRate;
			if (pa != null)
			{
				pa.rndForce = Vector3.Scale(pa.rndForce, b);
				pa.force = Vector3.Scale(pa.force, b);
			}
			pr.lengthScale *= this.m_fRenderLengthRate;
		}
		else
		{
			Vector3 b2 = ((!this.m_bScaleWithTransform) ? Vector3.one : pe.transform.lossyScale) * this.m_fStartSpeedRate;
			float num = ((!this.m_bScaleWithTransform) ? 1f : NcTransformTool.GetTransformScaleMeanValue(pe.transform)) * this.m_fStartSpeedRate;
			float num2 = ((!this.m_bScaleWithTransform) ? 1f : NcTransformTool.GetTransformScaleMeanValue(pe.transform)) * this.m_fStartSizeRate;
			pe.minSize *= num2;
			pe.maxSize *= num2;
			pe.minEnergy *= this.m_fStartLifeTimeRate;
			pe.maxEnergy *= this.m_fStartLifeTimeRate;
			pe.minEmission *= this.m_fStartEmissionRate;
			pe.maxEmission *= this.m_fStartEmissionRate;
			pe.worldVelocity = Vector3.Scale(pe.worldVelocity, b2);
			pe.localVelocity = Vector3.Scale(pe.localVelocity, b2);
			pe.rndVelocity = Vector3.Scale(pe.rndVelocity, b2);
			pe.angularVelocity *= num;
			pe.rndAngularVelocity *= num;
			pe.emitterVelocityScale *= num;
			if (pa != null)
			{
				pa.rndForce = Vector3.Scale(pa.rndForce, b2);
				pa.force = Vector3.Scale(pa.force, b2);
			}
			pr.lengthScale *= this.m_fRenderLengthRate;
		}
	}

	// Token: 0x0600038C RID: 908 RVA: 0x000151B4 File Offset: 0x000133B4
	private void LegacyParticleSpeed(float fSpeed)
	{
		ParticleEmitter pe = this.m_pe;
		ParticleAnimator pa = this.m_pa;
		ParticleRenderer pr = this.m_pr;
		if (pe == null || pr == null)
		{
			return;
		}
		Vector3 b = Vector3.one * fSpeed;
		pe.minEnergy /= fSpeed;
		pe.maxEnergy /= fSpeed;
		pe.worldVelocity = Vector3.Scale(pe.worldVelocity, b);
		pe.localVelocity = Vector3.Scale(pe.localVelocity, b);
		pe.rndVelocity = Vector3.Scale(pe.rndVelocity, b);
		pe.angularVelocity *= fSpeed;
		pe.rndAngularVelocity *= fSpeed;
		pe.emitterVelocityScale *= fSpeed;
		if (pa != null)
		{
			pa.rndForce = Vector3.Scale(pa.rndForce, b);
			pa.force = Vector3.Scale(pa.force, b);
		}
	}

	// Token: 0x0600038D RID: 909 RVA: 0x000152A8 File Offset: 0x000134A8
	private void LegacySetRuntimeParticleScale(bool bScale)
	{
		if (!this.m_bLegacyRuntimeScale)
		{
			return;
		}
		if (this.m_pe != null)
		{
			Particle[] particles = this.m_pe.particles;
			this.m_pe.particles = this.LegacyScaleParticle(particles, bScale, true);
		}
	}

	// Token: 0x0600038E RID: 910 RVA: 0x000152F4 File Offset: 0x000134F4
	public Particle[] LegacyScaleParticle(Particle[] parts, bool bScale, bool bPosUpdate)
	{
		float num;
		if (bScale)
		{
			num = NcTransformTool.GetTransformScaleMeanValue(base.transform);
		}
		else
		{
			num = 1f / NcTransformTool.GetTransformScaleMeanValue(base.transform);
		}
		for (int i = 0; i < parts.Length; i++)
		{
			if (!this.IsMeshParticleEmitter())
			{
				if (this.m_bWorldSpace)
				{
					if (bPosUpdate)
					{
						Vector3 a = this.m_OldPos - base.transform.position;
						if (bScale)
						{
							int num2 = i;
							parts[num2].position = parts[num2].position - a * (1f - 1f / num);
						}
					}
					int num3 = i;
					parts[num3].position = parts[num3].position - base.transform.position;
					int num4 = i;
					parts[num4].position = parts[num4].position * num;
					int num5 = i;
					parts[num5].position = parts[num5].position + base.transform.position;
				}
				else
				{
					int num6 = i;
					parts[num6].position = parts[num6].position * num;
				}
			}
			int num7 = i;
			parts[num7].angularVelocity = parts[num7].angularVelocity * num;
			int num8 = i;
			parts[num8].velocity = parts[num8].velocity * num;
			int num9 = i;
			parts[num9].size = parts[num9].size * num;
		}
		return parts;
	}

	// Token: 0x0600038F RID: 911 RVA: 0x0001545C File Offset: 0x0001365C
	private void ShurikenInitParticle()
	{
		if (this.m_ps != null)
		{
			this.m_ps.startSize *= this.m_fStartSizeRate;
			this.m_ps.startLifetime *= this.m_fStartLifeTimeRate;
			this.m_ps.emissionRate *= this.m_fStartEmissionRate;
			this.m_ps.startSpeed *= this.m_fStartSpeedRate;
			ParticleSystemRenderer component = base.GetComponent<ParticleSystemRenderer>();
			if (component != null)
			{
				float num = (float)NcParticleSystem.Ng_GetProperty(component, "lengthScale");
				NcParticleSystem.Ng_SetProperty(component, "lengthScale", num * this.m_fRenderLengthRate);
			}
		}
	}

	// Token: 0x06000390 RID: 912 RVA: 0x00015518 File Offset: 0x00013718
	private void AllocateParticleSystem(ref ParticleSystem.Particle[] tmpPsParts)
	{
		if (tmpPsParts == null || tmpPsParts.Length < this.m_ps.particleCount)
		{
			tmpPsParts = new ParticleSystem.Particle[this.m_ps.particleCount + 50];
		}
	}

	// Token: 0x06000391 RID: 913 RVA: 0x00015558 File Offset: 0x00013758
	private void ShurikenSetRuntimeParticleScale(bool bScale)
	{
		if (this.m_ps != null)
		{
			this.AllocateParticleSystem(ref this.m_BufPsParts);
			this.m_ps.GetParticles(this.m_BufPsParts);
			this.m_BufPsParts = this.ShurikenScaleParticle(this.m_BufPsParts, this.m_ps.particleCount, bScale, true);
			this.m_ps.SetParticles(this.m_BufPsParts, this.m_ps.particleCount);
		}
	}

	// Token: 0x06000392 RID: 914 RVA: 0x000155D0 File Offset: 0x000137D0
	public ParticleSystem.Particle[] ShurikenScaleParticle(ParticleSystem.Particle[] parts, int nCount, bool bScale, bool bPosUpdate)
	{
		float num;
		if (bScale)
		{
			num = NcTransformTool.GetTransformScaleMeanValue(base.transform);
		}
		else
		{
			num = 1f / NcTransformTool.GetTransformScaleMeanValue(base.transform);
		}
		for (int i = 0; i < nCount; i++)
		{
			if (this.m_bWorldSpace)
			{
				if (bPosUpdate)
				{
					Vector3 a = this.m_OldPos - base.transform.position;
					if (bScale)
					{
						int num2 = i;
						parts[num2].position = parts[num2].position - a * (1f - 1f / num);
					}
				}
				int num3 = i;
				parts[num3].position = parts[num3].position - base.transform.position;
				int num4 = i;
				parts[num4].position = parts[num4].position * num;
				int num5 = i;
				parts[num5].position = parts[num5].position + base.transform.position;
			}
			else
			{
				int num6 = i;
				parts[num6].position = parts[num6].position * num;
			}
			int num7 = i;
			parts[num7].size = parts[num7].size * num;
		}
		return parts;
	}

	// Token: 0x06000393 RID: 915 RVA: 0x00015700 File Offset: 0x00013900
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
		this.m_fStartDelayTime /= fSpeedRate;
		this.m_fBurstRepeatTime /= fSpeedRate;
		this.m_fEmitTime /= fSpeedRate;
		this.m_fSleepTime /= fSpeedRate;
		this.m_fShurikenSpeedRate *= fSpeedRate;
		this.LegacyParticleSpeed(fSpeedRate);
		this.m_fPrefabLifeTime /= fSpeedRate;
		this.m_fPrefabSpeed *= fSpeedRate;
	}

	// Token: 0x06000394 RID: 916 RVA: 0x00015778 File Offset: 0x00013978
	public override void OnSetReplayState()
	{
		base.OnSetReplayState();
		this.m_pe = base.GetComponent<ParticleEmitter>();
		this.m_pa = base.GetComponent<ParticleAnimator>();
		if (this.m_pa != null)
		{
			this.m_pa.autodestruct = false;
		}
	}

	// Token: 0x06000395 RID: 917 RVA: 0x000157C0 File Offset: 0x000139C0
	public override void OnResetReplayStage(bool bClearOldParticle)
	{
		base.OnResetReplayStage(bClearOldParticle);
		this.ResetParticleEmit(bClearOldParticle);
	}

	// Token: 0x06000396 RID: 918 RVA: 0x000157D0 File Offset: 0x000139D0
	public static void Ng_SetProperty(object srcObj, string fieldName, object newValue)
	{
		PropertyInfo property = srcObj.GetType().GetProperty(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (property != null && property.CanWrite)
		{
			property.SetValue(srcObj, newValue, null);
		}
		else
		{
			Debug.LogWarning(fieldName + " could not be write.");
		}
	}

	// Token: 0x06000397 RID: 919 RVA: 0x0001581C File Offset: 0x00013A1C
	public static object Ng_GetProperty(object srcObj, string fieldName)
	{
		object result = null;
		PropertyInfo property = srcObj.GetType().GetProperty(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (property != null && property.CanRead && property.GetIndexParameters().Length == 0)
		{
			result = property.GetValue(srcObj, null);
		}
		else
		{
			Debug.LogWarning(fieldName + " could not be read.");
		}
		return result;
	}

	// Token: 0x0400045C RID: 1116
	protected const int m_nAllocBufCount = 50;

	// Token: 0x0400045D RID: 1117
	protected bool m_bDisabledEmit;

	// Token: 0x0400045E RID: 1118
	public float m_fStartDelayTime;

	// Token: 0x0400045F RID: 1119
	public bool m_bBurst;

	// Token: 0x04000460 RID: 1120
	public float m_fBurstRepeatTime = 0.5f;

	// Token: 0x04000461 RID: 1121
	public int m_nBurstRepeatCount;

	// Token: 0x04000462 RID: 1122
	public int m_fBurstEmissionCount = 10;

	// Token: 0x04000463 RID: 1123
	public float m_fEmitTime;

	// Token: 0x04000464 RID: 1124
	public float m_fSleepTime;

	// Token: 0x04000465 RID: 1125
	public bool m_bScaleWithTransform = true;

	// Token: 0x04000466 RID: 1126
	public bool m_bWorldSpace = true;

	// Token: 0x04000467 RID: 1127
	public float m_fStartSizeRate = 1f;

	// Token: 0x04000468 RID: 1128
	public float m_fStartLifeTimeRate = 1f;

	// Token: 0x04000469 RID: 1129
	public float m_fStartEmissionRate = 1f;

	// Token: 0x0400046A RID: 1130
	public float m_fStartSpeedRate = 1f;

	// Token: 0x0400046B RID: 1131
	public float m_fRenderLengthRate = 1f;

	// Token: 0x0400046C RID: 1132
	public float m_fLegacyMinMeshNormalVelocity = 10f;

	// Token: 0x0400046D RID: 1133
	public float m_fLegacyMaxMeshNormalVelocity = 10f;

	// Token: 0x0400046E RID: 1134
	public float m_fShurikenSpeedRate = 1f;

	// Token: 0x0400046F RID: 1135
	protected bool m_bStart;

	// Token: 0x04000470 RID: 1136
	protected Vector3 m_OldPos = Vector3.zero;

	// Token: 0x04000471 RID: 1137
	protected bool m_bLegacyRuntimeScale = true;

	// Token: 0x04000472 RID: 1138
	public NcParticleSystem.ParticleDestruct m_ParticleDestruct;

	// Token: 0x04000473 RID: 1139
	public LayerMask m_CollisionLayer = -1;

	// Token: 0x04000474 RID: 1140
	public float m_fCollisionRadius = 0.3f;

	// Token: 0x04000475 RID: 1141
	public float m_fDestructPosY = 0.2f;

	// Token: 0x04000476 RID: 1142
	public GameObject m_AttachPrefab;

	// Token: 0x04000477 RID: 1143
	public float m_fPrefabScale = 1f;

	// Token: 0x04000478 RID: 1144
	public float m_fPrefabSpeed = 1f;

	// Token: 0x04000479 RID: 1145
	public float m_fPrefabLifeTime = 2f;

	// Token: 0x0400047A RID: 1146
	protected bool m_bSleep;

	// Token: 0x0400047B RID: 1147
	protected float m_fStartTime;

	// Token: 0x0400047C RID: 1148
	protected float m_fDurationStartTime;

	// Token: 0x0400047D RID: 1149
	protected float m_fEmitStartTime;

	// Token: 0x0400047E RID: 1150
	protected int m_nCreateCount;

	// Token: 0x0400047F RID: 1151
	protected bool m_bScalePreRender;

	// Token: 0x04000480 RID: 1152
	protected bool m_bMeshParticleEmitter;

	// Token: 0x04000481 RID: 1153
	protected ParticleSystem m_ps;

	// Token: 0x04000482 RID: 1154
	protected ParticleEmitter m_pe;

	// Token: 0x04000483 RID: 1155
	protected ParticleAnimator m_pa;

	// Token: 0x04000484 RID: 1156
	protected ParticleRenderer m_pr;

	// Token: 0x04000485 RID: 1157
	protected ParticleSystem.Particle[] m_BufPsParts;

	// Token: 0x04000486 RID: 1158
	protected ParticleSystem.Particle[] m_BufColliderOriParts;

	// Token: 0x04000487 RID: 1159
	protected ParticleSystem.Particle[] m_BufColliderConParts;

	// Token: 0x02000047 RID: 71
	public enum ParticleDestruct
	{
		// Token: 0x04000489 RID: 1161
		NONE,
		// Token: 0x0400048A RID: 1162
		COLLISION,
		// Token: 0x0400048B RID: 1163
		WORLD_Y
	}
}
