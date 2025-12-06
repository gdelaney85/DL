using System;
using System.Collections.Generic;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000221 RID: 545
	public class DynamicSoundGroup : MonoBehaviour
	{
		// Token: 0x04000B07 RID: 2823
		public GameObject variationTemplate;

		// Token: 0x04000B08 RID: 2824
		public bool alwaysHighestPriority;

		// Token: 0x04000B09 RID: 2825
		public float groupMasterVolume = 1f;

		// Token: 0x04000B0A RID: 2826
		public int retriggerPercentage = 50;

		// Token: 0x04000B0B RID: 2827
		public MasterAudioGroup.VariationSequence curVariationSequence;

		// Token: 0x04000B0C RID: 2828
		public bool useInactivePeriodPoolRefill;

		// Token: 0x04000B0D RID: 2829
		public float inactivePeriodSeconds = 5f;

		// Token: 0x04000B0E RID: 2830
		public MasterAudioGroup.VariationMode curVariationMode;

		// Token: 0x04000B0F RID: 2831
		public MasterAudio.AudioLocation bulkVariationMode;

		// Token: 0x04000B10 RID: 2832
		public float chainLoopDelayMin;

		// Token: 0x04000B11 RID: 2833
		public float chainLoopDelayMax;

		// Token: 0x04000B12 RID: 2834
		public MasterAudioGroup.ChainedLoopLoopMode chainLoopMode;

		// Token: 0x04000B13 RID: 2835
		public int chainLoopNumLoops;

		// Token: 0x04000B14 RID: 2836
		public bool useDialogFadeOut;

		// Token: 0x04000B15 RID: 2837
		public float dialogFadeOutTime = 0.5f;

		// Token: 0x04000B16 RID: 2838
		public bool resourceClipsAllLoadAsync = true;

		// Token: 0x04000B17 RID: 2839
		public bool logSound;

		// Token: 0x04000B18 RID: 2840
		public bool soundPlayedEventActive;

		// Token: 0x04000B19 RID: 2841
		public string soundPlayedCustomEvent = string.Empty;

		// Token: 0x04000B1A RID: 2842
		public int busIndex = -1;

		// Token: 0x04000B1B RID: 2843
		public MasterAudio.ItemSpatialBlendType spatialBlendType = MasterAudio.ItemSpatialBlendType.ForceTo3D;

		// Token: 0x04000B1C RID: 2844
		public float spatialBlend = 1f;

		// Token: 0x04000B1D RID: 2845
		public string busName = string.Empty;

		// Token: 0x04000B1E RID: 2846
		public MasterAudioGroup.LimitMode limitMode;

		// Token: 0x04000B1F RID: 2847
		public int limitPerXFrames = 1;

		// Token: 0x04000B20 RID: 2848
		public float minimumTimeBetween = 0.1f;

		// Token: 0x04000B21 RID: 2849
		public bool limitPolyphony;

		// Token: 0x04000B22 RID: 2850
		public int voiceLimitCount = 1;

		// Token: 0x04000B23 RID: 2851
		public MasterAudioGroup.TargetDespawnedBehavior targetDespawnedBehavior = MasterAudioGroup.TargetDespawnedBehavior.FadeOut;

		// Token: 0x04000B24 RID: 2852
		public float despawnFadeTime = 0.3f;

		// Token: 0x04000B25 RID: 2853
		public bool copySettingsExpanded;

		// Token: 0x04000B26 RID: 2854
		public int selectedVariationIndex;

		// Token: 0x04000B27 RID: 2855
		public MasterAudioGroup.ChildGroupMode childGroupMode;

		// Token: 0x04000B28 RID: 2856
		public List<string> childSoundGroups = new List<string>();

		// Token: 0x04000B29 RID: 2857
		public List<DynamicGroupVariation> groupVariations = new List<DynamicGroupVariation>();
	}
}
