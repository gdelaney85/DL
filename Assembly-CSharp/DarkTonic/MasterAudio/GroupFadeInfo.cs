using System;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000224 RID: 548
	[Serializable]
	public class GroupFadeInfo
	{
		// Token: 0x04000B3F RID: 2879
		public MasterAudioGroup ActingGroup;

		// Token: 0x04000B40 RID: 2880
		public string NameOfGroup;

		// Token: 0x04000B41 RID: 2881
		public float TargetVolume;

		// Token: 0x04000B42 RID: 2882
		public float VolumeStep;

		// Token: 0x04000B43 RID: 2883
		public bool IsActive = true;

		// Token: 0x04000B44 RID: 2884
		public Action completionAction;
	}
}
