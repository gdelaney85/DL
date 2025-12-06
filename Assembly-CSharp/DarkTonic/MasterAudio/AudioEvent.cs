using System;
using System.Collections.Generic;
using UnityEngine.Audio;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000218 RID: 536
	[Serializable]
	public class AudioEvent
	{
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x00037A74 File Offset: 0x00035C74
		public bool IsFadeCommand
		{
			get
			{
				return (this.currentSoundFunctionType == MasterAudio.EventSoundFunctionType.PlaylistControl && this.currentPlaylistCommand == MasterAudio.PlaylistCommand.FadeToVolume) || (this.currentSoundFunctionType == MasterAudio.EventSoundFunctionType.BusControl && this.currentBusCommand == MasterAudio.BusCommand.FadeToVolume) || (this.currentSoundFunctionType == MasterAudio.EventSoundFunctionType.GroupControl && (this.currentSoundGroupCommand == MasterAudio.SoundGroupCommand.FadeToVolume || this.currentSoundGroupCommand == MasterAudio.SoundGroupCommand.FadeOutAllOfSound || this.currentSoundGroupCommand == MasterAudio.SoundGroupCommand.FadeOutSoundGroupOfTransform));
			}
		}

		// Token: 0x04000A9C RID: 2716
		public string actionName = "Your action name";

		// Token: 0x04000A9D RID: 2717
		public bool isExpanded = true;

		// Token: 0x04000A9E RID: 2718
		public string soundType = string.Empty;

		// Token: 0x04000A9F RID: 2719
		public bool allPlaylistControllersForGroupCmd;

		// Token: 0x04000AA0 RID: 2720
		public bool allSoundTypesForGroupCmd;

		// Token: 0x04000AA1 RID: 2721
		public bool allSoundTypesForBusCmd;

		// Token: 0x04000AA2 RID: 2722
		public float volume = 1f;

		// Token: 0x04000AA3 RID: 2723
		public bool useFixedPitch;

		// Token: 0x04000AA4 RID: 2724
		public float pitch = 1f;

		// Token: 0x04000AA5 RID: 2725
		public float delaySound;

		// Token: 0x04000AA6 RID: 2726
		public MasterAudio.EventSoundFunctionType currentSoundFunctionType;

		// Token: 0x04000AA7 RID: 2727
		public MasterAudio.PlaylistCommand currentPlaylistCommand;

		// Token: 0x04000AA8 RID: 2728
		public MasterAudio.SoundGroupCommand currentSoundGroupCommand;

		// Token: 0x04000AA9 RID: 2729
		public MasterAudio.BusCommand currentBusCommand;

		// Token: 0x04000AAA RID: 2730
		public MasterAudio.CustomEventCommand currentCustomEventCommand;

		// Token: 0x04000AAB RID: 2731
		public MasterAudio.GlobalCommand currentGlobalCommand;

		// Token: 0x04000AAC RID: 2732
		public MasterAudio.UnityMixerCommand currentMixerCommand;

		// Token: 0x04000AAD RID: 2733
		public AudioMixerSnapshot snapshotToTransitionTo;

		// Token: 0x04000AAE RID: 2734
		public float snapshotTransitionTime = 1f;

		// Token: 0x04000AAF RID: 2735
		public List<AudioEvent.MA_SnapshotInfo> snapshotsToBlend = new List<AudioEvent.MA_SnapshotInfo>
		{
			new AudioEvent.MA_SnapshotInfo(null, 1f)
		};

		// Token: 0x04000AB0 RID: 2736
		public MasterAudio.PersistentSettingsCommand currentPersistentSettingsCommand;

		// Token: 0x04000AB1 RID: 2737
		public string busName = string.Empty;

		// Token: 0x04000AB2 RID: 2738
		public string playlistName = string.Empty;

		// Token: 0x04000AB3 RID: 2739
		public string playlistControllerName = string.Empty;

		// Token: 0x04000AB4 RID: 2740
		public bool startPlaylist = true;

		// Token: 0x04000AB5 RID: 2741
		public float fadeVolume;

		// Token: 0x04000AB6 RID: 2742
		public float fadeTime = 1f;

		// Token: 0x04000AB7 RID: 2743
		public AudioEvent.TargetVolumeMode targetVolMode;

		// Token: 0x04000AB8 RID: 2744
		public string clipName = "[None]";

		// Token: 0x04000AB9 RID: 2745
		public EventSounds.VariationType variationType = EventSounds.VariationType.PlayRandom;

		// Token: 0x04000ABA RID: 2746
		public string variationName = string.Empty;

		// Token: 0x04000ABB RID: 2747
		public string theCustomEventName = string.Empty;

		// Token: 0x02000219 RID: 537
		public enum TargetVolumeMode
		{
			// Token: 0x04000ABD RID: 2749
			UseSliderValue,
			// Token: 0x04000ABE RID: 2750
			UseSpecificValue
		}

		// Token: 0x0200021A RID: 538
		[Serializable]
		public class MA_SnapshotInfo
		{
			// Token: 0x0600112E RID: 4398 RVA: 0x00037AEC File Offset: 0x00035CEC
			public MA_SnapshotInfo(AudioMixerSnapshot snap, float wt)
			{
				this.snapshot = snap;
				this.weight = wt;
			}

			// Token: 0x04000ABF RID: 2751
			public AudioMixerSnapshot snapshot;

			// Token: 0x04000AC0 RID: 2752
			public float weight;
		}
	}
}
