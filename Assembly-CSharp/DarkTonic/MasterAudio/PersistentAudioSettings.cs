using System;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000253 RID: 595
	public static class PersistentAudioSettings
	{
		// Token: 0x060012B2 RID: 4786 RVA: 0x000418C4 File Offset: 0x0003FAC4
		public static void SetBusVolume(string busName, float vol)
		{
			string key = PersistentAudioSettings.MakeBusKey(busName);
			PlayerPrefs.SetFloat(key, vol);
			MasterAudio safeInstance = MasterAudio.SafeInstance;
			if (safeInstance == null)
			{
				return;
			}
			if (MasterAudio.GrabBusByName(busName) != null)
			{
				MasterAudio.SetBusVolumeByName(busName, vol);
			}
			if (PersistentAudioSettings.BusesUpdatedKeys.Contains(";" + busName + ";"))
			{
				return;
			}
			PersistentAudioSettings.BusesUpdatedKeys = PersistentAudioSettings.BusesUpdatedKeys + busName + ";";
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060012B3 RID: 4787 RVA: 0x0004193C File Offset: 0x0003FB3C
		// (set) Token: 0x060012B4 RID: 4788 RVA: 0x00041974 File Offset: 0x0003FB74
		public static string BusesUpdatedKeys
		{
			get
			{
				if (!PlayerPrefs.HasKey("MA_BusKeys"))
				{
					PlayerPrefs.SetString("MA_BusKeys", ";");
				}
				return PlayerPrefs.GetString("MA_BusKeys");
			}
			set
			{
				PlayerPrefs.SetString("MA_BusKeys", value);
			}
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x00041984 File Offset: 0x0003FB84
		public static string MakeBusKey(string busName)
		{
			return "MA_BusVolume_" + busName;
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00041994 File Offset: 0x0003FB94
		public static float? GetBusVolume(string busName)
		{
			string key = PersistentAudioSettings.MakeBusKey(busName);
			if (!PlayerPrefs.HasKey(key))
			{
				return null;
			}
			return new float?(PlayerPrefs.GetFloat(key));
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x000419C8 File Offset: 0x0003FBC8
		public static string GetGroupKey(string groupName)
		{
			return "MA_GroupVolume_" + groupName;
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060012B8 RID: 4792 RVA: 0x000419D8 File Offset: 0x0003FBD8
		// (set) Token: 0x060012B9 RID: 4793 RVA: 0x00041A10 File Offset: 0x0003FC10
		public static string GroupsUpdatedKeys
		{
			get
			{
				if (!PlayerPrefs.HasKey("MA_GroupsKeys"))
				{
					PlayerPrefs.SetString("MA_GroupsKeys", ";");
				}
				return PlayerPrefs.GetString("MA_GroupsKeys");
			}
			set
			{
				PlayerPrefs.SetString("MA_GroupsKeys", value);
			}
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x00041A20 File Offset: 0x0003FC20
		public static void SetGroupVolume(string grpName, float vol)
		{
			string groupKey = PersistentAudioSettings.GetGroupKey(grpName);
			PlayerPrefs.SetFloat(groupKey, vol);
			MasterAudio safeInstance = MasterAudio.SafeInstance;
			if (safeInstance == null)
			{
				return;
			}
			if (MasterAudio.GrabGroup(grpName, false) != null)
			{
				MasterAudio.SetGroupVolume(grpName, vol);
			}
			if (PersistentAudioSettings.GroupsUpdatedKeys.Contains(";" + grpName + ";"))
			{
				return;
			}
			PersistentAudioSettings.GroupsUpdatedKeys = PersistentAudioSettings.GroupsUpdatedKeys + grpName + ";";
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x00041A9C File Offset: 0x0003FC9C
		public static float? GetGroupVolume(string grpName)
		{
			string groupKey = PersistentAudioSettings.GetGroupKey(grpName);
			if (!PlayerPrefs.HasKey(groupKey))
			{
				return null;
			}
			return new float?(PlayerPrefs.GetFloat(groupKey));
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060012BC RID: 4796 RVA: 0x00041AD0 File Offset: 0x0003FCD0
		// (set) Token: 0x060012BD RID: 4797 RVA: 0x00041B0C File Offset: 0x0003FD0C
		public static bool? MixerMuted
		{
			get
			{
				if (!PlayerPrefs.HasKey("MA_sfxMute"))
				{
					return null;
				}
				return new bool?(PlayerPrefs.GetInt("MA_sfxMute") != 0);
			}
			set
			{
				if (value == null)
				{
					PlayerPrefs.DeleteKey("MA_sfxMute");
					return;
				}
				bool value2 = value.Value;
				PlayerPrefs.SetInt("MA_sfxMute", (!value2) ? 0 : 1);
				MasterAudio safeInstance = MasterAudio.SafeInstance;
				if (safeInstance != null)
				{
					MasterAudio.MixerMuted = value2;
				}
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060012BE RID: 4798 RVA: 0x00041B68 File Offset: 0x0003FD68
		// (set) Token: 0x060012BF RID: 4799 RVA: 0x00041BA0 File Offset: 0x0003FDA0
		public static float? MixerVolume
		{
			get
			{
				if (!PlayerPrefs.HasKey("MA_sfxVolume"))
				{
					return null;
				}
				return new float?(PlayerPrefs.GetFloat("MA_sfxVolume"));
			}
			set
			{
				if (value == null)
				{
					PlayerPrefs.DeleteKey("MA_sfxVolume");
					return;
				}
				float value2 = value.Value;
				PlayerPrefs.SetFloat("MA_sfxVolume", value2);
				MasterAudio safeInstance = MasterAudio.SafeInstance;
				if (safeInstance != null)
				{
					MasterAudio.MasterVolumeLevel = value2;
				}
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060012C0 RID: 4800 RVA: 0x00041BF0 File Offset: 0x0003FDF0
		// (set) Token: 0x060012C1 RID: 4801 RVA: 0x00041C2C File Offset: 0x0003FE2C
		public static bool? MusicMuted
		{
			get
			{
				if (!PlayerPrefs.HasKey("MA_musicMute"))
				{
					return null;
				}
				return new bool?(PlayerPrefs.GetInt("MA_musicMute") != 0);
			}
			set
			{
				if (value == null)
				{
					PlayerPrefs.DeleteKey("MA_musicMute");
					return;
				}
				bool value2 = value.Value;
				PlayerPrefs.SetInt("MA_musicMute", (!value2) ? 0 : 1);
				MasterAudio safeInstance = MasterAudio.SafeInstance;
				if (safeInstance != null)
				{
					MasterAudio.PlaylistsMuted = value2;
				}
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060012C2 RID: 4802 RVA: 0x00041C88 File Offset: 0x0003FE88
		// (set) Token: 0x060012C3 RID: 4803 RVA: 0x00041CC0 File Offset: 0x0003FEC0
		public static float? MusicVolume
		{
			get
			{
				if (!PlayerPrefs.HasKey("MA_musicVolume"))
				{
					return null;
				}
				return new float?(PlayerPrefs.GetFloat("MA_musicVolume"));
			}
			set
			{
				if (value == null)
				{
					PlayerPrefs.DeleteKey("MA_musicVolume");
					return;
				}
				float value2 = value.Value;
				PlayerPrefs.SetFloat("MA_musicVolume", value2);
				MasterAudio safeInstance = MasterAudio.SafeInstance;
				if (safeInstance != null)
				{
					MasterAudio.PlaylistMasterVolume = value2;
				}
			}
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x00041D10 File Offset: 0x0003FF10
		public static void RestoreMasterSettings()
		{
			if (PersistentAudioSettings.MixerVolume != null)
			{
				MasterAudio.MasterVolumeLevel = PersistentAudioSettings.MixerVolume.Value;
			}
			if (PersistentAudioSettings.MixerMuted != null)
			{
				MasterAudio.MixerMuted = PersistentAudioSettings.MixerMuted.Value;
			}
			if (PersistentAudioSettings.MusicVolume != null)
			{
				MasterAudio.PlaylistMasterVolume = PersistentAudioSettings.MusicVolume.Value;
			}
			if (PersistentAudioSettings.MusicMuted != null)
			{
				MasterAudio.PlaylistsMuted = PersistentAudioSettings.MusicMuted.Value;
			}
		}

		// Token: 0x04000D2C RID: 3372
		public const string SfxVolKey = "MA_sfxVolume";

		// Token: 0x04000D2D RID: 3373
		public const string MusicVolKey = "MA_musicVolume";

		// Token: 0x04000D2E RID: 3374
		public const string SfxMuteKey = "MA_sfxMute";

		// Token: 0x04000D2F RID: 3375
		public const string MusicMuteKey = "MA_musicMute";

		// Token: 0x04000D30 RID: 3376
		public const string BusVolKey = "MA_BusVolume_";

		// Token: 0x04000D31 RID: 3377
		public const string GroupVolKey = "MA_GroupVolume_";

		// Token: 0x04000D32 RID: 3378
		public const string BusKeysKey = "MA_BusKeys";

		// Token: 0x04000D33 RID: 3379
		public const string GroupKeysKey = "MA_GroupsKeys";

		// Token: 0x04000D34 RID: 3380
		public const string Separator = ";";
	}
}
