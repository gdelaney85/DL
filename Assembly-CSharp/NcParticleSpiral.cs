using System;
using UnityEngine;

// Token: 0x02000044 RID: 68
public class NcParticleSpiral : NcEffectBehaviour
{
	// Token: 0x06000367 RID: 871 RVA: 0x00013BA4 File Offset: 0x00011DA4
	public override int GetAnimationState()
	{
		if (!base.enabled || !NcEffectBehaviour.IsActive(base.gameObject))
		{
			return -1;
		}
		if (NcEffectBehaviour.GetEngineTime() < this.m_fStartTime + this.m_fDelayTime + 0.1f)
		{
			return 1;
		}
		return -1;
	}

	// Token: 0x06000368 RID: 872 RVA: 0x00013BF0 File Offset: 0x00011DF0
	public void RandomizeEditor()
	{
		this.m_nNumberOfArms = UnityEngine.Random.Range(1, 10);
		this.m_nParticlesPerArm = UnityEngine.Random.Range(20, 60);
		this.m_fParticleSeparation = UnityEngine.Random.Range(-0.3f, 0.3f);
		this.m_fTurnDistance = UnityEngine.Random.Range(-1.5f, 1.5f);
		this.m_fVerticalTurnDistance = UnityEngine.Random.Range(0f, 0.5f);
		this.m_fOriginOffset = UnityEngine.Random.Range(-3f, 3f);
		this.m_fTurnSpeed = UnityEngine.Random.Range(-180f, 180f);
		this.m_fFadeValue = UnityEngine.Random.Range(-1f, 1f);
		this.m_fSizeValue = UnityEngine.Random.Range(-2f, 2f);
	}

	// Token: 0x06000369 RID: 873 RVA: 0x00013CB0 File Offset: 0x00011EB0
	private void Start()
	{
		this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
		if (this.m_ParticlePrefab == null)
		{
			ParticleEmitter component = base.GetComponent<ParticleEmitter>();
			if (component == null)
			{
				return;
			}
			component.emit = false;
		}
		this.defaultSettings = this.getSettings();
	}

	// Token: 0x0600036A RID: 874 RVA: 0x00013D00 File Offset: 0x00011F00
	private void SpawnEffect()
	{
		GameObject gameObject;
		if (this.m_ParticlePrefab != null)
		{
			gameObject = base.CreateGameObject(this.m_ParticlePrefab);
			if (gameObject == null)
			{
				return;
			}
			base.ChangeParent(base.transform, gameObject.transform, true, null);
		}
		else
		{
			gameObject = base.gameObject;
		}
		ParticleEmitter component = gameObject.GetComponent<ParticleEmitter>();
		if (component == null)
		{
			return;
		}
		component.emit = false;
		component.useWorldSpace = false;
		ParticleAnimator component2 = component.transform.GetComponent<ParticleAnimator>();
		if (component2 != null)
		{
			component2.autodestruct = true;
		}
		component.Emit(this.m_nNumberOfArms * this.m_nParticlesPerArm);
		Particle[] particles = component.particles;
		float num = 6.2831855f / (float)this.m_nNumberOfArms;
		for (int i = 0; i < this.m_nNumberOfArms; i++)
		{
			float num2 = 0f;
			float f = (float)i * num;
			for (int j = 0; j < this.m_nParticlesPerArm; j++)
			{
				int num3 = i * this.m_nParticlesPerArm + j;
				float num4 = this.m_fOriginOffset + this.m_fTurnDistance * num2;
				Vector3 position = gameObject.transform.localPosition;
				position.x += num4 * Mathf.Cos(num2);
				position.z += num4 * Mathf.Sin(num2);
				float x = position.x * Mathf.Cos(f) + position.z * Mathf.Sin(f);
				float z = -position.x * Mathf.Sin(f) + position.z * Mathf.Cos(f);
				position.x = x;
				position.z = z;
				position.y += (float)j * this.m_fVerticalTurnDistance;
				if (component.useWorldSpace)
				{
					position = base.transform.TransformPoint(position);
				}
				particles[num3].position = position;
				num2 += this.m_fParticleSeparation;
				if (this.m_fFadeValue != 0f)
				{
					particles[num3].energy = particles[num3].energy * (1f - Mathf.Abs(this.m_fFadeValue)) + particles[num3].energy * Mathf.Abs(this.m_fFadeValue) * (float)((this.m_fFadeValue >= 0f) ? (j + 1) : (this.m_nParticlesPerArm - j)) / (float)this.m_nParticlesPerArm;
				}
				if (this.m_fSizeValue != 0f)
				{
					Particle[] array = particles;
					int num5 = num3;
					array[num5].size = array[num5].size + Mathf.Abs(this.m_fSizeValue) * (float)((this.m_fSizeValue >= 0f) ? (j + 1) : (this.m_nParticlesPerArm - j)) / (float)this.m_nParticlesPerArm;
				}
			}
		}
		component.particles = particles;
	}

