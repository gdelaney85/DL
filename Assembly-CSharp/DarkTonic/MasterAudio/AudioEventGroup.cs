using System;
using System.Collections.Generic;

namespace DarkTonic.MasterAudio
{
	// Token: 0x0200021B RID: 539
	[Serializable]
	public class AudioEventGroup
	{
		// Token: 0x04000AC1 RID: 2753
		public bool isExpanded = true;

		// Token: 0x04000AC2 RID: 2754
		public bool useLayerFilter;

		// Token: 0x04000AC3 RID: 2755
		public bool useTagFilter;

		// Token: 0x04000AC4 RID: 2756
		public List<int> matchingLayers = new List<int>
		{
			0
		};

		// Token: 0x04000AC5 RID: 2757
		public List<string> matchingTags = new List<string>
		{
			"Default"
		};

		// Token: 0x04000AC6 RID: 2758
		public bool customSoundActive;

		// Token: 0x04000AC7 RID: 2759
		public bool isCustomEvent;

		// Token: 0x04000AC8 RID: 2760
		public string customEventName = string.Empty;

		// Token: 0x04000AC9 RID: 2761
		public bool mechanimEventActive;

		// Token: 0x04000ACA RID: 2762
		public bool isMechanimStateCheckEvent;

		// Token: 0x04000ACB RID: 2763
		public string mechanimStateName = string.Empty;

		// Token: 0x04000ACC RID: 2764
		public bool mechEventPlayedForState;

		// Token: 0x04000ACD RID: 2765
		public List<AudioEvent> SoundEvents = new List<AudioEvent>();

		// Token: 0x04000ACE RID: 2766
		public EventSounds.PreviousSoundStopMode mouseDragStopMode;

		// Token: 0x04000ACF RID: 2767
		public float mouseDragFadeOutTime = 1f;

		// Token: 0x04000AD0 RID: 2768
		public EventSounds.RetriggerLimMode retriggerLimitMode;

		// Token: 0x04000AD1 RID: 2769
		public int limitPerXFrm;

		// Token: 0x04000AD2 RID: 2770
		public float limitPerXSec;

		// Token: 0x04000AD3 RID: 2771
		public int triggeredLastFrame = -100;

		// Token: 0x04000AD4 RID: 2772
		public float triggeredLastTime = -100f;

		// Token: 0x04000AD5 RID: 2773
		public float sliderValue;
	}
}
