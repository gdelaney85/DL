using System;
using System.Collections.Generic;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000226 RID: 550
	public class MasterAudioGroup : MonoBehaviour
	{
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600114E RID: 4430 RVA: 0x000381BC File Offset: 0x000363BC
		public int ActiveVoices
		{
			get
			{
				return this.ActiveAudioSourceIds.Count;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x000381CC File Offset: 0x000363CC
		public int TotalVoices
		{
			get
			{
				return base.transform.childCount;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06001150 RID: 4432 RVA: 0x000381DC File Offset: 0x000363DC
		public MasterAudio.InternetFileLoadStatus GroupLoadStatus
		{
			get
			{
				MasterAudio.InternetFileLoadStatus result = MasterAudio.InternetFileLoadStatus.Loaded;
				for (int i = 0; i < this.Trans.childCount; i++)
				{
					SoundGroupVariation component = this.Trans.GetChild(i).GetComponent<SoundGroupVariation>();
					if (component.audLocation == MasterAudio.AudioLocation.FileOnInternet)
					{
						if (component.internetFileLoadStatus == MasterAudio.InternetFileLoadStatus.Failed)
						{
							result = MasterAudio.InternetFileLoadStatus.Failed;
							break;
						}
						if (component.internetFileLoadStatus == MasterAudio.InternetFileLoadStatus.Loading)
						{
							result = MasterAudio.InternetFileLoadStatus.Loading;
						}
					}
				}
				return result;
			}
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x0003824C File Offset: 0x0003644C
		private void Start()
		{
			this._objectName = base.name;
			int count = this.ActiveAudioSourceIds.Count;
			if (count > 0)
			{
			}
			bool flag = false;
			for (int i = 0; i < this.Trans.childCount; i++)
			{
				SoundGroupVariation component = this.Trans.GetChild(i).GetComponent<SoundGroupVariation>();
				if (!(component == null))
				{
					SoundGroupVariationUpdater component2 = component.GetComponent<SoundGroupVariationUpdater>();
					if (!(component2 != null))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			Debug.LogError("One or more Variations of Sound Group '" + this.GameObjectName + "' do not have the SoundGroupVariationUpdater component and will not function properly. Please stop and fix this by opening the Master Audio Manager window and clicking the Upgrade MA Prefab button before continuing.");
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x000382FC File Offset: 0x000364FC
		private void OnDisable()
		{
			for (int i = 0; i < this.Trans.childCount; i++)
			{
				SoundGroupVariation component = this.Trans.GetChild(i).GetComponent<SoundGroupVariation>();
				if (!(component == null))
				{
					if (component.audLocation == MasterAudio.AudioLocation.FileOnInternet)
					{
						AudioResourceOptimizer.RemoveLoadedInternetClip(component.internetFileUrl);
					}
				}
			}
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x00038364 File Offset: 0x00036564
		public void AddActiveAudioSourceId(int varInstanceId)
		{
			if (this.ActiveAudioSourceIds.Contains(varInstanceId))
			{
				return;
			}
			this.ActiveAudioSourceIds.Add(varInstanceId);
			GroupBus busForGroup = this.BusForGroup;
			if (busForGroup != null)
			{
				busForGroup.AddActiveAudioSourceId(varInstanceId);
			}
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x000383A4 File Offset: 0x000365A4
		public void RemoveActiveAudioSourceId(int varInstanceId)
		{
			this.ActiveAudioSourceIds.Remove(varInstanceId);
			GroupBus busForGroup = this.BusForGroup;
			if (busForGroup != null)
			{
				busForGroup.RemoveActiveAudioSourceId(varInstanceId);
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x000383D4 File Offset: 0x000365D4
		public float SpatialBlendForGroup
		{
			get
			{
				switch (MasterAudio.Instance.mixerSpatialBlendType)
				{
				case MasterAudio.AllMixerSpatialBlendType.ForceAllTo2D:
					return 0f;
				case MasterAudio.AllMixerSpatialBlendType.ForceAllTo3D:
					return 1f;
				case MasterAudio.AllMixerSpatialBlendType.ForceAllToCustom:
					return MasterAudio.Instance.mixerSpatialBlend;
				}
				switch (this.spatialBlendType)
				{
				case MasterAudio.ItemSpatialBlendType.ForceTo2D:
					return 0f;
				case MasterAudio.ItemSpatialBlendType.ForceTo3D:
					return 1f;
				case MasterAudio.ItemSpatialBlendType.ForceToCustom:
					return this.spatialBlend;
				}
				return -99f;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x00038458 File Offset: 0x00036658
		public GroupBus BusForGroup
		{
			get
			{
				if (this.busIndex < 2 || !Application.isPlaying)
				{
					return null;
				}
				int num = this.busIndex - 2;
				if (num >= MasterAudio.GroupBuses.Count)
				{
					return null;
				}
				return MasterAudio.GroupBuses[num];
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06001157 RID: 4439 RVA: 0x000384A4 File Offset: 0x000366A4
		// (set) Token: 0x06001158 RID: 4440 RVA: 0x000384AC File Offset: 0x000366AC
		public int ChainLoopCount { get; set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06001159 RID: 4441 RVA: 0x000384B8 File Offset: 0x000366B8
		public string GameObjectName
		{
			get
			{
				if (string.IsNullOrEmpty(this._objectName))
				{
					this._objectName = base.name;
				}
				return this._objectName;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x000384E8 File Offset: 0x000366E8
		private Transform Trans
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

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600115B RID: 4443 RVA: 0x00038520 File Offset: 0x00036720
		private List<int> ActiveAudioSourceIds
		{
			get
			{
				if (this._activeAudioSourcesIds != null)
				{
					return this._activeAudioSourcesIds;
				}
				this._activeAudioSourcesIds = new List<int>(this.Trans.childCount);
				return this._activeAudioSourcesIds;
			}
		}

		// Token: 0x04000B45 RID: 2885
		public const float UseCurveSpatialBlend = -99f;

		// Token: 0x04000B46 RID: 2886
		public const string NoBus = "[NO BUS]";

		// Token: 0x04000B47 RID: 2887
		public int busIndex = -1;

		// Token: 0x04000B48 RID: 2888
		public MasterAudio.ItemSpatialBlendType spatialBlendType = MasterAudio.ItemSpatialBlendType.ForceTo3D;

		// Token: 0x04000B49 RID: 2889
		public float spatialBlend = 1f;

		// Token: 0x04000B4A RID: 2890
		public bool isSelected;

		// Token: 0x04000B4B RID: 2891
		public bool isExpanded = true;

		// Token: 0x04000B4C RID: 2892
		public float groupMasterVolume = 1f;

		// Token: 0x04000B4D RID: 2893
		public int retriggerPercentage = 50;

		// Token: 0x04000B4E RID: 2894
		public MasterAudioGroup.VariationMode curVariationMode;

		// Token: 0x04000B4F RID: 2895
		public bool alwaysHighestPriority;

		// Token: 0x04000B50 RID: 2896
		public float chainLoopDelayMin;

		// Token: 0x04000B51 RID: 2897
		public float chainLoopDelayMax;

		// Token: 0x04000B52 RID: 2898
		public MasterAudioGroup.ChainedLoopLoopMode chainLoopMode;

		// Token: 0x04000B53 RID: 2899
		public int chainLoopNumLoops;

		// Token: 0x04000B54 RID: 2900
		public bool useDialogFadeOut;

		// Token: 0x04000B55 RID: 2901
		public float dialogFadeOutTime = 0.5f;

		// Token: 0x04000B56 RID: 2902
		public MasterAudioGroup.VariationSequence curVariationSequence;

		// Token: 0x04000B57 RID: 2903
		public bool useInactivePeriodPoolRefill;

		// Token: 0x04000B58 RID: 2904
		public float inactivePeriodSeconds = 5f;

		// Token: 0x04000B59 RID: 2905
		public List<SoundGroupVariation> groupVariations = new List<SoundGroupVariation>();

		// Token: 0x04000B5A RID: 2906
		public MasterAudio.AudioLocation bulkVariationMode;

		// Token: 0x04000B5B RID: 2907
		public bool resourceClipsAllLoadAsync = true;

		// Token: 0x04000B5C RID: 2908
		public bool logSound;

		// Token: 0x04000B5D RID: 2909
		public bool copySettingsExpanded;

		// Token: 0x04000B5E RID: 2910
		public int selectedVariationIndex;

		// Token: 0x04000B5F RID: 2911
		public MasterAudioGroup.ChildGroupMode childGroupMode;

		// Token: 0x04000B60 RID: 2912
		public List<string> childSoundGroups = new List<string>();

		// Token: 0x04000B61 RID: 2913
		public MasterAudioGroup.LimitMode limitMode;

		// Token: 0x04000B62 RID: 2914
		public int limitPerXFrames = 1;

		// Token: 0x04000B63 RID: 2915
		public float minimumTimeBetween = 0.1f;

		// Token: 0x04000B64 RID: 2916
		public bool useClipAgePriority;

		// Token: 0x04000B65 RID: 2917
		public bool limitPolyphony;

		// Token: 0x04000B66 RID: 2918
		public int voiceLimitCount = 1;

		// Token: 0x04000B67 RID: 2919
		public MasterAudioGroup.TargetDespawnedBehavior targetDespawnedBehavior = MasterAudioGroup.TargetDespawnedBehavior.FadeOut;

		// Token: 0x04000B68 RID: 2920
		public float despawnFadeTime = 0.3f;

		// Token: 0x04000B69 RID: 2921
		public bool isSoloed;

		// Token: 0x04000B6A RID: 2922
		public bool isMuted;

		// Token: 0x04000B6B RID: 2923
		public bool soundPlayedEventActive;

		// Token: 0x04000B6C RID: 2924
		public string soundPlayedCustomEvent = string.Empty;

		// Token: 0x04000B6D RID: 2925
		private List<int> _activeAudioSourcesIds;

		// Token: 0x04000B6E RID: 2926
		private string _objectName = string.Empty;

		// Token: 0x04000B6F RID: 2927
		private Transform _trans;

		// Token: 0x04000B70 RID: 2928
		private int _childCount;

		// Token: 0x02000227 RID: 551
		public enum ChildGroupMode
		{
			// Token: 0x04000B73 RID: 2931
			None,
			// Token: 0x04000B74 RID: 2932
			TriggerLinkedGroupsWhenRequested,
			// Token: 0x04000B75 RID: 2933
			TriggerLinkedGroupsWhenPlayed
		}

		// Token: 0x02000228 RID: 552
		public enum TargetDespawnedBehavior
		{
			// Token: 0x04000B77 RID: 2935
			None,
			// Token: 0x04000B78 RID: 2936
			Stop,
			// Token: 0x04000B79 RID: 2937
			FadeOut
		}

		// Token: 0x02000229 RID: 553
		public enum VariationSequence
		{
			// Token: 0x04000B7B RID: 2939
			Randomized,
			// Token: 0x04000B7C RID: 2940
			TopToBottom
		}

		// Token: 0x0200022A RID: 554
		public enum VariationMode
		{
			// Token: 0x04000B7E RID: 2942
			Normal,
			// Token: 0x04000B7F RID: 2943
			LoopedChain,
			// Token: 0x04000B80 RID: 2944
			Dialog
		}

		// Token: 0x0200022B RID: 555
		public enum ChainedLoopLoopMode
		{
			// Token: 0x04000B82 RID: 2946
			Endless,
			// Token: 0x04000B83 RID: 2947
			NumberOfLoops
		}

		// Token: 0x0200022C RID: 556
		public enum LimitMode
		{
			// Token: 0x04000B85 RID: 2949
			None,
			// Token: 0x04000B86 RID: 2950
			FrameBased,
			// Token: 0x04000B87 RID: 2951
			TimeBased
		}
	}
}
