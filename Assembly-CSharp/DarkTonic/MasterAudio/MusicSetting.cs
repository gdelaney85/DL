using System;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x0200022D RID: 557
	[Serializable]
	public class MusicSetting
	{
		// Token: 0x04000B88 RID: 2952
		public string alias = string.Empty;

		// Token: 0x04000B89 RID: 2953
		public MasterAudio.AudioLocation audLocation;

		// Token: 0x04000B8A RID: 2954
		public AudioClip clip;

		// Token: 0x04000B8B RID: 2955
		public string songName = string.Empty;

		// Token: 0x04000B8C RID: 2956
		public string resourceFileName = string.Empty;

		// Token: 0x04000B8D RID: 2957
		public bool download;

		// Token: 0x04000B8E RID: 2958
		public float volume = 1f;

		// Token: 0x04000B8F RID: 2959
		public float pitch = 1f;

		// Token: 0x04000B90 RID: 2960
		public bool isExpanded = true;

		// Token: 0x04000B91 RID: 2961
		public bool isLoop;

		// Token: 0x04000B92 RID: 2962
		public float customStartTime;

		// Token: 0x04000B93 RID: 2963
		public int lastKnownTimePoint;

		// Token: 0x04000B94 RID: 2964
		public int songIndex;

		// Token: 0x04000B95 RID: 2965
		public bool songStartedEventExpanded;

		// Token: 0x04000B96 RID: 2966
		public string songStartedCustomEvent = string.Empty;

		// Token: 0x04000B97 RID: 2967
		public bool songChangedEventExpanded;

		// Token: 0x04000B98 RID: 2968
		public string songChangedCustomEvent = string.Empty;
	}
}
