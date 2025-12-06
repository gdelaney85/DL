using System;
using System.Collections.Generic;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000254 RID: 596
	public class SoundGroupOrganizer : MonoBehaviour
	{
		// Token: 0x060012C6 RID: 4806 RVA: 0x00041E1C File Offset: 0x0004001C
		private void Awake()
		{
			Debug.LogError("You have a Sound Group Organizer prefab in this Scene. You should never play a Scene with that type of prefab as it could take up tremendous amounts of audio memory. Please use a Sandbox Scene for that, which is only used to make changes to that prefab and apply them. This Sandbox Scene should never be a Scene that is played in the game.");
		}

		// Token: 0x04000D35 RID: 3381
		public GameObject dynGroupTemplate;

		// Token: 0x04000D36 RID: 3382
		public GameObject dynVariationTemplate;

		// Token: 0x04000D37 RID: 3383
		public GameObject maGroupTemplate;

		// Token: 0x04000D38 RID: 3384
		public GameObject maVariationTemplate;

		// Token: 0x04000D39 RID: 3385
		public MasterAudio.DragGroupMode curDragGroupMode;

		// Token: 0x04000D3A RID: 3386
		public MasterAudio.AudioLocation bulkVariationMode;

		// Token: 0x04000D3B RID: 3387
		public SystemLanguage previewLanguage = SystemLanguage.English;

		// Token: 0x04000D3C RID: 3388
		public bool useTextGroupFilter;

		// Token: 0x04000D3D RID: 3389
		public string textGroupFilter = string.Empty;

		// Token: 0x04000D3E RID: 3390
		public SoundGroupOrganizer.TransferMode transMode;

		// Token: 0x04000D3F RID: 3391
		public GameObject sourceObject;

		// Token: 0x04000D40 RID: 3392
		public List<SoundGroupOrganizer.SoundGroupSelection> selectedSourceSoundGroups = new List<SoundGroupOrganizer.SoundGroupSelection>();

		// Token: 0x04000D41 RID: 3393
		public GameObject destObject;

		// Token: 0x04000D42 RID: 3394
		public List<SoundGroupOrganizer.SoundGroupSelection> selectedDestSoundGroups = new List<SoundGroupOrganizer.SoundGroupSelection>();

		// Token: 0x04000D43 RID: 3395
		public SoundGroupOrganizer.MAItemType itemType;

		// Token: 0x04000D44 RID: 3396
		public List<SoundGroupOrganizer.CustomEventSelection> selectedSourceCustomEvents = new List<SoundGroupOrganizer.CustomEventSelection>();

		// Token: 0x04000D45 RID: 3397
		public List<SoundGroupOrganizer.CustomEventSelection> selectedDestCustomEvents = new List<SoundGroupOrganizer.CustomEventSelection>();

		// Token: 0x04000D46 RID: 3398
		public List<CustomEvent> customEvents = new List<CustomEvent>();

		// Token: 0x04000D47 RID: 3399
		public string newEventName = "my event";

		// Token: 0x02000255 RID: 597
		public class CustomEventSelection
		{
			// Token: 0x060012C7 RID: 4807 RVA: 0x00041E28 File Offset: 0x00040028
			public CustomEventSelection(CustomEvent cEvent, bool isSelected)
			{
				this.Event = cEvent;
				this.IsSelected = isSelected;
			}

			// Token: 0x04000D48 RID: 3400
			public CustomEvent Event;

			// Token: 0x04000D49 RID: 3401
			public bool IsSelected;
		}

		// Token: 0x02000256 RID: 598
		public class SoundGroupSelection
		{
			// Token: 0x060012C8 RID: 4808 RVA: 0x00041E40 File Offset: 0x00040040
			public SoundGroupSelection(GameObject go, bool isSelected)
			{
				this.Go = go;
				this.IsSelected = isSelected;
			}

			// Token: 0x04000D4A RID: 3402
			public GameObject Go;

			// Token: 0x04000D4B RID: 3403
			public bool IsSelected;
		}

		// Token: 0x02000257 RID: 599
		public enum MAItemType
		{
			// Token: 0x04000D4D RID: 3405
			SoundGroups,
			// Token: 0x04000D4E RID: 3406
			CustomEvents
		}

		// Token: 0x02000258 RID: 600
		public enum TransferMode
		{
			// Token: 0x04000D50 RID: 3408
			None,
			// Token: 0x04000D51 RID: 3409
			Import,
			// Token: 0x04000D52 RID: 3410
			Export
		}
	}
}
