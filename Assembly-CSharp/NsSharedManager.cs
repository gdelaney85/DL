using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200005A RID: 90
public class NsSharedManager : MonoBehaviour
{
	// Token: 0x1700000D RID: 13
	// (get) Token: 0x06000434 RID: 1076 RVA: 0x00019DB8 File Offset: 0x00017FB8
	public static NsSharedManager inst
	{
		get
		{
			if (NsSharedManager._inst == null)
			{
				NsSharedManager._inst = NcEffectBehaviour.GetRootInstanceEffect().AddComponent<NsSharedManager>();
			}
			return NsSharedManager._inst;
		}
	}

	// Token: 0x06000435 RID: 1077 RVA: 0x00019DEC File Offset: 0x00017FEC
	public GameObject GetSharedParticleGameObject(GameObject originalParticlePrefab)
	{
		int num = this.m_SharedPrefabs.IndexOf(originalParticlePrefab);
		if (num >= 0 && !(this.m_SharedGameObjects[num] == null))
		{
			return this.m_SharedGameObjects[num];
		}
		if (!NcEffectBehaviour.IsSafe())
		{
			return null;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(originalParticlePrefab);
		gameObject.transform.parent = NcEffectBehaviour.GetRootInstanceEffect().transform;
		if (0 <= num)
		{
			this.m_SharedGameObjects[num] = gameObject;
		}
		else
		{
			this.m_SharedPrefabs.Add(originalParticlePrefab);
			this.m_SharedGameObjects.Add(gameObject);
		}
		NcParticleSystem component = gameObject.GetComponent<NcParticleSystem>();
		if (component)
		{
			component.enabled = false;
		}
		if (gameObject.GetComponent<ParticleEmitter>())
		{
			gameObject.GetComponent<ParticleEmitter>().emit = false;
			gameObject.GetComponent<ParticleEmitter>().useWorldSpace = true;
			ParticleAnimator component2 = gameObject.GetComponent<ParticleAnimator>();
			if (component2)
			{
				component2.autodestruct = false;
			}
		}
		NcParticleSystem component3 = gameObject.GetComponent<NcParticleSystem>();
		if (component3)
		{
			component3.m_bBurst = false;
		}
		ParticleSystem component4 = gameObject.GetComponent<ParticleSystem>();
		if (component4)
		{
			component4.enableEmission = false;
		}
		return gameObject;
	}

	// Token: 0x06000436 RID: 1078 RVA: 0x00019F20 File Offset: 0x00018120
	public void EmitSharedParticleSystem(GameObject originalParticlePrefab, int nEmitCount, Vector3 worldPos)
	{
		GameObject sharedParticleGameObject = this.GetSharedParticleGameObject(originalParticlePrefab);
		if (sharedParticleGameObject == null)
		{
			return;
		}
		sharedParticleGameObject.transform.position = worldPos;
		if (sharedParticleGameObject.GetComponent<ParticleEmitter>() != null)
		{
			sharedParticleGameObject.GetComponent<ParticleEmitter>().Emit(nEmitCount);
		}
		else
		{
			ParticleSystem component = sharedParticleGameObject.GetComponent<ParticleSystem>();
			if (component != null)
			{
				component.Emit(nEmitCount);
			}
		}
	}

	// Token: 0x06000437 RID: 1079 RVA: 0x00019F8C File Offset: 0x0001818C
	public AudioSource GetSharedAudioSource(AudioClip audioClip, int nPriority, bool bLoop, float fVolume, float fPitch)
	{
		int num = this.m_SharedAudioClip.IndexOf(audioClip);
		if (num >= 0)
		{
			foreach (AudioSource audioSource in this.m_SharedAudioSources[num])
			{
				if (audioSource.volume == fVolume && audioSource.pitch == fPitch && audioSource.loop == bLoop && audioSource.priority == nPriority)
				{
					return audioSource;
				}
			}
			return this.AddAudioSource(this.m_SharedAudioSources[num], audioClip, nPriority, bLoop, fVolume, fPitch);
		}
		if (!NcEffectBehaviour.IsSafe())
		{
			return null;
		}
		List<AudioSource> list = new List<AudioSource>();
		this.m_SharedAudioClip.Add(audioClip);
		this.m_SharedAudioSources.Add(list);
		return this.AddAudioSource(list, audioClip, nPriority, bLoop, fVolume, fPitch);
	}

	// Token: 0x06000438 RID: 1080 RVA: 0x0001A094 File Offset: 0x00018294
	private AudioSource AddAudioSource(List<AudioSource> sourceList, AudioClip audioClip, int nPriority, bool bLoop, float fVolume, float fPitch)
	{
		AudioSource audioSource = base.gameObject.AddComponent<AudioSource>();
		sourceList.Add(audioSource);
		audioSource.clip = audioClip;
		audioSource.priority = nPriority;
		audioSource.loop = bLoop;
		audioSource.volume = fVolume;
		audioSource.pitch = fPitch;
		audioSource.playOnAwake = false;
		return audioSource;
	}

	// Token: 0x06000439 RID: 1081 RVA: 0x0001A0E4 File Offset: 0x000182E4
	public void PlaySharedAudioSource(bool bUniquePlay, AudioClip audioClip, int nPriority, bool bLoop, float fVolume, float fPitch)
	{
		AudioSource sharedAudioSource = this.GetSharedAudioSource(audioClip, nPriority, bLoop, fVolume, fPitch);
		if (sharedAudioSource == null)
		{
			return;
		}
		if (sharedAudioSource.isPlaying)
		{
			if (bUniquePlay)
			{
				return;
			}
			sharedAudioSource.Stop();
		}
		sharedAudioSource.Play();
	}

	// Token: 0x0400053A RID: 1338
	protected static NsSharedManager _inst;

	// Token: 0x0400053B RID: 1339
	protected List<GameObject> m_SharedPrefabs = new List<GameObject>();

	// Token: 0x0400053C RID: 1340
	protected List<GameObject> m_SharedGameObjects = new List<GameObject>();

	// Token: 0x0400053D RID: 1341
	protected List<AudioClip> m_SharedAudioClip = new List<AudioClip>();

	// Token: 0x0400053E RID: 1342
	protected List<List<AudioSource>> m_SharedAudioSources = new List<List<AudioSource>>();
}