	// Token: 0x0600036B RID: 875 RVA: 0x00013FF4 File Offset: 0x000121F4
	private void Update()
	{
		if (NcEffectBehaviour.GetEngineTime() < this.m_fStartTime + this.m_fDelayTime)
		{
			return;
		}
		if (this.m_fTurnSpeed != 0f)
		{
			base.transform.Rotate(base.transform.up * NcEffectBehaviour.GetEngineDeltaTime() * this.m_fTurnSpeed, Space.World);
		}
	}

	// Token: 0x0600036C RID: 876 RVA: 0x00014058 File Offset: 0x00012258
	private void LateUpdate()
	{
		if (NcEffectBehaviour.GetEngineTime() < this.m_fStartTime + this.m_fDelayTime)
		{
			return;
		}
		float num = NcEffectBehaviour.GetEngineTime() - this.timeOfLastSpawn;
		if (this.m_fSpawnRate <= num && this.spawnCount < this.m_nNumberOfSpawns)
		{
			this.SpawnEffect();
			this.timeOfLastSpawn = NcEffectBehaviour.GetEngineTime();
			this.spawnCount++;
		}
	}

	// Token: 0x0600036D RID: 877 RVA: 0x000140C8 File Offset: 0x000122C8
	public NcParticleSpiral.SpiralSettings getSettings()
	{
		NcParticleSpiral.SpiralSettings result;
		result.numArms = this.m_nNumberOfArms;
		result.numPPA = this.m_nParticlesPerArm;
		result.partSep = this.m_fParticleSeparation;
		result.turnDist = this.m_fTurnDistance;
		result.vertDist = this.m_fVerticalTurnDistance;
		result.originOffset = this.m_fOriginOffset;
		result.turnSpeed = this.m_fTurnSpeed;
		result.fade = this.m_fFadeValue;
		result.size = this.m_fSizeValue;
		return result;
	}

	// Token: 0x0600036E RID: 878 RVA: 0x0001414C File Offset: 0x0001234C
	public NcParticleSpiral.SpiralSettings resetEffect(bool killCurrent, NcParticleSpiral.SpiralSettings settings)
	{
		if (killCurrent)
		{
			this.killCurrentEffects();
		}
		this.m_nNumberOfArms = settings.numArms;
		this.m_nParticlesPerArm = settings.numPPA;
		this.m_fParticleSeparation = settings.partSep;
		this.m_fTurnDistance = settings.turnDist;
		this.m_fVerticalTurnDistance = settings.vertDist;
		this.m_fOriginOffset = settings.originOffset;
		this.m_fTurnSpeed = settings.turnSpeed;
		this.m_fFadeValue = settings.fade;
		this.m_fSizeValue = settings.size;
		this.SpawnEffect();
		this.timeOfLastSpawn = NcEffectBehaviour.GetEngineTime();
		this.spawnCount++;
		return this.getSettings();
	}

	// Token: 0x0600036F RID: 879 RVA: 0x00014200 File Offset: 0x00012400
	public NcParticleSpiral.SpiralSettings resetEffectToDefaults(bool killCurrent)
	{
		return this.resetEffect(killCurrent, this.defaultSettings);
	}

	// Token: 0x06000370 RID: 880 RVA: 0x00014210 File Offset: 0x00012410
	public NcParticleSpiral.SpiralSettings randomizeEffect(bool killCurrent)
	{
		if (killCurrent)
		{
			this.killCurrentEffects();
		}
		this.RandomizeEditor();
		this.SpawnEffect();
		this.timeOfLastSpawn = NcEffectBehaviour.GetEngineTime();
		this.spawnCount++;
		return this.getSettings();
	}

	// Token: 0x06000371 RID: 881 RVA: 0x00014254 File Offset: 0x00012454
	private void killCurrentEffects()
	{
		ParticleEmitter[] componentsInChildren = base.transform.GetComponentsInChildren<ParticleEmitter>();
		foreach (ParticleEmitter particleEmitter in componentsInChildren)
		{
			Debug.Log("resetEffect killing: " + particleEmitter.name);
			ParticleAnimator component = particleEmitter.transform.GetComponent<ParticleAnimator>();
			if (component != null)
			{
				component.autodestruct = true;
			}
			Particle[] particles = particleEmitter.particles;
			for (int j = 0; j < particles.Length; j++)
			{
				particles[j].energy = 0.1f;
			}
			particleEmitter.particles = particles;
		}
	}

