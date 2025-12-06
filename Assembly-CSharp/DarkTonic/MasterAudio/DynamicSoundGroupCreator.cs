using System;
using System.Collections.Generic;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x0200025E RID: 606
	public class DynamicSoundGroupCreator : MonoBehaviour
	{
		// Token: 0x060012DD RID: 4829 RVA: 0x000421CC File Offset: 0x000403CC
		private void Awake()
		{
			this._trans = base.transform;
			this._hasCreated = false;
			AudioSource component = base.GetComponent<AudioSource>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x00042208 File Offset: 0x00040408
		private void OnEnable()
		{
			this.CreateItemsIfReady();
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00042210 File Offset: 0x00040410
		private void Start()
		{
			this.CreateItemsIfReady();
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x00042218 File Offset: 0x00040418
		private void OnDisable()
		{
			if (MasterAudio.AppIsShuttingDown)
			{
				return;
			}
			if (!this.removeGroupsOnSceneChange)
			{
				return;
			}
			if (MasterAudio.SafeInstance != null)
			{
				this.RemoveItems();
			}
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x00042248 File Offset: 0x00040448
		private void CreateItemsIfReady()
		{
			if (this.createOnAwake && MasterAudio.SoundsReady && !this._hasCreated)
			{
				this.CreateItems();
			}
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x0004227C File Offset: 0x0004047C
		public void RemoveItems()
		{
			for (int i = 0; i < this.groupBuses.Count; i++)
			{
				GroupBus groupBus = this.groupBuses[i];
				if (!groupBus.isExisting)
				{
					MasterAudio.DeleteBusByName(groupBus.busName);
				}
			}
			for (int j = 0; j < this._groupsToRemove.Count; j++)
			{
				MasterAudio.RemoveSoundGroup(this._groupsToRemove[j]);
			}
			this._groupsToRemove.Clear();
			for (int k = 0; k < this.customEventsToCreate.Count; k++)
			{
				CustomEvent customEvent = this.customEventsToCreate[k];
				MasterAudio.DeleteCustomEvent(customEvent.EventName);
			}
			for (int l = 0; l < this.musicPlaylists.Count; l++)
			{
				MasterAudio.Playlist playlist = this.musicPlaylists[l];
				MasterAudio.DeletePlaylist(playlist.playlistName);
			}
			if (this.reUseMode == DynamicSoundGroupCreator.CreateItemsWhen.EveryEnable)
			{
				this._hasCreated = false;
			}
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x0004238C File Offset: 0x0004058C
		public void CreateItems()
		{
			if (this._hasCreated)
			{
				Debug.LogWarning("DynamicSoundGroupCreator '" + base.transform.name + "' has already created its items. Cannot create again.");
				return;
			}
			MasterAudio instance = MasterAudio.Instance;
			if (instance == null)
			{
				return;
			}
			this.PopulateGroupData();
			for (int i = 0; i < this.groupBuses.Count; i++)
			{
				GroupBus groupBus = this.groupBuses[i];
				if (groupBus.isExisting)
				{
					if (MasterAudio.GrabBusByName(groupBus.busName) == null)
					{
						MasterAudio.LogWarning(string.Concat(new string[]
						{
							"Existing bus '",
							groupBus.busName,
							"' was not found, specified in prefab '",
							base.name,
							"'."
						}));
					}
				}
				else if (MasterAudio.CreateBus(groupBus.busName, this.errorOnDuplicates))
				{
					GroupBus groupBus2 = MasterAudio.GrabBusByName(groupBus.busName);
					if (groupBus2 != null)
					{
						if (PersistentAudioSettings.GetBusVolume(groupBus.busName) == null)
						{
							groupBus2.volume = groupBus.volume;
						}
						groupBus2.voiceLimit = groupBus.voiceLimit;
						groupBus2.stopOldest = groupBus.stopOldest;
						groupBus2.mixerChannel = groupBus.mixerChannel;
					}
				}
			}
			for (int j = 0; j < this._groupsToCreate.Count; j++)
			{
				DynamicSoundGroup dynamicSoundGroup = this._groupsToCreate[j];
				string busName = string.Empty;
				int num = (dynamicSoundGroup.busIndex != -1) ? dynamicSoundGroup.busIndex : 0;
				if (num >= DynamicSoundGroupCreator.HardCodedBusOptions)
				{
					GroupBus groupBus3 = this.groupBuses[num - DynamicSoundGroupCreator.HardCodedBusOptions];
					busName = groupBus3.busName;
				}
				dynamicSoundGroup.busName = busName;
				Transform transform = MasterAudio.CreateNewSoundGroup(dynamicSoundGroup, this._trans.name, this.errorOnDuplicates);
				for (int k = 0; k < dynamicSoundGroup.groupVariations.Count; k++)
				{
					DynamicGroupVariation dynamicGroupVariation = dynamicSoundGroup.groupVariations[k];
					if (dynamicGroupVariation.LowPassFilter != null)
					{
						UnityEngine.Object.Destroy(dynamicGroupVariation.LowPassFilter);
					}
					if (dynamicGroupVariation.HighPassFilter != null)
					{
						UnityEngine.Object.Destroy(dynamicGroupVariation.HighPassFilter);
					}
					if (dynamicGroupVariation.DistortionFilter != null)
					{
						UnityEngine.Object.Destroy(dynamicGroupVariation.DistortionFilter);
					}
					if (dynamicGroupVariation.ChorusFilter != null)
					{
						UnityEngine.Object.Destroy(dynamicGroupVariation.ChorusFilter);
					}
					if (dynamicGroupVariation.EchoFilter != null)
					{
						UnityEngine.Object.Destroy(dynamicGroupVariation.EchoFilter);
					}
					if (dynamicGroupVariation.ReverbFilter != null)
					{
						UnityEngine.Object.Destroy(dynamicGroupVariation.ReverbFilter);
					}
				}
				if (!(transform == null))
				{
					this._groupsToRemove.Add(transform);
				}
			}
			for (int l = 0; l < this.musicDuckingSounds.Count; l++)
			{
				DuckGroupInfo duckGroupInfo = this.musicDuckingSounds[l];
				if (!(duckGroupInfo.soundType == "[None]"))
				{
					MasterAudio.AddSoundGroupToDuckList(duckGroupInfo.soundType, duckGroupInfo.riseVolStart);
				}
			}
			for (int m = 0; m < this.customEventsToCreate.Count; m++)
			{
				CustomEvent customEvent = this.customEventsToCreate[m];
				MasterAudio.CreateCustomEvent(customEvent.EventName, customEvent.eventReceiveMode, customEvent.distanceThreshold, this.errorOnDuplicates);
			}
			for (int n = 0; n < this.musicPlaylists.Count; n++)
			{
				MasterAudio.Playlist playlist = this.musicPlaylists[n];
				MasterAudio.CreatePlaylist(playlist, this.errorOnDuplicates);
			}
			this._hasCreated = true;
			if (this.itemsCreatedEventExpanded)
			{
				MasterAudio.FireCustomEvent(this.itemsCreatedCustomEvent, this._trans.position, true);
			}
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x00042798 File Offset: 0x00040998
		private void PopulateGroupData()
		{
			this._groupsToCreate.Clear();
			for (int i = 0; i < this._trans.childCount; i++)
			{
				DynamicSoundGroup component = this._trans.GetChild(i).GetComponent<DynamicSoundGroup>();
				if (!(component == null))
				{
					component.groupVariations.Clear();
					for (int j = 0; j < component.transform.childCount; j++)
					{
						DynamicGroupVariation component2 = component.transform.GetChild(j).GetComponent<DynamicGroupVariation>();
						if (!(component2 == null))
						{
							component.groupVariations.Add(component2);
						}
					}
					this._groupsToCreate.Add(component);
				}
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060012E5 RID: 4837 RVA: 0x00042854 File Offset: 0x00040A54
		public static int HardCodedBusOptions
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060012E6 RID: 4838 RVA: 0x00042858 File Offset: 0x00040A58
		public List<DynamicSoundGroup> GroupsToCreate
		{
			get
			{
				return this._groupsToCreate;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060012E7 RID: 4839 RVA: 0x00042860 File Offset: 0x00040A60
		public bool ShouldShowUnityAudioMixerGroupAssignments
		{
			get
			{
				return this.showUnityMixerGroupAssignment;
			}
		}

		// Token: 0x04000D58 RID: 3416
		public const int ExtraHardCodedBusOptions = 1;

		// Token: 0x04000D59 RID: 3417
		public SystemLanguage previewLanguage = SystemLanguage.English;

		// Token: 0x04000D5A RID: 3418
		public MasterAudio.DragGroupMode curDragGroupMode;

		// Token: 0x04000D5B RID: 3419
		public GameObject groupTemplate;

		// Token: 0x04000D5C RID: 3420
		public GameObject variationTemplate;

		// Token: 0x04000D5D RID: 3421
		public bool errorOnDuplicates;

		// Token: 0x04000D5E RID: 3422
		public bool createOnAwake = true;

		// Token: 0x04000D5F RID: 3423
		public bool soundGroupsAreExpanded = true;

		// Token: 0x04000D60 RID: 3424
		public bool removeGroupsOnSceneChange = true;

		// Token: 0x04000D61 RID: 3425
		public DynamicSoundGroupCreator.CreateItemsWhen reUseMode;

		// Token: 0x04000D62 RID: 3426
		public bool showCustomEvents = true;

		// Token: 0x04000D63 RID: 3427
		public MasterAudio.AudioLocation bulkVariationMode;

		// Token: 0x04000D64 RID: 3428
		public List<CustomEvent> customEventsToCreate = new List<CustomEvent>();

		// Token: 0x04000D65 RID: 3429
		public string newEventName = "my event";

		// Token: 0x04000D66 RID: 3430
		public bool showMusicDucking = true;

		// Token: 0x04000D67 RID: 3431
		public List<DuckGroupInfo> musicDuckingSounds = new List<DuckGroupInfo>();

		// Token: 0x04000D68 RID: 3432
		public List<GroupBus> groupBuses = new List<GroupBus>();

		// Token: 0x04000D69 RID: 3433
		public bool playListExpanded;

		// Token: 0x04000D6A RID: 3434
		public bool playlistEditorExp = true;

		// Token: 0x04000D6B RID: 3435
		public List<MasterAudio.Playlist> musicPlaylists = new List<MasterAudio.Playlist>();

		// Token: 0x04000D6C RID: 3436
		public List<GameObject> audioSourceTemplates = new List<GameObject>(10);

		// Token: 0x04000D6D RID: 3437
		public string audioSourceTemplateName = "Max Distance 500";

		// Token: 0x04000D6E RID: 3438
		public bool itemsCreatedEventExpanded;

		// Token: 0x04000D6F RID: 3439
		public string itemsCreatedCustomEvent = string.Empty;

		// Token: 0x04000D70 RID: 3440
		public bool showUnityMixerGroupAssignment = true;

		// Token: 0x04000D71 RID: 3441
		private bool _hasCreated;

		// Token: 0x04000D72 RID: 3442
		private readonly List<Transform> _groupsToRemove = new List<Transform>();

		// Token: 0x04000D73 RID: 3443
		private Transform _trans;

		// Token: 0x04000D74 RID: 3444
		private readonly List<DynamicSoundGroup> _groupsToCreate = new List<DynamicSoundGroup>();

		// Token: 0x0200025F RID: 607
		public enum CreateItemsWhen
		{
			// Token: 0x04000D76 RID: 3446
			FirstEnableOnly,
			// Token: 0x04000D77 RID: 3447
			EveryEnable
		}
	}
}
