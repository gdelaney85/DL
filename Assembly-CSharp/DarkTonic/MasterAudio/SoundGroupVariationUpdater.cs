using System;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000235 RID: 565
	public class SoundGroupVariationUpdater : MonoBehaviour
	{
		// Token: 0x0600119A RID: 4506 RVA: 0x00039710 File Offset: 0x00037910
		public void FadeOverTimeToVolume(float targetVolume, float fadeTime)
		{
			this.GrpVariation.curFadeMode = SoundGroupVariation.FadeMode.GradualFade;
			float num = targetVolume - this.VarAudio.volume;
			if (!this.VarAudio.loop && this.VarAudio.clip != null && fadeTime + this.VarAudio.time > this.VarAudio.clip.length)
			{
				fadeTime = this.VarAudio.clip.length - this.VarAudio.time;
			}
			this._fadeToTargetTotalFrames = (int)(fadeTime / Time.deltaTime);
			this._fadeToTargetFrameVolChange = num / (float)this._fadeToTargetTotalFrames;
			this._fadeToTargetFrameNumber = 0;
			this._fadeToTargetOrigVol = this.VarAudio.volume;
			this._fadeToTargetVolume = targetVolume;
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x000397DC File Offset: 0x000379DC
		public void FadeOutEarly(float fadeTime)
		{
			this.GrpVariation.curFadeMode = SoundGroupVariation.FadeMode.FadeOutEarly;
			if (!this.VarAudio.loop && this.VarAudio.clip != null && this.VarAudio.time + fadeTime > this.VarAudio.clip.length)
			{
				fadeTime = this.VarAudio.clip.length - this.VarAudio.time;
			}
			float num = Time.deltaTime;
			if (num == 0f)
			{
				num = Time.fixedDeltaTime;
			}
			this._fadeOutEarlyTotalFrames = (int)(fadeTime / num);
			this._fadeOutEarlyFrameVolChange = -this.VarAudio.volume / (float)this._fadeOutEarlyTotalFrames;
			this._fadeOutEarlyFrameNumber = 0;
			this._fadeOutEarlyOrigVol = this.VarAudio.volume;
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x000398B0 File Offset: 0x00037AB0
		public void FadeInOut()
		{
			this.GrpVariation.curFadeMode = SoundGroupVariation.FadeMode.FadeInOut;
			this._fadeOutStartTime = this.VarAudio.clip.length - this.GrpVariation.fadeOutTime * this.VarAudio.pitch;
			if (this.GrpVariation.fadeInTime > 0f)
			{
				this.VarAudio.volume = 0f;
				this._fadeInOutInFactor = this.GrpVariation.fadeMaxVolume / this.GrpVariation.fadeInTime;
			}
			else
			{
				this._fadeInOutInFactor = 0f;
			}
			this._fadeInOutWillFadeOut = (this.GrpVariation.fadeOutTime > 0f && !this.VarAudio.loop);
			if (this._fadeInOutWillFadeOut)
			{
				this._fadeInOutOutFactor = this.GrpVariation.fadeMaxVolume / (this.VarAudio.clip.length - this._fadeOutStartTime);
			}
			else
			{
				this._fadeInOutOutFactor = 0f;
			}
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x000399BC File Offset: 0x00037BBC
		public void FollowObject(bool follow, Transform objToFollow, bool clipAgePriority)
		{
			this._isFollowing = follow;
			if (objToFollow != null)
			{
				this._objectToFollow = objToFollow;
				this._objectToFollowGo = objToFollow.gameObject;
			}
			this._useClipAgePriority = clipAgePriority;
			this.UpdateAudioLocationAndPriority(false);
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x00039A00 File Offset: 0x00037C00
		public void WaitForSoundFinish(float delaySound)
		{
			if (MasterAudio.IsWarming)
			{
				this.PlaySoundAndWait();
				return;
			}
			this._waitMode = SoundGroupVariationUpdater.WaitForSoundFinishMode.Delay;
			float num = 0f;
			if (this.GrpVariation.useIntroSilence && this.GrpVariation.introSilenceMax > 0f)
			{
				float num2 = UnityEngine.Random.Range(this.GrpVariation.introSilenceMin, this.GrpVariation.introSilenceMax);
				num += num2;
			}
			if (delaySound > 0f)
			{
				num += delaySound;
			}
			if (num == 0f)
			{
				this._waitMode = SoundGroupVariationUpdater.WaitForSoundFinishMode.Play;
			}
			else
			{
				this._soundPlayTime = Time.realtimeSinceStartup + num;
				this.GrpVariation.IsWaitingForDelay = true;
			}
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x00039AB0 File Offset: 0x00037CB0
		public void StopFading()
		{
			this.GrpVariation.curFadeMode = SoundGroupVariation.FadeMode.None;
			this.DisableIfFinished();
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x00039AC4 File Offset: 0x00037CC4
		public void StopWaitingForFinish()
		{
			this._waitMode = SoundGroupVariationUpdater.WaitForSoundFinishMode.None;
			this.GrpVariation.curDetectEndMode = SoundGroupVariation.DetectEndMode.None;
			this.DisableIfFinished();
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x00039AE0 File Offset: 0x00037CE0
		public void StopFollowing()
		{
			this._isFollowing = false;
			this._useClipAgePriority = false;
			this._objectToFollow = null;
			this._objectToFollowGo = null;
			this.DisableIfFinished();
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x00039B10 File Offset: 0x00037D10
		private void DisableIfFinished()
		{
			if (this._isFollowing || this.GrpVariation.curDetectEndMode == SoundGroupVariation.DetectEndMode.DetectEnd || this.GrpVariation.curFadeMode != SoundGroupVariation.FadeMode.None)
			{
				return;
			}
			base.enabled = false;
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x00039B54 File Offset: 0x00037D54
		private void UpdateAudioLocationAndPriority(bool rePrioritize)
		{
			if (this._isFollowing && this._objectToFollow != null)
			{
				this.Trans.position = this._objectToFollow.position;
			}
			if (!MasterAudio.Instance.prioritizeOnDistance || !rePrioritize || this.ParentGroup.alwaysHighestPriority)
			{
				return;
			}
			if (Time.realtimeSinceStartup - this._priorityLastUpdated <= MasterAudio.ReprioritizeTime)
			{
				return;
			}
			AudioPrioritizer.Set3DPriority(this.VarAudio, this._useClipAgePriority);
			this._priorityLastUpdated = Time.realtimeSinceStartup;
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x00039BEC File Offset: 0x00037DEC
		private void PlaySoundAndWait()
		{
			this.GrpVariation.IsWaitingForDelay = false;
			if (this.VarAudio.clip == null)
			{
				return;
			}
			this.VarAudio.Play();
			if (this.GrpVariation.useRandomStartTime)
			{
				float time = UnityEngine.Random.Range(this.GrpVariation.randomStartMinPercent, this.GrpVariation.randomStartMaxPercent) * 0.01f * this.VarAudio.clip.length;
				this.VarAudio.time = time;
			}
			this.GrpVariation.LastTimePlayed = Time.time;
			MasterAudio.DuckSoundGroup(this.ParentGroup.GameObjectName, this.VarAudio);
			this._isPlayingBackward = (this.GrpVariation.OriginalPitch < 0f);
			this._lastFrameClipTime = ((!this._isPlayingBackward) ? -1f : (this.VarAudio.clip.length + 1f));
			this._waitMode = SoundGroupVariationUpdater.WaitForSoundFinishMode.WaitForEnd;
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x00039CEC File Offset: 0x00037EEC
		private void StopOrChain()
		{
			SoundGroupVariation.PlaySoundParams playSoundParm = this.GrpVariation.PlaySoundParm;
			bool isPlaying = playSoundParm.IsPlaying;
			bool flag = isPlaying && playSoundParm.IsChainLoop;
			if (!this.VarAudio.loop || flag)
			{
				this.GrpVariation.Stop(false);
			}
			if (!flag)
			{
				return;
			}
			this.StopWaitingForFinish();
			this.MaybeChain();
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x00039D54 File Offset: 0x00037F54
		private void MaybeChain()
		{
			if (this._hasStartedNextInChain)
			{
				return;
			}
			this._hasStartedNextInChain = true;
			SoundGroupVariation.PlaySoundParams playSoundParm = this.GrpVariation.PlaySoundParm;
			if (this.ParentGroup.chainLoopMode == MasterAudioGroup.ChainedLoopLoopMode.NumberOfLoops && this.ParentGroup.ChainLoopCount >= this.ParentGroup.chainLoopNumLoops)
			{
				return;
			}
			float delaySoundTime = playSoundParm.DelaySoundTime;
			if (this.ParentGroup.chainLoopDelayMin > 0f || this.ParentGroup.chainLoopDelayMax > 0f)
			{
				delaySoundTime = UnityEngine.Random.Range(this.ParentGroup.chainLoopDelayMin, this.ParentGroup.chainLoopDelayMax);
			}
			if (playSoundParm.AttachToSource || playSoundParm.SourceTrans != null)
			{
				if (playSoundParm.AttachToSource)
				{
					MasterAudio.PlaySound3DFollowTransform(playSoundParm.SoundType, playSoundParm.SourceTrans, playSoundParm.VolumePercentage, playSoundParm.Pitch, delaySoundTime, null, true, false);
				}
				else
				{
					MasterAudio.PlaySound3DAtTransform(playSoundParm.SoundType, playSoundParm.SourceTrans, playSoundParm.VolumePercentage, playSoundParm.Pitch, delaySoundTime, null, true, false);
				}
			}
			else
			{
				MasterAudio.PlaySound(playSoundParm.SoundType, playSoundParm.VolumePercentage, playSoundParm.Pitch, delaySoundTime, null, true, false);
			}
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x00039E8C File Offset: 0x0003808C
		private void PerformFading()
		{
			switch (this.GrpVariation.curFadeMode)
			{
			case SoundGroupVariation.FadeMode.FadeInOut:
				if (this.VarAudio.isPlaying)
				{
					float time = this.VarAudio.time;
					if (this.GrpVariation.fadeInTime > 0f && time < this.GrpVariation.fadeInTime)
					{
						this.VarAudio.volume = time * this._fadeInOutInFactor;
					}
					else if (time >= this.GrpVariation.fadeInTime && !this._hasFadeInOutSetMaxVolume)
					{
						this.VarAudio.volume = this.GrpVariation.fadeMaxVolume;
						this._hasFadeInOutSetMaxVolume = true;
						if (!this._fadeInOutWillFadeOut)
						{
							this.StopFading();
						}
					}
					else if (this._fadeInOutWillFadeOut && time >= this._fadeOutStartTime)
					{
						if (this.GrpVariation.PlaySoundParm.IsChainLoop && !this._fadeOutStarted)
						{
							this.MaybeChain();
							this._fadeOutStarted = true;
						}
						this.VarAudio.volume = (this.VarAudio.clip.length - time) * this._fadeInOutOutFactor;
					}
				}
				break;
			case SoundGroupVariation.FadeMode.FadeOutEarly:
				if (this.VarAudio.isPlaying)
				{
					this._fadeOutEarlyFrameNumber++;
					this.VarAudio.volume = (float)this._fadeOutEarlyFrameNumber * this._fadeOutEarlyFrameVolChange + this._fadeOutEarlyOrigVol;
					if (this._fadeOutEarlyFrameNumber >= this._fadeOutEarlyTotalFrames)
					{
						this.GrpVariation.curFadeMode = SoundGroupVariation.FadeMode.None;
						if (MasterAudio.Instance.stopZeroVolumeVariations)
						{
							this.GrpVariation.Stop(false);
						}
					}
				}
				break;
			case SoundGroupVariation.FadeMode.GradualFade:
				if (this.VarAudio.isPlaying)
				{
					this._fadeToTargetFrameNumber++;
					if (this._fadeToTargetFrameNumber >= this._fadeToTargetTotalFrames)
					{
						this.VarAudio.volume = this._fadeToTargetVolume;
						this.StopFading();
					}
					else
					{
						this.VarAudio.volume = (float)this._fadeToTargetFrameNumber * this._fadeToTargetFrameVolChange + this._fadeToTargetOrigVol;
					}
				}
				break;
			}
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x0003A0D8 File Offset: 0x000382D8
		private void OnEnable()
		{
			this._fadeInOutWillFadeOut = false;
			this._hasFadeInOutSetMaxVolume = false;
			this._fadeOutStarted = false;
			this._hasStartedNextInChain = false;
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x0003A0F8 File Offset: 0x000382F8
		private void LateUpdate()
		{
			if (this._isFollowing && this.ParentGroup.targetDespawnedBehavior != MasterAudioGroup.TargetDespawnedBehavior.None && (this._objectToFollowGo == null || !DTMonoHelper.IsActive(this._objectToFollowGo)))
			{
				MasterAudioGroup.TargetDespawnedBehavior targetDespawnedBehavior = this.ParentGroup.targetDespawnedBehavior;
				if (targetDespawnedBehavior != MasterAudioGroup.TargetDespawnedBehavior.Stop)
				{
					if (targetDespawnedBehavior == MasterAudioGroup.TargetDespawnedBehavior.FadeOut)
					{
						this.GrpVariation.FadeOutNow(this.ParentGroup.despawnFadeTime);
					}
				}
				else
				{
					this.GrpVariation.Stop(false);
				}
				this.StopFollowing();
			}
			this.PerformFading();
			this.UpdateAudioLocationAndPriority(true);
			switch (this._waitMode)
			{
			case SoundGroupVariationUpdater.WaitForSoundFinishMode.Delay:
				if (Time.realtimeSinceStartup >= this._soundPlayTime)
				{
					this._waitMode = SoundGroupVariationUpdater.WaitForSoundFinishMode.Play;
				}
				break;
			case SoundGroupVariationUpdater.WaitForSoundFinishMode.Play:
				this.PlaySoundAndWait();
				break;
			case SoundGroupVariationUpdater.WaitForSoundFinishMode.WaitForEnd:
			{
				bool flag = false;
				if (this._isPlayingBackward)
				{
					if (this.VarAudio.time > this._lastFrameClipTime)
					{
						flag = true;
					}
				}
				else if (this.VarAudio.time < this._lastFrameClipTime)
				{
					flag = true;
				}
				this._lastFrameClipTime = this.VarAudio.time;
				if (flag)
				{
					if (this.GrpVariation.fxTailTime > 0f)
					{
						this._waitMode = SoundGroupVariationUpdater.WaitForSoundFinishMode.FxTailWait;
						this._fxTailEndTime = Time.realtimeSinceStartup + this.GrpVariation.fxTailTime;
					}
					else
					{
						this._waitMode = SoundGroupVariationUpdater.WaitForSoundFinishMode.StopOrRepeat;
					}
				}
				break;
			}
			case SoundGroupVariationUpdater.WaitForSoundFinishMode.StopOrRepeat:
				this.StopOrChain();
				break;
			case SoundGroupVariationUpdater.WaitForSoundFinishMode.FxTailWait:
				if (Time.realtimeSinceStartup >= this._fxTailEndTime)
				{
					this._waitMode = SoundGroupVariationUpdater.WaitForSoundFinishMode.StopOrRepeat;
				}
				break;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060011AA RID: 4522 RVA: 0x0003A2BC File Offset: 0x000384BC
		private Transform Trans
		{
			get
			{
				return this.GrpVariation.Trans;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060011AB RID: 4523 RVA: 0x0003A2CC File Offset: 0x000384CC
		private AudioSource VarAudio
		{
			get
			{
				return this.GrpVariation.VarAudio;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060011AC RID: 4524 RVA: 0x0003A2DC File Offset: 0x000384DC
		private MasterAudioGroup ParentGroup
		{
			get
			{
				return this.GrpVariation.ParentGroup;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060011AD RID: 4525 RVA: 0x0003A2EC File Offset: 0x000384EC
		private SoundGroupVariation GrpVariation
		{
			get
			{
				if (this._variation != null)
				{
					return this._variation;
				}
				this._variation = base.GetComponent<SoundGroupVariation>();
				return this._variation;
			}
		}

		// Token: 0x04000BE8 RID: 3048
		private Transform _objectToFollow;

		// Token: 0x04000BE9 RID: 3049
		private GameObject _objectToFollowGo;

		// Token: 0x04000BEA RID: 3050
		private bool _isFollowing;

		// Token: 0x04000BEB RID: 3051
		private SoundGroupVariation _variation;

		// Token: 0x04000BEC RID: 3052
		private float _priorityLastUpdated = -5f;

		// Token: 0x04000BED RID: 3053
		private bool _useClipAgePriority;

		// Token: 0x04000BEE RID: 3054
		private SoundGroupVariationUpdater.WaitForSoundFinishMode _waitMode;

		// Token: 0x04000BEF RID: 3055
		private float _soundPlayTime;

		// Token: 0x04000BF0 RID: 3056
		private float _fadeOutStartTime = -5f;

		// Token: 0x04000BF1 RID: 3057
		private bool _fadeInOutWillFadeOut;

		// Token: 0x04000BF2 RID: 3058
		private bool _hasFadeInOutSetMaxVolume;

		// Token: 0x04000BF3 RID: 3059
		private float _fadeInOutInFactor;

		// Token: 0x04000BF4 RID: 3060
		private float _fadeInOutOutFactor;

		// Token: 0x04000BF5 RID: 3061
		private int _fadeOutEarlyTotalFrames;

		// Token: 0x04000BF6 RID: 3062
		private float _fadeOutEarlyFrameVolChange;

		// Token: 0x04000BF7 RID: 3063
		private int _fadeOutEarlyFrameNumber;

		// Token: 0x04000BF8 RID: 3064
		private float _fadeOutEarlyOrigVol;

		// Token: 0x04000BF9 RID: 3065
		private float _fadeToTargetFrameVolChange;

		// Token: 0x04000BFA RID: 3066
		private int _fadeToTargetFrameNumber;

		// Token: 0x04000BFB RID: 3067
		private float _fadeToTargetOrigVol;

		// Token: 0x04000BFC RID: 3068
		private int _fadeToTargetTotalFrames;

		// Token: 0x04000BFD RID: 3069
		private float _fadeToTargetVolume;

		// Token: 0x04000BFE RID: 3070
		private bool _fadeOutStarted;

		// Token: 0x04000BFF RID: 3071
		private float _lastFrameClipTime = -1f;

		// Token: 0x04000C00 RID: 3072
		private float _fxTailEndTime = -1f;

		// Token: 0x04000C01 RID: 3073
		private bool _isPlayingBackward;

		// Token: 0x04000C02 RID: 3074
		private bool _hasStartedNextInChain;

		// Token: 0x02000236 RID: 566
		private enum WaitForSoundFinishMode
		{
			// Token: 0x04000C04 RID: 3076
			None,
			// Token: 0x04000C05 RID: 3077
			Delay,
			// Token: 0x04000C06 RID: 3078
			Play,
			// Token: 0x04000C07 RID: 3079
			WaitForEnd,
			// Token: 0x04000C08 RID: 3080
			StopOrRepeat,
			// Token: 0x04000C09 RID: 3081
			FxTailWait
		}
	}
}
