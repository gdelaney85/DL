using System;
using System.Collections.Generic;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000222 RID: 546
	[Serializable]
	public class FootstepGroup
	{
		// Token: 0x04000B2A RID: 2858
		public bool isExpanded = true;

		// Token: 0x04000B2B RID: 2859
		public bool useLayerFilter;

		// Token: 0x04000B2C RID: 2860
		public bool useTagFilter;

		// Token: 0x04000B2D RID: 2861
		public List<int> matchingLayers = new List<int>
		{
			0
		};

		// Token: 0x04000B2E RID: 2862
		public List<string> matchingTags = new List<string>
		{
			"Default"
		};

		// Token: 0x04000B2F RID: 2863
		public string soundType = "[None]";

		// Token: 0x04000B30 RID: 2864
		public EventSounds.VariationType variationType = EventSounds.VariationType.PlayRandom;

		// Token: 0x04000B31 RID: 2865
		public string variationName = string.Empty;

		// Token: 0x04000B32 RID: 2866
		public float volume = 1f;

		// Token: 0x04000B33 RID: 2867
		public bool useFixedPitch;

		// Token: 0x04000B34 RID: 2868
		public float pitch = 1f;

		// Token: 0x04000B35 RID: 2869
		public float delaySound;
	}
}