	// Token: 0x06000372 RID: 882 RVA: 0x000142FC File Offset: 0x000124FC
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
		this.m_fDelayTime /= fSpeedRate;
		this.m_fTurnSpeed *= fSpeedRate;
	}

	// Token: 0x0400042F RID: 1071
	protected const int Min_numArms = 1;

	// Token: 0x04000430 RID: 1072
	protected const int Max_numArms = 10;

	// Token: 0x04000431 RID: 1073
	protected const int Min_numPPA = 20;

	// Token: 0x04000432 RID: 1074
	protected const int Max_numPPA = 60;

	// Token: 0x04000433 RID: 1075
	protected const float Min_partSep = -0.3f;

	// Token: 0x04000434 RID: 1076
	protected const float Max_partSep = 0.3f;

	// Token: 0x04000435 RID: 1077
	protected const float Min_turnDist = -1.5f;

	// Token: 0x04000436 RID: 1078
	protected const float Max_turnDist = 1.5f;

	// Token: 0x04000437 RID: 1079
	protected const float Min_vertDist = 0f;

	// Token: 0x04000438 RID: 1080
	protected const float Max_vertDist = 0.5f;

	// Token: 0x04000439 RID: 1081
	protected const float Min_originOffset = -3f;

	// Token: 0x0400043A RID: 1082
	protected const float Max_originOffset = 3f;

	// Token: 0x0400043B RID: 1083
	protected const float Min_turnSpeed = -180f;

	// Token: 0x0400043C RID: 1084
	protected const float Max_turnSpeed = 180f;

	// Token: 0x0400043D RID: 1085
	protected const float Min_fade = -1f;

	// Token: 0x0400043E RID: 1086
	protected const float Max_fade = 1f;

	// Token: 0x0400043F RID: 1087
	protected const float Min_size = -2f;

	// Token: 0x04000440 RID: 1088
	protected const float Max_size = 2f;

	// Token: 0x04000441 RID: 1089
	public float m_fDelayTime;

	// Token: 0x04000442 RID: 1090
	protected float m_fStartTime;

	// Token: 0x04000443 RID: 1091
	public GameObject m_ParticlePrefab;

	// Token: 0x04000444 RID: 1092
	public int m_nNumberOfArms = 2;

	// Token: 0x04000445 RID: 1093
	public int m_nParticlesPerArm = 100;

	// Token: 0x04000446 RID: 1094
	public float m_fParticleSeparation = 0.05f;

	// Token: 0x04000447 RID: 1095
	public float m_fTurnDistance = 0.5f;

	// Token: 0x04000448 RID: 1096
	public float m_fVerticalTurnDistance;

	// Token: 0x04000449 RID: 1097
	public float m_fOriginOffset;

	// Token: 0x0400044A RID: 1098
	public float m_fTurnSpeed;

	// Token: 0x0400044B RID: 1099
	public float m_fFadeValue;

	// Token: 0x0400044C RID: 1100
	public float m_fSizeValue;

	// Token: 0x0400044D RID: 1101
	public int m_nNumberOfSpawns = 9999999;

	// Token: 0x0400044E RID: 1102
	public float m_fSpawnRate = 5f;

	// Token: 0x0400044F RID: 1103
	private float timeOfLastSpawn = -1000f;

	// Token: 0x04000450 RID: 1104
	private int spawnCount;

	// Token: 0x04000451 RID: 1105
	private int totParticles;

	// Token: 0x04000452 RID: 1106
	private NcParticleSpiral.SpiralSettings defaultSettings;

	// Token: 0x02000045 RID: 69
	public struct SpiralSettings
	{
		// Token: 0x04000453 RID: 1107
		public int numArms;

		// Token: 0x04000454 RID: 1108
		public int numPPA;

		// Token: 0x04000455 RID: 1109
		public float partSep;

		// Token: 0x04000456 RID: 1110
		public float turnDist;

		// Token: 0x04000457 RID: 1111
		public float vertDist;

		// Token: 0x04000458 RID: 1112
		public float originOffset;

		// Token: 0x04000459 RID: 1113
		public float turnSpeed;

		// Token: 0x0400045A RID: 1114
		public float fade;

		// Token: 0x0400045B RID: 1115
		public float size;
	}
}
