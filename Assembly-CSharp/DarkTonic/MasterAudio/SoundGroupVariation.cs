using System;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x0200022F RID: 559
	[AudioScriptOrder(-40)]
	[RequireComponent(typeof(SoundGroupVariationUpdater))]
	public class SoundGroupVariation : MonoBehaviour
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600115F RID: 4447 RVA: 0x00038648 File Offset: 0x00036848
		// (remove) Token: 0x06001160 RID: 4448 RVA: 0x00038664 File Offset: 0x00036864
		public event SoundGroupVariation.SoundFinishedEventHandler SoundFinished;

		// Token: 0x06001161 RID: 4449 RVA: 0x00038680 File Offset: 0x00036880
		private void Awake()
		{
			this.original_pitch = this.VarAudio.pitch;
			this._audioLoops = new bool?(this.VarAudio.loop);
			AudioClip clip = this.VarAudio.clip;
			GameObject gameObj = this.GameObj;
			if (clip != null || gameObj != null)
			{
			}
			if (this.VarAudio.playOnAwake)
			{
				Debug.LogWarning(string.Concat(new string[]
				{
					"The 'Play on Awake' checkbox in the Audio Source for Sound Group '",
					this.ParentGroup.name,
					"', Variation '",
					base.name,
					"' is checked. This is not used in Master Audio and can lead to buggy behavior. Make sure to uncheck it before hitting Play next time. To play ambient sounds, use an EventSounds component and activate the Start event to play a Sound Group of your choice."
				}));
			}
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x00038730 File Offset: 0x00036930
		private void Start()
		{
			MasterAudioGroup parentGroup = this.ParentGroup;
			if (parentGroup == null)
			{
				Debug.LogError("Sound Variation '" + base.name + "' has no parent!");
				return;
			}
			MasterAudio.AudioLocation audioLocation = this.audLocation;
			if (audioLocation == MasterAudio.AudioLocation.FileOnInternet)
			{
				if (this.internetFileLoadStatus == MasterAudio.InternetFileLoadStatus.Loading)
				{
					this.LoadInternetFile();
				}
			}
			GroupBus busForGroup = this.ParentGroup.BusForGroup;
			if (busForGroup != null)
			{
				this.VarAudio.outputAudioMixerGroup = busForGroup.mixerChannel;
			}
			this.SetSpatialBlend();
			this.SetPriority();
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x000387C4 File Offset: 0x000369C4
		public void SetSpatialBlend()
		{
			float spatialBlendForGroup = this.ParentGroup.SpatialBlendForGroup;
			if (spatialBlendForGroup != -99f)
			{
				this.VarAudio.spatialBlend = spatialBlendForGroup;
			}
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x000387F4 File Offset: 0x000369F4
		public void LoadInternetFile()
		{
			base.StartCoroutine(AudioResourceOptimizer.PopulateSourceWithInternetFile(this.internetFileUrl, this, new Action(this.InternetFileLoaded), new Action(this.InternetFileFailedToLoad)));
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x00038824 File Offset: 0x00036A24
		private void SetPriority()
		{
			if (!MasterAudio.Instance.prioritizeOnDistance)
			{
				return;
			}
			if (this.ParentGroup.alwaysHighestPriority)
			{
				AudioPrioritizer.Set2DSoundPriority(this.VarAudio);
			}
			else
			{
				AudioPrioritizer.SetSoundGroupInitialPriority(this.VarAudio);
			}
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0003886C File Offset: 0x00036A6C
		public void DisableUpdater()
		{
			if (this.VariationUpdater != null)
			{
				this.VariationUpdater.enabled = false;
			}
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x0003888C File Offset: 0x00036A8C
		private void OnDestroy()
		{
			this.StopSoundEarly();
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x00038894 File Offset: 0x00036A94
		private void OnDisable()
		{
			this.StopSoundEarly();
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x0003889C File Offset: 0x00036A9C
		private void StopSoundEarly()
		{
			if (MasterAudio.AppIsShuttingDown)
			{
				return;
			}
			this.Stop(false);
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x000388B0 File Offset: 0x00036AB0
		private void OnDrawGizmos()
		{
			if (MasterAudio.Instance.showGizmos && this.IsPlaying)
			{
				Gizmos.DrawIcon(base.transform.position, "MasterAudio Icon.png", true);
			}
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x000388F0 File Offset: 0x00036AF0
		public void Play(float? pitch, float maxVolume, string gameObjectName, float volPercent, float targetVol, float? targetPitch, Transform sourceTrans, bool attach, float delayTime, bool isChaining, bool isSingleSubscribedPlay)
		{
			if (!MasterAudio.IsWarming && this.audLocation == MasterAudio.AudioLocation.FileOnInternet)
			{
				switch (this.internetFileLoadStatus)
				{
				case MasterAudio.InternetFileLoadStatus.Loading:
					if (MasterAudio.Instance.LogSounds)
					{
						MasterAudio.LogWarning("Cannot play Variation '" + base.name + "' because its Internet file has not been downloaded yet.");
					}
					return;
				case MasterAudio.InternetFileLoadStatus.Failed:
					if (MasterAudio.Instance.LogSounds)
					{
						MasterAudio.LogWarning("Cannot play Variation '" + base.name + "' because its Internet file failed downloading.");
					}
					return;
				}
			}
			this.SoundFinished = null;
			this._isWaitingForDelay = false;
			this._playSndParam.SoundType = gameObjectName;
			this._playSndParam.VolumePercentage = volPercent;
			this._playSndParam.GroupCalcVolume = targetVol;
			this._playSndParam.Pitch = targetPitch;
			this._playSndParam.SourceTrans = sourceTrans;
			this._playSndParam.AttachToSource = attach;
			this._playSndParam.DelaySoundTime = delayTime;
			this._playSndParam.IsChainLoop = (isChaining || this.ParentGroup.curVariationMode == MasterAudioGroup.VariationMode.LoopedChain);
			this._playSndParam.IsSingleSubscribedPlay = isSingleSubscribedPlay;
			this._playSndParam.IsPlaying = true;
			this.SetPriority();
			if (MasterAudio.HasAsyncResourceLoaderFeature() && this.ShouldLoadAsync)
			{
				base.StopAllCoroutines();
			}
			if (pitch != null)
			{
				this.VarAudio.pitch = pitch.Value;
			}
			else if (this.useRandomPitch)
			{
				float num = UnityEngine.Random.Range(this.randomPitchMin, this.randomPitchMax);
				SoundGroupVariation.RandomPitchMode randomPitchMode = this.randomPitchMode;
				if (randomPitchMode == SoundGroupVariation.RandomPitchMode.AddToClipPitch)
				{
					num += this.OriginalPitch;
				}
				this.VarAudio.pitch = num;
			}
			else
			{
				this.VarAudio.pitch = this.OriginalPitch;
			}
			this.curFadeMode = SoundGroupVariation.FadeMode.None;
			this.curDetectEndMode = SoundGroupVariation.DetectEndMode.DetectEnd;
			this._maxVol = maxVolume;
			switch (this.audLocation)
			{
			case MasterAudio.AudioLocation.Clip:
				this.FinishSetupToPlay();
				return;
			case MasterAudio.AudioLocation.ResourceFile:
				if (MasterAudio.HasAsyncResourceLoaderFeature() && this.ShouldLoadAsync)
				{
					base.StartCoroutine(AudioResourceOptimizer.PopulateSourcesWithResourceClipAsync(this.ResFileName, this, new Action(this.FinishSetupToPlay), new Action(this.ResourceFailedToLoad)));
				}
				else
				{
					if (!AudioResourceOptimizer.PopulateSourcesWithResourceClip(this.ResFileName, this))
					{
						return;
					}
					this.FinishSetupToPlay();
				}
				return;
			case MasterAudio.AudioLocation.FileOnInternet:
				this.FinishSetupToPlay();
				return;
			default:
				return;
			}
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x00038B6C File Offset: 0x00036D6C
		private void InternetFileFailedToLoad()
		{
			this.internetFileLoadStatus = MasterAudio.InternetFileLoadStatus.Failed;
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x00038B78 File Offset: 0x00036D78
		private void InternetFileLoaded()
		{
			if (MasterAudio.Instance.LogSounds)
			{
				MasterAudio.LogWarning("Internet file: '" + this.internetFileUrl + "' loaded successfully.");
			}
			this.internetFileLoadStatus = MasterAudio.InternetFileLoadStatus.Loaded;
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x00038BB8 File Offset: 0x00036DB8
		private void ResourceFailedToLoad()
		{
			this.Stop(false);
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x00038BC4 File Offset: 0x00036DC4
		private void FinishSetupToPlay()
		{
			if (this.VarAudio.isPlaying || this.VarAudio.time <= 0f)
			{
				if (this.useFades && (this.fadeInTime > 0f || this.fadeOutTime > 0f))
				{
					this.fadeMaxVolume = this._maxVol;
					if (this.fadeInTime > 0f)
					{
						this.VarAudio.volume = 0f;
					}
					if (this.VariationUpdater != null)
					{
						this.VariationUpdater.enabled = true;
						this.VariationUpdater.FadeInOut();
					}
				}
			}
			this.VarAudio.loop = this.AudioLoops;
			if (this._playSndParam.IsPlaying && (this._playSndParam.IsChainLoop || this._playSndParam.IsSingleSubscribedPlay))
			{
				this.VarAudio.loop = false;
			}
			if (!this._playSndParam.IsPlaying)
			{
				return;
			}
			this.ParentGroup.AddActiveAudioSourceId(this.InstanceId);
			if (this.VariationUpdater != null)
			{
				this.VariationUpdater.enabled = true;
				this.VariationUpdater.WaitForSoundFinish(this._playSndParam.DelaySoundTime);
			}
			this._attachToSource = false;
			bool flag = MasterAudio.Instance.prioritizeOnDistance && (MasterAudio.Instance.useClipAgePriority || this.ParentGroup.useClipAgePriority);
			if (!this._playSndParam.AttachToSource && !flag)
			{
				return;
			}
			this._attachToSource = this._playSndParam.AttachToSource;
			if (this.VariationUpdater != null)
			{
				this.VariationUpdater.FollowObject(this._attachToSource, this.ObjectToFollow, flag);
			}
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x00038DA4 File Offset: 0x00036FA4
		public void JumpToTime(float timeToJumpTo)
		{
			if (!this._playSndParam.IsPlaying)
			{
				return;
			}
			this.VarAudio.time = timeToJumpTo;
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x00038DC4 File Offset: 0x00036FC4
		public void AdjustVolume(float volumePercentage)
		{
			if (!this.VarAudio.isPlaying || !this._playSndParam.IsPlaying)
			{
				return;
			}
			float volume = this._playSndParam.GroupCalcVolume * volumePercentage;
			this.VarAudio.volume = volume;
			this._playSndParam.VolumePercentage = volumePercentage;
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x00038E18 File Offset: 0x00037018
		public void Pause()
		{
			if (this.audLocation == MasterAudio.AudioLocation.ResourceFile && !MasterAudio.Instance.resourceClipsPauseDoNotUnload)
			{
				this.Stop(false);
				return;
			}
			this.VarAudio.Pause();
			this.curFadeMode = SoundGroupVariation.FadeMode.None;
			if (this.VariationUpdater != null)
			{
				this.VariationUpdater.StopWaitingForFinish();
			}
			this.MaybeUnloadClip();
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x00038E7C File Offset: 0x0003707C
		private void MaybeUnloadClip()
		{
			if (this.audLocation == MasterAudio.AudioLocation.ResourceFile)
			{
				AudioResourceOptimizer.UnloadClipIfUnused(this._resFileName);
			}
			AudioUtil.UnloadNonPreloadedAudioData(this.VarAudio.clip);
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x00038EA8 File Offset: 0x000370A8
		public void Stop(bool stopEndDetection = false)
		{
			bool flag = false;
			if ((stopEndDetection || this._isWaitingForDelay) && this.VariationUpdater != null)
			{
				this.VariationUpdater.StopWaitingForFinish();
				flag = true;
			}
			this._objectToFollow = null;
			this._objectToTriggerFrom = null;
			this.ParentGroup.RemoveActiveAudioSourceId(this.InstanceId);
			this.VarAudio.Stop();
			this.VarAudio.time = 0f;
			if (this.VariationUpdater != null)
			{
				this.VariationUpdater.StopFollowing();
				this.VariationUpdater.StopFading();
			}
			if (!flag && this.VariationUpdater != null)
			{
				this.VariationUpdater.StopWaitingForFinish();
			}
			this._playSndParam.IsPlaying = false;
			if (this.SoundFinished != null)
			{
				bool flag2 = this._previousSoundFinishedFrame == Time.frameCount;
				this._previousSoundFinishedFrame = Time.frameCount;
				if (!flag2)
				{
					this.SoundFinished();
				}
				this.SoundFinished = null;
			}
			this.Trans.localPosition = Vector3.zero;
			this.MaybeUnloadClip();
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x00038FC8 File Offset: 0x000371C8
		public void FadeToVolume(float newVolume, float fadeTime)
		{
			if (newVolume < 0f || newVolume > 1f)
			{
				Debug.LogError("Illegal volume passed to FadeToVolume: '" + newVolume + "'. Legal volumes are between 0 and 1");
				return;
			}
			if (fadeTime <= 0.1f)
			{
				this.VarAudio.volume = newVolume;
				if (this.VarAudio.volume <= 0f)
				{
					this.Stop(false);
				}
				return;
			}
			if (this.VariationUpdater != null)
			{
				this.VariationUpdater.FadeOverTimeToVolume(newVolume, fadeTime);
			}
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x00039058 File Offset: 0x00037258
		public void FadeOutNow()
		{
			if (MasterAudio.AppIsShuttingDown)
			{
				return;
			}
			if (this.IsPlaying && this.useFades && this.VariationUpdater != null)
			{
				this.VariationUpdater.FadeOutEarly(this.fadeOutTime);
			}
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x000390A8 File Offset: 0x000372A8
		public void FadeOutNow(float fadeTime)
		{
			if (MasterAudio.AppIsShuttingDown)
			{
				return;
			}
			if (this.IsPlaying && this.VariationUpdater != null)
			{
				this.VariationUpdater.FadeOutEarly(fadeTime);
			}
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x000390E8 File Offset: 0x000372E8
		public bool WasTriggeredFromTransform(Transform trans)
		{
			return this.ObjectToFollow == trans || this.ObjectToTriggerFrom == trans;
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06001179 RID: 4473 RVA: 0x00039110 File Offset: 0x00037310
		public AudioDistortionFilter DistortionFilter
		{
			get
			{
				if (this._distFilter != null)
				{
					return this._distFilter;
				}
				this._distFilter = base.GetComponent<AudioDistortionFilter>();
				return this._distFilter;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600117A RID: 4474 RVA: 0x00039148 File Offset: 0x00037348
		public AudioReverbFilter ReverbFilter
		{
			get
			{
				if (this._reverbFilter != null)
				{
					return this._reverbFilter;
				}
				this._reverbFilter = base.GetComponent<AudioReverbFilter>();
				return this._reverbFilter;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x00039180 File Offset: 0x00037380
		public AudioChorusFilter ChorusFilter
		{
			get
			{
				if (this._chorusFilter != null)
				{
					return this._chorusFilter;
				}
				this._chorusFilter = base.GetComponent<AudioChorusFilter>();
				return this._chorusFilter;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600117C RID: 4476 RVA: 0x000391B8 File Offset: 0x000373B8
		public AudioEchoFilter EchoFilter
		{
			get
			{
				if (this._echoFilter != null)
				{
					return this._echoFilter;
				}
				this._echoFilter = base.GetComponent<AudioEchoFilter>();
				return this._echoFilter;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x000391F0 File Offset: 0x000373F0
		public AudioLowPassFilter LowPassFilter
		{
			get
			{
				if (this._lpFilter != null)
				{
					return this._lpFilter;
				}
				this._lpFilter = base.GetComponent<AudioLowPassFilter>();
				return this._lpFilter;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600117E RID: 4478 RVA: 0x00039228 File Offset: 0x00037428
		public AudioHighPassFilter HighPassFilter
		{
			get
			{
				if (this._hpFilter != null)
				{
					return this._hpFilter;
				}
				this._hpFilter = base.GetComponent<AudioHighPassFilter>();
				return this._hpFilter;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x00039260 File Offset: 0x00037460
		// (set) Token: 0x06001180 RID: 4480 RVA: 0x00039268 File Offset: 0x00037468
		public Transform ObjectToFollow
		{
			get
			{
				return this._objectToFollow;
			}
			set
			{
				this._objectToFollow = value;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x00039274 File Offset: 0x00037474
		// (set) Token: 0x06001182 RID: 4482 RVA: 0x0003927C File Offset: 0x0003747C
		public Transform ObjectToTriggerFrom
		{
			get
			{
				return this._objectToTriggerFrom;
			}
			set
			{
				this._objectToTriggerFrom = value;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x00039288 File Offset: 0x00037488
		public bool HasActiveFXFilter
		{
			get
			{
				return (this.HighPassFilter != null && this.HighPassFilter.enabled) || (this.LowPassFilter != null && this.LowPassFilter.enabled) || (this.ReverbFilter != null && this.ReverbFilter.enabled) || (this.DistortionFilter != null && this.DistortionFilter.enabled) || (this.EchoFilter != null && this.EchoFilter.enabled) || (this.ChorusFilter != null && this.ChorusFilter.enabled);
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x00039368 File Offset: 0x00037568
		public MasterAudioGroup ParentGroup
		{
			get
			{
				if (this.Trans.parent == null)
				{
					return null;
				}
				if (this._parentGroupScript == null)
				{
					this._parentGroupScript = this.Trans.parent.GetComponent<MasterAudioGroup>();
				}
				if (this._parentGroupScript == null)
				{
					Debug.LogError("The Group that Sound Variation '" + base.name + "' is in does not have a MasterAudioGroup script in it!");
				}
				return this._parentGroupScript;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x000393E8 File Offset: 0x000375E8
		public float OriginalPitch
		{
			get
			{
				if (this.original_pitch == 0f)
				{
					this.original_pitch = this.VarAudio.pitch;
				}
				return this.original_pitch;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06001186 RID: 4486 RVA: 0x00039414 File Offset: 0x00037614
		public bool IsAvailableToPlay
		{
			get
			{
				return this.weight != 0 && ((!this._playSndParam.IsPlaying && this.VarAudio.time == 0f) || AudioUtil.GetAudioPlayedPercentage(this.VarAudio) >= (float)this.ParentGroup.retriggerPercentage);
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x00039474 File Offset: 0x00037674
		// (set) Token: 0x06001188 RID: 4488 RVA: 0x0003947C File Offset: 0x0003767C
		public float LastTimePlayed { get; set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x00039488 File Offset: 0x00037688
		private int InstanceId
		{
			get
			{
				if (this._instanceId < 0)
				{
					this._instanceId = base.GetInstanceID();
				}
				return this._instanceId;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600118A RID: 4490 RVA: 0x000394A8 File Offset: 0x000376A8
		public Transform Trans
		{
			get
			{
				if (this._trans != null)
				{
					return this._trans;
				}
				this._trans = base.transform;
				return this._trans;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x000394E0 File Offset: 0x000376E0
		public GameObject GameObj
		{
			get
			{
				if (this._go != null)
				{
					return this._go;
				}
				this._go = base.gameObject;
				return this._go;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600118C RID: 4492 RVA: 0x00039518 File Offset: 0x00037718
		public AudioSource VarAudio
		{
			get
			{
				if (this._audioSource != null)
				{
					return this._audioSource;
				}
				this._audioSource = base.GetComponent<AudioSource>();
				return this._audioSource;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x00039550 File Offset: 0x00037750
		public bool AudioLoops
		{
			get
			{
				if (this._audioLoops == null)
				{
					this._audioLoops = new bool?(this.VarAudio.loop);
				}
				return this._audioLoops.Value;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600118E RID: 4494 RVA: 0x00039590 File Offset: 0x00037790
		public string ResFileName
		{
			get
			{
				if (string.IsNullOrEmpty(this._resFileName))
				{
					this._resFileName = AudioResourceOptimizer.GetLocalizedFileName(this.useLocalization, this.resourceFileName);
				}
				return this._resFileName;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x000395C0 File Offset: 0x000377C0
		public SoundGroupVariationUpdater VariationUpdater
		{
			get
			{
				if (this._varUpdater != null)
				{
					return this._varUpdater;
				}
				this._varUpdater = base.GetComponent<SoundGroupVariationUpdater>();
				return this._varUpdater;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06001190 RID: 4496 RVA: 0x000395F8 File Offset: 0x000377F8
		// (set) Token: 0x06001191 RID: 4497 RVA: 0x00039600 File Offset: 0x00037800
		public bool IsWaitingForDelay
		{
			get
			{
				return this._isWaitingForDelay;
			}
			set
			{
				this._isWaitingForDelay = value;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x0003960C File Offset: 0x0003780C
		public SoundGroupVariation.PlaySoundParams PlaySoundParm
		{
			get
			{
				return this._playSndParam;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x00039614 File Offset: 0x00037814
		public bool IsPlaying
		{
			get
			{
				return this._playSndParam.IsPlaying;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06001194 RID: 4500 RVA: 0x00039624 File Offset: 0x00037824
		// (set) Token: 0x06001195 RID: 4501 RVA: 0x00039634 File Offset: 0x00037834
		public float SetGroupVolume
		{
			get
			{
				return this._playSndParam.GroupCalcVolume;
			}
			set
			{
				this._playSndParam.GroupCalcVolume = value;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x00039644 File Offset: 0x00037844
		private bool ShouldLoadAsync
		{
			get
			{
				return MasterAudio.Instance.resourceClipsAllLoadAsync || this.ParentGroup.resourceClipsAllLoadAsync;
			}
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x00039664 File Offset: 0x00037864
		public void ClearSubscribers()
		{
			this.SoundFinished = null;
		}

		// Token: 0x04000B99 RID: 2969
		public int weight = 1;

		// Token: 0x04000B9A RID: 2970
		public bool useLocalization;

		// Token: 0x04000B9B RID: 2971
		public bool useRandomPitch;

		// Token: 0x04000B9C RID: 2972
		public SoundGroupVariation.RandomPitchMode randomPitchMode;

		// Token: 0x04000B9D RID: 2973
		public float randomPitchMin;

		// Token: 0x04000B9E RID: 2974
		public float randomPitchMax;

		// Token: 0x04000B9F RID: 2975
		public bool useRandomVolume;

		// Token: 0x04000BA0 RID: 2976
		public SoundGroupVariation.RandomVolumeMode randomVolumeMode;

		// Token: 0x04000BA1 RID: 2977
		public float randomVolumeMin;

		// Token: 0x04000BA2 RID: 2978
		public float randomVolumeMax;

		// Token: 0x04000BA3 RID: 2979
		public MasterAudio.AudioLocation audLocation;

		// Token: 0x04000BA4 RID: 2980
		public string resourceFileName;

		// Token: 0x04000BA5 RID: 2981
		public string internetFileUrl;

		// Token: 0x04000BA6 RID: 2982
		public MasterAudio.InternetFileLoadStatus internetFileLoadStatus;

		// Token: 0x04000BA7 RID: 2983
		public float fxTailTime;

		// Token: 0x04000BA8 RID: 2984
		public float original_pitch;

		// Token: 0x04000BA9 RID: 2985
		public bool isExpanded = true;

		// Token: 0x04000BAA RID: 2986
		public bool isChecked = true;

		// Token: 0x04000BAB RID: 2987
		public bool useFades;

		// Token: 0x04000BAC RID: 2988
		public float fadeInTime;

		// Token: 0x04000BAD RID: 2989
		public float fadeOutTime;

		// Token: 0x04000BAE RID: 2990
		public bool useRandomStartTime;

		// Token: 0x04000BAF RID: 2991
		public float randomStartMinPercent;

		// Token: 0x04000BB0 RID: 2992
		public float randomStartMaxPercent;

		// Token: 0x04000BB1 RID: 2993
		public bool useIntroSilence;

		// Token: 0x04000BB2 RID: 2994
		public float introSilenceMin;

		// Token: 0x04000BB3 RID: 2995
		public float introSilenceMax;

		// Token: 0x04000BB4 RID: 2996
		public float fadeMaxVolume;

		// Token: 0x04000BB5 RID: 2997
		public SoundGroupVariation.FadeMode curFadeMode;

		// Token: 0x04000BB6 RID: 2998
		public SoundGroupVariation.DetectEndMode curDetectEndMode;

		// Token: 0x04000BB7 RID: 2999
		public int frames;

		// Token: 0x04000BB8 RID: 3000
		private AudioSource _audioSource;

		// Token: 0x04000BB9 RID: 3001
		private readonly SoundGroupVariation.PlaySoundParams _playSndParam = new SoundGroupVariation.PlaySoundParams(string.Empty, 1f, 1f, new float?(1f), null, false, 0f, false, false);

		// Token: 0x04000BBA RID: 3002
		private AudioDistortionFilter _distFilter;

		// Token: 0x04000BBB RID: 3003
		private AudioEchoFilter _echoFilter;

		// Token: 0x04000BBC RID: 3004
		private AudioHighPassFilter _hpFilter;

		// Token: 0x04000BBD RID: 3005
		private AudioLowPassFilter _lpFilter;

		// Token: 0x04000BBE RID: 3006
		private AudioReverbFilter _reverbFilter;

		// Token: 0x04000BBF RID: 3007
		private AudioChorusFilter _chorusFilter;

		// Token: 0x04000BC0 RID: 3008
		private bool _isWaitingForDelay;

		// Token: 0x04000BC1 RID: 3009
		private float _maxVol = 1f;

		// Token: 0x04000BC2 RID: 3010
		private int _instanceId = -1;

		// Token: 0x04000BC3 RID: 3011
		private bool? _audioLoops;

		// Token: 0x04000BC4 RID: 3012
		private SoundGroupVariationUpdater _varUpdater;

		// Token: 0x04000BC5 RID: 3013
		private int _previousSoundFinishedFrame = -1;

		// Token: 0x04000BC6 RID: 3014
		private Transform _trans;

		// Token: 0x04000BC7 RID: 3015
		private GameObject _go;

		// Token: 0x04000BC8 RID: 3016
		private AudioSource _aud;

		// Token: 0x04000BC9 RID: 3017
		private Transform _objectToFollow;

		// Token: 0x04000BCA RID: 3018
		private Transform _objectToTriggerFrom;

		// Token: 0x04000BCB RID: 3019
		private MasterAudioGroup _parentGroupScript;

		// Token: 0x04000BCC RID: 3020
		private bool _attachToSource;

		// Token: 0x04000BCD RID: 3021
		private string _resFileName = string.Empty;

		// Token: 0x02000230 RID: 560
		public class PlaySoundParams
		{
			// Token: 0x06001198 RID: 4504 RVA: 0x00039670 File Offset: 0x00037870
			public PlaySoundParams(string soundType, float volPercent, float groupCalcVolume, float? pitch, Transform sourceTrans, bool attach, float delaySoundTime, bool isChainLoop, bool isSingleSubscribedPlay)
			{
				this.SoundType = soundType;
				this.VolumePercentage = volPercent;
				this.GroupCalcVolume = groupCalcVolume;
				this.Pitch = pitch;
				this.SourceTrans = sourceTrans;
				this.AttachToSource = attach;
				this.DelaySoundTime = delaySoundTime;
				this.IsChainLoop = isChainLoop;
				this.IsSingleSubscribedPlay = isSingleSubscribedPlay;
				this.IsPlaying = false;
			}

			// Token: 0x04000BD0 RID: 3024
			public string SoundType;

			// Token: 0x04000BD1 RID: 3025
			public float VolumePercentage;

			// Token: 0x04000BD2 RID: 3026
			public float? Pitch;

			// Token: 0x04000BD3 RID: 3027
			public Transform SourceTrans;

			// Token: 0x04000BD4 RID: 3028
			public bool AttachToSource;

			// Token: 0x04000BD5 RID: 3029
			public float DelaySoundTime;

			// Token: 0x04000BD6 RID: 3030
			public bool IsChainLoop;

			// Token: 0x04000BD7 RID: 3031
			public bool IsSingleSubscribedPlay;

			// Token: 0x04000BD8 RID: 3032
			public float GroupCalcVolume;

			// Token: 0x04000BD9 RID: 3033
			public bool IsPlaying;
		}

		// Token: 0x02000231 RID: 561
		public enum FadeMode
		{
			// Token: 0x04000BDB RID: 3035
			None,
			// Token: 0x04000BDC RID: 3036
			FadeInOut,
			// Token: 0x04000BDD RID: 3037
			FadeOutEarly,
			// Token: 0x04000BDE RID: 3038
			GradualFade
		}

		// Token: 0x02000232 RID: 562
		public enum RandomPitchMode
		{
			// Token: 0x04000BE0 RID: 3040
			AddToClipPitch,
			// Token: 0x04000BE1 RID: 3041
			IgnoreClipPitch
		}

		// Token: 0x02000233 RID: 563
		public enum RandomVolumeMode
		{
			// Token: 0x04000BE3 RID: 3043
			AddToClipVolume,
			// Token: 0x04000BE4 RID: 3044
			IgnoreClipVolume
		}

		// Token: 0x02000234 RID: 564
		public enum DetectEndMode
		{
			// Token: 0x04000BE6 RID: 3046
			None,
			// Token: 0x04000BE7 RID: 3047
			DetectEnd
		}

		// Token: 0x02000E21 RID: 3617
		// (Invoke) Token: 0x06006E42 RID: 28226
		public delegate void SoundFinishedEventHandler();
	}
}
