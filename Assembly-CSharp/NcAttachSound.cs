using System;
using UnityEngine;

// Token: 0x0200002C RID: 44
public class NcAttachSound : NcEffectBehaviour
{
	// Token: 0x060002BD RID: 701 RVA: 0x0000FA84 File Offset: 0x0000DC84
	public override int GetAnimationState()
	{
		if ((base.enabled && NcEffectBehaviour.IsActive(base.gameObject)) || (this.m_AudioSource != null && (this.m_AudioSource.isPlaying || NcEffectBehaviour.GetEngineTime() < this.m_fStartTime + this.m_fDelayTime)))
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x060002BE RID: 702 RVA: 0x0000FAE8 File Offset: 0x0000DCE8
	public void Replay()
	{
		this.m_bStartAttach = false;
		this.m_bEnable = true;
		this.m_nCreateCount = 0;
	}

	// Token: 0x060002BF RID: 703 RVA: 0x0000FB00 File Offset: 0x0000DD00
	private void OnEnable()
	{
		if (this.m_bPlayOnActive)
		{
			this.Replay();
		}
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x0000FB14 File Offset: 0x0000DD14
	private void Update()
	{
		if (this.m_AudioClip == null)
		{
			base.enabled = false;
			return;
		}
		if (!this.m_bEnable)
		{
			return;
		}
		if (!this.m_bStartAttach)
		{
			this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
			this.m_bStartAttach = true;
		}
		if (this.m_fStartTime + ((this.m_nCreateCount != 0) ? this.m_fRepeatTime : this.m_fDelayTime) <= NcEffectBehaviour.GetEngineTime())
		{
			this.CreateAttachSound();
			if (0f < this.m_fRepeatTime && (this.m_nRepeatCount == 0 || this.m_nCreateCount < this.m_nRepeatCount))
			{
				this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
			}
			else
			{
				this.m_bEnable = false;
			}
		}
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x0000FBDC File Offset: 0x0000DDDC
	public void CreateAttachSound()
	{
		if (this.m_PlayType == NcAttachSound.PLAY_TYPE.MultiPlay)
		{
			if (this.m_AudioSource == null)
			{
				this.m_AudioSource = base.gameObject.AddComponent<AudioSource>();
			}
			this.m_AudioSource.clip = this.m_AudioClip;
			this.m_AudioSource.priority = this.m_nPriority;
			this.m_AudioSource.loop = this.m_bLoop;
			this.m_AudioSource.volume = this.m_fVolume;
			this.m_AudioSource.pitch = this.m_fPitch;
			this.m_AudioSource.playOnAwake = false;
			this.m_AudioSource.Play();
		}
		else
		{
			NsSharedManager.inst.PlaySharedAudioSource(this.m_PlayType == NcAttachSound.PLAY_TYPE.UniquePlay, this.m_AudioClip, this.m_nPriority, this.m_bLoop, this.m_fVolume, this.m_fPitch);
		}
		this.m_nCreateCount++;
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x0000FCC8 File Offset: 0x0000DEC8
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
		this.m_fDelayTime /= fSpeedRate;
		this.m_fRepeatTime /= fSpeedRate;
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x0000FCE8 File Offset: 0x0000DEE8
	public override void OnSetReplayState()
	{
		base.OnSetReplayState();
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x0000FCF0 File Offset: 0x0000DEF0
	public override void OnResetReplayStage(bool bClearOldParticle)
	{
		base.OnResetReplayStage(bClearOldParticle);
		this.Replay();
	}

	// Token: 0x04000378 RID: 888
	public NcAttachSound.PLAY_TYPE m_PlayType;

	// Token: 0x04000379 RID: 889
	public bool m_bPlayOnActive;

	// Token: 0x0400037A RID: 890
	public float m_fDelayTime;

	// Token: 0x0400037B RID: 891
	public float m_fRepeatTime;

	// Token: 0x0400037C RID: 892
	public int m_nRepeatCount;

	// Token: 0x0400037D RID: 893
	public AudioClip m_AudioClip;

	// Token: 0x0400037E RID: 894
	public int m_nPriority = 128;

	// Token: 0x0400037F RID: 895
	public bool m_bLoop;

	// Token: 0x04000380 RID: 896
	public float m_fVolume = 1f;

	// Token: 0x04000381 RID: 897
	public float m_fPitch = 1f;

	// Token: 0x04000382 RID: 898
	protected AudioSource m_AudioSource;

	// Token: 0x04000383 RID: 899
	protected float m_fStartTime;

	// Token: 0x04000384 RID: 900
	protected int m_nCreateCount;

	// Token: 0x04000385 RID: 901
	protected bool m_bStartAttach;

	// Token: 0x04000386 RID: 902
	protected bool m_bEnable = true;

	// Token: 0x0200002D RID: 45
	public enum PLAY_TYPE
	{
		// Token: 0x04000388 RID: 904
		StopAndPlay,
		// Token: 0x04000389 RID: 905
		UniquePlay,
		// Token: 0x0400038A RID: 906
		MultiPlay
	}
}
