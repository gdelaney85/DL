using System;

namespace DarkTonic.MasterAudio
{
	// Token: 0x0200021D RID: 541
	[Serializable]
	public class BusFadeInfo
	{
		// Token: 0x04000AD7 RID: 2775
		public string NameOfBus;

		// Token: 0x04000AD8 RID: 2776
		public GroupBus ActingBus;

		// Token: 0x04000AD9 RID: 2777
		public float TargetVolume;

		// Token: 0x04000ADA RID: 2778
		public float VolumeStep;

		// Token: 0x04000ADB RID: 2779
		public bool IsActive = true;

		// Token: 0x04000ADC RID: 2780
		public Action completionAction;
	}
}
