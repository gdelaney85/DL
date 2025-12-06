using System;
using System.Collections.Generic;
using UnityEngine.Audio;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000223 RID: 547
	[Serializable]
	public class GroupBus
	{
		// Token: 0x06001142 RID: 4418 RVA: 0x0003807C File Offset: 0x0003627C
		public void AddActiveAudioSourceId(int id)
		{
			if (this._activeAudioSourcesIds.Contains(id))
			{
				return;
			}
			this._activeAudioSourcesIds.Add(id);
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x0003809C File Offset: 0x0003629C
		public void RemoveActiveAudioSourceId(int id)
		{
			this._activeAudioSourcesIds.Remove(id);
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x000380AC File Offset: 0x000362AC
		public int ActiveVoices
		{
			get
			{
				return this._activeAudioSourcesIds.Count;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06001145 RID: 4421 RVA: 0x000380BC File Offset: 0x000362BC
		public bool BusVoiceLimitReached
		{
			get
			{
				return this.voiceLimit > 0 && this._activeAudioSourcesIds.Count >= this.voiceLimit;
			}
		}

		// Token: 0x04000B36 RID: 2870
		public string busName;

		// Token: 0x04000B37 RID: 2871
		public float volume = 1f;

		// Token: 0x04000B38 RID: 2872
		public bool isSoloed;

		// Token: 0x04000B39 RID: 2873
		public bool isMuted;

		// Token: 0x04000B3A RID: 2874
		public int voiceLimit = -1;

		// Token: 0x04000B3B RID: 2875
		public bool stopOldest;

		// Token: 0x04000B3C RID: 2876
		public bool isExisting;

		// Token: 0x04000B3D RID: 2877
		public AudioMixerGroup mixerChannel;

		// Token: 0x04000B3E RID: 2878
		private readonly List<int> _activeAudioSourcesIds = new List<int>(50);
	}
}
