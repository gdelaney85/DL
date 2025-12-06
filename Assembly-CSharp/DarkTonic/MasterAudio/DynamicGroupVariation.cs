using System;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000220 RID: 544
	public class DynamicGroupVariation : MonoBehaviour
	{
		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06001135 RID: 4405 RVA: 0x00037C1C File Offset: 0x00035E1C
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

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x00037C54 File Offset: 0x00035E54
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

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06001137 RID: 4407 RVA: 0x00037C8C File Offset: 0x00035E8C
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

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06001138 RID: 4408 RVA: 0x00037CC4 File Offset: 0x00035EC4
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

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06001139 RID: 4409 RVA: 0x00037CFC File Offset: 0x00035EFC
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

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600113A RID: 4410 RVA: 0x00037D34 File Offset: 0x00035F34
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

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600113B RID: 4411 RVA: 0x00037D6C File Offset: 0x00035F6C
		public DynamicSoundGroup ParentGroup
		{
			get
			{
				if (this._parentGroupScript == null)
				{
					this._parentGroupScript = this.Trans.parent.GetComponent<DynamicSoundGroup>();
				}
				if (this._parentGroupScript == null)
				{
					Debug.LogError("The Group that Dynamic Sound Variation '" + base.name + "' is in does not have a DynamicSoundGroup script in it!");
				}
				return this._parentGroupScript;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600113C RID: 4412 RVA: 0x00037DD4 File Offset: 0x00035FD4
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

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600113D RID: 4413 RVA: 0x00037E0C File Offset: 0x0003600C
		public bool HasActiveFXFilter
		{
			get
			{
				return (this.HighPassFilter != null && this.HighPassFilter.enabled) || (this.LowPassFilter != null && this.LowPassFilter.enabled) || (this.ReverbFilter != null && this.ReverbFilter.enabled) || (this.DistortionFilter != null && this.DistortionFilter.enabled) || (this.EchoFilter != null && this.EchoFilter.enabled) || (this.ChorusFilter != null && this.ChorusFilter.enabled);
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600113E RID: 4414 RVA: 0x00037EEC File Offset: 0x000360EC
		public AudioSource VarAudio
		{
			get
			{
				if (this._aud != null)
				{
					return this._aud;
				}
				this._aud = base.GetComponent<AudioSource>();
				return this._aud;
			}
		}

		// Token: 0x04000AE5 RID: 2789
		public bool useLocalization;

		// Token: 0x04000AE6 RID: 2790
		public bool useRandomPitch;

		// Token: 0x04000AE7 RID: 2791
		public SoundGroupVariation.RandomPitchMode randomPitchMode;

		// Token: 0x04000AE8 RID: 2792
		public float randomPitchMin;

		// Token: 0x04000AE9 RID: 2793
		public float randomPitchMax;

		// Token: 0x04000AEA RID: 2794
		public bool useRandomVolume;

		// Token: 0x04000AEB RID: 2795
		public SoundGroupVariation.RandomVolumeMode randomVolumeMode;

		// Token: 0x04000AEC RID: 2796
		public float randomVolumeMin;

		// Token: 0x04000AED RID: 2797
		public float randomVolumeMax;

		// Token: 0x04000AEE RID: 2798
		public int weight = 1;

		// Token: 0x04000AEF RID: 2799
		public MasterAudio.AudioLocation audLocation;

		// Token: 0x04000AF0 RID: 2800
		public string resourceFileName;

		// Token: 0x04000AF1 RID: 2801
		public string internetFileUrl;

		// Token: 0x04000AF2 RID: 2802
		public bool isExpanded = true;

		// Token: 0x04000AF3 RID: 2803
		public bool isChecked = true;

		// Token: 0x04000AF4 RID: 2804
		public float fxTailTime;

		// Token: 0x04000AF5 RID: 2805
		public bool useFades;

		// Token: 0x04000AF6 RID: 2806
		public float fadeInTime;

		// Token: 0x04000AF7 RID: 2807
		public float fadeOutTime;

		// Token: 0x04000AF8 RID: 2808
		public bool useIntroSilence;

		// Token: 0x04000AF9 RID: 2809
		public float introSilenceMin;

		// Token: 0x04000AFA RID: 2810
		public float introSilenceMax;

		// Token: 0x04000AFB RID: 2811
		public bool useRandomStartTime;

		// Token: 0x04000AFC RID: 2812
		public float randomStartMinPercent;

		// Token: 0x04000AFD RID: 2813
		public float randomStartMaxPercent;

		// Token: 0x04000AFE RID: 2814
		private AudioDistortionFilter _distFilter;

		// Token: 0x04000AFF RID: 2815
		private AudioEchoFilter _echoFilter;

		// Token: 0x04000B00 RID: 2816
		private AudioHighPassFilter _hpFilter;

		// Token: 0x04000B01 RID: 2817
		private AudioLowPassFilter _lpFilter;

		// Token: 0x04000B02 RID: 2818
		private AudioReverbFilter _reverbFilter;

		// Token: 0x04000B03 RID: 2819
		private AudioChorusFilter _chorusFilter;

		// Token: 0x04000B04 RID: 2820
		private DynamicSoundGroup _parentGroupScript;

		// Token: 0x04000B05 RID: 2821
		private Transform _trans;

		// Token: 0x04000B06 RID: 2822
		private AudioSource _aud;
	}
}
