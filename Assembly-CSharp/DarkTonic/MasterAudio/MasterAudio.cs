using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000239 RID: 569
	[AudioScriptOrder(-50)]
	public class MasterAudio : MonoBehaviour
	{
		// Token: 0x060011C6 RID: 4550 RVA: 0x0003AE78 File Offset: 0x00039078
		private void Awake()
		{
			if (UnityEngine.Object.FindObjectsOfType(typeof(MasterAudio)).Length > 1)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				Debug.Log("More than one Master Audio prefab exists in this Scene. Destroying the newer one called '" + base.name + "'. You may wish to set up a Bootstrapper Scene so this does not occur.");
				return;
			}
			base.useGUILayout = false;
			this._soundsLoaded = false;
			MasterAudio._innerLoopDelay = new WaitForSeconds(0.1f);
			AudioSource component = base.GetComponent<AudioSource>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
			MasterAudio.AudioSourcesBySoundType.Clear();
			MasterAudio.PlaylistControllersByName.Clear();
			MasterAudio.LastTimeSoundGroupPlayed.Clear();
			List<string> list = new List<string>();
			AudioResourceOptimizer.ClearAudioClips();
			PlaylistController.Instances = null;
			List<PlaylistController> instances = PlaylistController.Instances;
			for (int i = 0; i < instances.Count; i++)
			{
				PlaylistController playlistController = instances[i];
				if (list.Contains(playlistController.name))
				{
					Debug.LogError("You have more than 1 Playlist Controller with the name '" + playlistController.name + "'. You must name them all uniquely or the same-named ones will be deleted once they awake.");
				}
				else
				{
					list.Add(playlistController.name);
					MasterAudio.PlaylistControllersByName.Add(playlistController.name, playlistController);
					if (this.persistBetweenScenes)
					{
						UnityEngine.Object.DontDestroyOnLoad(playlistController);
					}
				}
			}
			if (this.persistBetweenScenes)
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
			List<int> list2 = new List<int>();
			MasterAudio._randomizer = new Dictionary<string, List<int>>();
			MasterAudio._randomizerLeftovers = new Dictionary<string, List<int>>();
			MasterAudio._clipsPlayedBySoundTypeOldestFirst = new Dictionary<string, List<int>>();
			string text = string.Empty;
			List<SoundGroupVariation> list3 = new List<SoundGroupVariation>();
			MasterAudio._groupsToRemove = new List<string>(this.Trans.childCount);
			for (int j = 0; j < this.Trans.childCount; j++)
			{
				Transform child = this.Trans.GetChild(j);
				List<MasterAudio.AudioInfo> list4 = new List<MasterAudio.AudioInfo>();
				MasterAudioGroup component2 = child.GetComponent<MasterAudioGroup>();
				if (component2 == null)
				{
					Debug.LogError("MasterAudio could not find 'MasterAudioGroup' script for group '" + child.name + "'. Skipping this group.");
				}
				else
				{
					string name = child.name;
					if (string.IsNullOrEmpty(text))
					{
						text = name;
					}
					List<Transform> list5 = new List<Transform>();
					for (int k = 0; k < child.childCount; k++)
					{
						Transform child2 = child.GetChild(k);
						SoundGroupVariation component3 = child2.GetComponent<SoundGroupVariation>();
						AudioSource component4 = child2.GetComponent<AudioSource>();
						int weight = component3.weight;
						for (int l = 0; l < weight; l++)
						{
							if (l > 0)
							{
								GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(child2.gameObject, child.transform.position, Quaternion.identity);
								gameObject.transform.name = child2.gameObject.name;
								SoundGroupVariation component5 = gameObject.GetComponent<SoundGroupVariation>();
								component5.weight = 1;
								list5.Add(gameObject.transform);
								component4 = gameObject.GetComponent<AudioSource>();
								list4.Add(new MasterAudio.AudioInfo(component5, component4, component4.volume));
								list3.Add(component5);
								MasterAudio.AudioLocation audLocation = component5.audLocation;
								if (audLocation != MasterAudio.AudioLocation.ResourceFile)
								{
									if (audLocation == MasterAudio.AudioLocation.FileOnInternet)
									{
										AudioResourceOptimizer.AddTargetForClip(component5.internetFileUrl, component4);
									}
								}
								else
								{
									AudioResourceOptimizer.AddTargetForClip(component5.resourceFileName, component4);
								}
							}
							else
							{
								list4.Add(new MasterAudio.AudioInfo(component3, component4, component4.volume));
								list3.Add(component3);
								MasterAudio.AudioLocation audLocation = component3.audLocation;
								if (audLocation != MasterAudio.AudioLocation.ResourceFile)
								{
									if (audLocation == MasterAudio.AudioLocation.FileOnInternet)
									{
										AudioResourceOptimizer.AddTargetForClip(component3.internetFileUrl, component4);
									}
								}
								else
								{
									string localizedFileName = AudioResourceOptimizer.GetLocalizedFileName(component3.useLocalization, component3.resourceFileName);
									AudioResourceOptimizer.AddTargetForClip(localizedFileName, component4);
								}
							}
						}
					}
					for (int m = 0; m < list5.Count; m++)
					{
						list5[m].parent = child;
					}
					MasterAudio.AudioGroupInfo audioGroupInfo = new MasterAudio.AudioGroupInfo(list4, component2);
					if (component2.isSoloed)
					{
						MasterAudio.SoloedGroups.Add(component2);
					}
					if (MasterAudio.AudioSourcesBySoundType.ContainsKey(name))
					{
						Debug.LogError("You have more than one SoundGroup named '" + name + "'. Ignoring the 2nd one. Please rename it.");
					}
					else
					{
						float? groupVolume = PersistentAudioSettings.GetGroupVolume(name);
						if (groupVolume != null)
						{
							audioGroupInfo.Group.groupMasterVolume = groupVolume.Value;
						}
						MasterAudio.AudioSourcesBySoundType.Add(name, audioGroupInfo);
						for (int n = 0; n < list4.Count; n++)
						{
							list2.Add(n);
						}
						if (audioGroupInfo.Group.curVariationSequence == MasterAudioGroup.VariationSequence.Randomized)
						{
							ArrayListUtil.SortIntArray(ref list2);
						}
						MasterAudio._randomizer.Add(name, list2);
						MasterAudio._randomizerLeftovers.Add(name, new List<int>(list2.Count));
						MasterAudio._randomizerLeftovers[name].AddRange(list2);
						MasterAudio._clipsPlayedBySoundTypeOldestFirst.Add(name, new List<int>());
						list2 = new List<int>();
					}
				}
			}
			MasterAudio.BusFades.Clear();
			MasterAudio.GroupFades.Clear();
			for (int num = 0; num < this.musicPlaylists.Count; num++)
			{
				MasterAudio.Playlist playlist = this.musicPlaylists[num];
				if (playlist.songTransitionType == MasterAudio.SongFadeInPosition.SynchronizeClips)
				{
					if (playlist.MusicSettings.Count >= 2)
					{
						AudioClip clip = playlist.MusicSettings[0].clip;
						if (!(clip == null))
						{
							float length = clip.length;
							for (int num2 = 1; num2 < playlist.MusicSettings.Count; num2++)
							{
								AudioClip clip2 = playlist.MusicSettings[num2].clip;
								if (!(clip2 == null))
								{
									if (clip2.length != length)
									{
										Debug.LogWarning("Playlist '" + playlist.playlistName + "' is marked as Synchronized but the clip lengths are not all the same within the Playlist. Clips may not synchronize as intended.");
										break;
									}
								}
							}
						}
					}
				}
			}
			for (int num3 = 0; num3 < this.groupBuses.Count; num3++)
			{
				string busName = this.groupBuses[num3].busName;
				float? busVolume = PersistentAudioSettings.GetBusVolume(busName);
				if (busVolume != null)
				{
					MasterAudio.SetBusVolumeByName(busName, busVolume.Value);
				}
			}
			this.duckingBySoundType.Clear();
			for (int num4 = 0; num4 < this.musicDuckingSounds.Count; num4++)
			{
				DuckGroupInfo duckGroupInfo = this.musicDuckingSounds[num4];
				if (!this.duckingBySoundType.ContainsKey(duckGroupInfo.soundType))
				{
					this.duckingBySoundType.Add(duckGroupInfo.soundType, duckGroupInfo);
				}
			}
			this._soundsLoaded = true;
			this._warming = true;
			if (!string.IsNullOrEmpty(text))
			{
				PlaySoundResult playSoundResult = MasterAudio.PlaySound3DFollowTransform(text, this.Trans, 0f, null, 0f, null, false, false);
				if (playSoundResult != null && playSoundResult.SoundPlayed)
				{
					playSoundResult.ActingVariation.Stop(false);
				}
			}
			MasterAudio.FireCustomEvent("FakeEvent", this._trans.position, true);
			for (int num5 = 0; num5 < this.customEvents.Count; num5++)
			{
				this.customEvents[num5].frameLastFired = -1;
			}
			this.frames = 0;
			UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(typeof(EventSounds));
			if (array.Length > 0)
			{
				EventSounds eventSounds = array[0] as EventSounds;
				eventSounds.PlaySounds(eventSounds.particleCollisionSound, EventSounds.EventType.UserDefinedEvent);
			}
			this._warming = false;
			for (int num6 = 0; num6 < list3.Count; num6++)
			{
				list3[num6].DisableUpdater();
			}
			PersistentAudioSettings.RestoreMasterSettings();
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x0003B674 File Offset: 0x00039874
		private void Start()
		{
			if (this.musicPlaylists.Count > 0 && this.musicPlaylists[0].MusicSettings != null && this.musicPlaylists[0].MusicSettings.Count > 0 && this.musicPlaylists[0].MusicSettings[0].clip != null && MasterAudio.PlaylistControllersByName.Count == 0)
			{
				Debug.Log("No Playlist Controllers exist in the Scene. Music will not play.");
			}
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x0003B704 File Offset: 0x00039904
		private void Update()
		{
			this.frames++;
			this.UpdateLocation();
			this.PerformBusFades();
			this.PerformGroupFades();
			MasterAudio.RefillInactiveGroupPools();
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x0003B72C File Offset: 0x0003992C
		public void UpdateLocation()
		{
			if (MasterAudio.ListenerTrans != null && this.followAudioListener)
			{
				this.Trans.position = MasterAudio.ListenerTrans.position;
			}
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x0003B76C File Offset: 0x0003996C
		private static void UpdateRefillTime(string sType, float inactivePeriodSeconds)
		{
			if (!MasterAudio.LastTimeSoundGroupPlayed.ContainsKey(sType))
			{
				MasterAudio.LastTimeSoundGroupPlayed.Add(sType, new MasterAudio.SoundGroupRefillInfo(Time.realtimeSinceStartup, inactivePeriodSeconds));
			}
			else
			{
				MasterAudio.LastTimeSoundGroupPlayed[sType].LastTimePlayed = Time.realtimeSinceStartup;
			}
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x0003B7BC File Offset: 0x000399BC
		private static void RefillInactiveGroupPools()
		{
			Dictionary<string, MasterAudio.SoundGroupRefillInfo>.Enumerator enumerator = MasterAudio.LastTimeSoundGroupPlayed.GetEnumerator();
			if (MasterAudio._groupsToRemove == null)
			{
				MasterAudio._groupsToRemove = new List<string>();
			}
			MasterAudio._groupsToRemove.Clear();
			while (enumerator.MoveNext())
			{
				KeyValuePair<string, MasterAudio.SoundGroupRefillInfo> keyValuePair = enumerator.Current;
				if (keyValuePair.Value.LastTimePlayed + keyValuePair.Value.InactivePeriodSeconds < Time.realtimeSinceStartup)
				{
					MasterAudio.RefillSoundGroupPool(keyValuePair.Key);
					MasterAudio._groupsToRemove.Add(keyValuePair.Key);
				}
			}
			for (int i = 0; i < MasterAudio._groupsToRemove.Count; i++)
			{
				MasterAudio.LastTimeSoundGroupPlayed.Remove(MasterAudio._groupsToRemove[i]);
			}
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x0003B884 File Offset: 0x00039A84
		private void PerformBusFades()
		{
			for (int i = 0; i < MasterAudio.BusFades.Count; i++)
			{
				BusFadeInfo busFadeInfo = MasterAudio.BusFades[i];
				if (busFadeInfo.IsActive)
				{
					GroupBus actingBus = busFadeInfo.ActingBus;
					if (actingBus == null)
					{
						Debug.Log("Could not find bus named '" + busFadeInfo.NameOfBus + "' to fade it one step.");
						busFadeInfo.IsActive = false;
					}
					else
					{
						float num = actingBus.volume + busFadeInfo.VolumeStep;
						if (busFadeInfo.VolumeStep > 0f)
						{
							num = Math.Min(num, busFadeInfo.TargetVolume);
						}
						else
						{
							num = Math.Max(num, busFadeInfo.TargetVolume);
						}
						MasterAudio.SetBusVolumeByName(actingBus.busName, num);
						if (num == busFadeInfo.TargetVolume)
						{
							busFadeInfo.IsActive = false;
							if (this.stopZeroVolumeBuses && busFadeInfo.TargetVolume == 0f)
							{
								MasterAudio.StopBus(busFadeInfo.NameOfBus);
							}
							if (busFadeInfo.completionAction != null)
							{
								busFadeInfo.completionAction();
							}
						}
					}
				}
			}
			MasterAudio.BusFades.RemoveAll((BusFadeInfo obj) => !obj.IsActive);
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x0003B9C0 File Offset: 0x00039BC0
		private void PerformGroupFades()
		{
			for (int i = 0; i < MasterAudio.GroupFades.Count; i++)
			{
				GroupFadeInfo groupFadeInfo = MasterAudio.GroupFades[i];
				if (groupFadeInfo.IsActive)
				{
					MasterAudioGroup actingGroup = groupFadeInfo.ActingGroup;
					if (actingGroup == null)
					{
						Debug.Log("Could not find Sound Group named '" + groupFadeInfo.NameOfGroup + "' to fade it one step.");
						groupFadeInfo.IsActive = false;
					}
					else
					{
						float num = actingGroup.groupMasterVolume + groupFadeInfo.VolumeStep;
						if (groupFadeInfo.VolumeStep > 0f)
						{
							num = Math.Min(num, groupFadeInfo.TargetVolume);
						}
						else
						{
							num = Math.Max(num, groupFadeInfo.TargetVolume);
						}
						MasterAudio.SetGroupVolume(actingGroup.GameObjectName, num);
						if (num == groupFadeInfo.TargetVolume)
						{
							groupFadeInfo.IsActive = false;
							if (this.stopZeroVolumeGroups && groupFadeInfo.TargetVolume == 0f)
							{
								MasterAudio.StopAllOfSound(groupFadeInfo.NameOfGroup);
							}
							if (groupFadeInfo.completionAction != null)
							{
								groupFadeInfo.completionAction();
							}
						}
					}
				}
			}
			MasterAudio.GroupFades.RemoveAll((GroupFadeInfo obj) => !obj.IsActive);
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x0003BB04 File Offset: 0x00039D04
		private void OnApplicationQuit()
		{
			MasterAudio.AppIsShuttingDown = true;
		}

		// Token: 0x060011CF RID: 4559 RVA: 0x0003BB0C File Offset: 0x00039D0C
		public static void PlaySoundAndForget(string sType, float volumePercentage = 1f, float? pitch = null, float delaySoundTime = 0f, string variationName = null)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return;
			}
			if (!MasterAudio.SoundsReady)
			{
				Debug.LogError("MasterAudio not finished initializing sounds. Cannot play: " + sType);
				return;
			}
			MasterAudio.PlaySoundAtVolume(sType, volumePercentage, Vector3.zero, pitch, null, variationName, false, delaySoundTime, false, false, false, false, false);
		}

		// Token: 0x060011D0 RID: 4560 RVA: 0x0003BB58 File Offset: 0x00039D58
		public static PlaySoundResult PlaySound(string sType, float volumePercentage = 1f, float? pitch = null, float delaySoundTime = 0f, string variationName = null, bool isChaining = false, bool isSingleSubscribedPlay = false)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return null;
			}
			if (MasterAudio.SoundsReady)
			{
				return MasterAudio.PlaySoundAtVolume(sType, volumePercentage, Vector3.zero, pitch, null, variationName, false, delaySoundTime, false, true, isChaining, isSingleSubscribedPlay, false);
			}
			Debug.LogError("MasterAudio not finished initializing sounds. Cannot play: " + sType);
			return null;
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x0003BBA8 File Offset: 0x00039DA8
		public static void PlaySound3DAtVector3AndForget(string sType, Vector3 sourcePosition, float volumePercentage = 1f, float? pitch = null, float delaySoundTime = 0f, string variationName = null)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return;
			}
			if (!MasterAudio.SoundsReady)
			{
				Debug.LogError("MasterAudio not finished initializing sounds. Cannot play: " + sType);
				return;
			}
			MasterAudio.PlaySoundAtVolume(sType, volumePercentage, sourcePosition, pitch, null, variationName, false, delaySoundTime, true, false, false, false, false);
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x0003BBF0 File Offset: 0x00039DF0
		public static PlaySoundResult PlaySound3DAtVector3(string sType, Vector3 sourcePosition, float volumePercentage = 1f, float? pitch = null, float delaySoundTime = 0f, string variationName = null)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return null;
			}
			if (MasterAudio.SoundsReady)
			{
				return MasterAudio.PlaySoundAtVolume(sType, volumePercentage, sourcePosition, pitch, null, variationName, false, delaySoundTime, true, true, false, false, false);
			}
			Debug.LogError("MasterAudio not finished initializing sounds. Cannot play: " + sType);
			return null;
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x0003BC3C File Offset: 0x00039E3C
		public static void PlaySound3DAtTransformAndForget(string sType, Transform sourceTrans = null, float volumePercentage = 1f, float? pitch = null, float delaySoundTime = 0f, string variationName = null)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return;
			}
			if (!MasterAudio.SoundsReady)
			{
				Debug.LogError("MasterAudio not finished initializing sounds. Cannot play: " + sType);
				return;
			}
			MasterAudio.PlaySoundAtVolume(sType, volumePercentage, Vector3.zero, pitch, sourceTrans, variationName, false, delaySoundTime, false, false, false, false, false);
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x0003BC88 File Offset: 0x00039E88
		public static PlaySoundResult PlaySound3DAtTransform(string sType, Transform sourceTrans = null, float volumePercentage = 1f, float? pitch = null, float delaySoundTime = 0f, string variationName = null, bool isChaining = false, bool isSingleSubscribedPlay = false)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return null;
			}
			if (MasterAudio.SoundsReady)
			{
				return MasterAudio.PlaySoundAtVolume(sType, volumePercentage, Vector3.zero, pitch, sourceTrans, variationName, false, delaySoundTime, false, true, isChaining, isSingleSubscribedPlay, false);
			}
			Debug.LogError("MasterAudio not finished initializing sounds. Cannot play: " + sType);
			return null;
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x0003BCD8 File Offset: 0x00039ED8
		public static void PlaySound3DFollowTransformAndForget(string sType, Transform sourceTrans = null, float volumePercentage = 1f, float? pitch = null, float delaySoundTime = 0f, string variationName = null)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return;
			}
			if (!MasterAudio.SoundsReady)
			{
				Debug.LogError("MasterAudio not finished initializing sounds. Cannot play: " + sType);
				return;
			}
			MasterAudio.PlaySoundAtVolume(sType, volumePercentage, Vector3.zero, pitch, sourceTrans, variationName, true, delaySoundTime, false, false, false, false, false);
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x0003BD24 File Offset: 0x00039F24
		public static PlaySoundResult PlaySound3DFollowTransform(string sType, Transform sourceTrans = null, float volumePercentage = 1f, float? pitch = null, float delaySoundTime = 0f, string variationName = null, bool isChaining = false, bool isSingleSubscribedPlay = false)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return null;
			}
			if (MasterAudio.SoundsReady)
			{
				return MasterAudio.PlaySoundAtVolume(sType, volumePercentage, Vector3.zero, pitch, sourceTrans, variationName, true, delaySoundTime, false, true, isChaining, isSingleSubscribedPlay, false);
			}
			Debug.LogError("MasterAudio not finished initializing sounds. Cannot play: " + sType);
			return null;
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x0003BD74 File Offset: 0x00039F74
		public static void PlaySound3DAndForget(string sType, Transform sourceTrans = null, bool attachToSource = false, float volumePercentage = 1f, float? pitch = null, float delaySoundTime = 0f, string variationName = null)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return;
			}
			if (!MasterAudio.SoundsReady)
			{
				Debug.LogError("MasterAudio not finished initializing sounds. Cannot play: " + sType);
				return;
			}
			MasterAudio.PlaySoundAtVolume(sType, volumePercentage, Vector3.zero, pitch, sourceTrans, variationName, attachToSource, delaySoundTime, false, false, false, false, false);
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x0003BDC4 File Offset: 0x00039FC4
		public static IEnumerator PlaySoundAndWaitUntilFinished(string sType, float volumePercentage = 1f, float? pitch = null, float delaySoundTime = 0f, string variationName = null)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				yield break;
			}
			if (!MasterAudio.SoundsReady)
			{
				Debug.LogError("MasterAudio not finished initializing sounds. Cannot play: " + sType);
				yield break;
			}
			PlaySoundResult sound = MasterAudio.PlaySound(sType, volumePercentage, pitch, delaySoundTime, variationName, false, true);
			bool done = false;
			if (sound == null || sound.ActingVariation == null)
			{
				yield break;
			}
			sound.ActingVariation.SoundFinished += delegate()
			{
				done = true;
			};
			while (!done)
			{
				yield return MasterAudio.EndOfFrameDelay;
			}
			yield break;
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x0003BE20 File Offset: 0x0003A020
		public static IEnumerator PlaySound3DAtTransformAndWaitUntilFinished(string sType, Transform sourceTrans, float volumePercentage = 1f, float? pitch = null, float delaySoundTime = 0f, string variationName = null)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				yield break;
			}
			if (!MasterAudio.SoundsReady)
			{
				Debug.LogError("MasterAudio not finished initializing sounds. Cannot play: " + sType);
				yield break;
			}
			PlaySoundResult sound = MasterAudio.PlaySound3DAtTransform(sType, sourceTrans, volumePercentage, pitch, delaySoundTime, variationName, false, true);
			bool done = false;
			if (sound == null || sound.ActingVariation == null)
			{
				yield break;
			}
			sound.ActingVariation.SoundFinished += delegate()
			{
				done = true;
			};
			while (!done)
			{
				yield return MasterAudio.EndOfFrameDelay;
			}
			yield break;
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x0003BE8C File Offset: 0x0003A08C
		public static IEnumerator PlaySound3DFollowTransformAndWaitUntilFinished(string sType, Transform sourceTrans, float volumePercentage = 1f, float? pitch = null, float delaySoundTime = 0f, string variationName = null)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				yield break;
			}
			if (!MasterAudio.SoundsReady)
			{
				Debug.LogError("MasterAudio not finished initializing sounds. Cannot play: " + sType);
				yield break;
			}
			PlaySoundResult sound = MasterAudio.PlaySound3DFollowTransform(sType, sourceTrans, volumePercentage, pitch, delaySoundTime, variationName, false, true);
			bool done = false;
			if (sound == null || sound.ActingVariation == null)
			{
				yield break;
			}
			sound.ActingVariation.SoundFinished += delegate()
			{
				done = true;
			};
			while (!done)
			{
				yield return MasterAudio.EndOfFrameDelay;
			}
			yield break;
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x0003BEF8 File Offset: 0x0003A0F8
		private static PlaySoundResult PlaySoundAtVolume(string sType, float volumePercentage, Vector3 sourcePosition, float? pitch = null, Transform sourceTrans = null, string variationName = null, bool attachToSource = false, float delaySoundTime = 0f, bool useVector3 = false, bool makePlaySoundResult = false, bool isChaining = false, bool isSingleSubscribedPlay = false, bool triggeredAsChildGroup = false)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return null;
			}
			if (!MasterAudio.SoundsReady || sType == string.Empty || sType == "[None]")
			{
				return null;
			}
			if (!MasterAudio.AudioSourcesBySoundType.ContainsKey(sType))
			{
				string text = "MasterAudio could not find sound: " + sType + ". If your Scene just changed, this could happen when an OnDisable or OnInvisible event sound happened to a per-scene sound, which is expected.";
				if (sourceTrans != null)
				{
					text = text + " Triggered by prefab: " + sourceTrans.name;
				}
				MasterAudio.LogWarning(text);
				return null;
			}
			MasterAudio.AudioGroupInfo audioGroupInfo = MasterAudio.AudioSourcesBySoundType[sType];
			MasterAudioGroup group = audioGroupInfo.Group;
			bool flag = MasterAudio.LoggingEnabledForGroup(group);
			if (audioGroupInfo.Group.childGroupMode == MasterAudioGroup.ChildGroupMode.TriggerLinkedGroupsWhenRequested && !triggeredAsChildGroup)
			{
				for (int i = 0; i < audioGroupInfo.Group.childSoundGroups.Count; i++)
				{
					string sType2 = audioGroupInfo.Group.childSoundGroups[i];
					MasterAudio.PlaySoundAtVolume(sType2, volumePercentage, sourcePosition, pitch, sourceTrans, null, attachToSource, delaySoundTime, useVector3, false, false, false, true);
				}
			}
			if (MasterAudio.Instance.mixerMuted)
			{
				if (flag)
				{
					MasterAudio.LogMessage("MasterAudio skipped playing sound: " + sType + " because the Mixer is muted.");
				}
				return null;
			}
			if (group.isMuted)
			{
				if (flag)
				{
					MasterAudio.LogMessage("MasterAudio skipped playing sound: " + sType + " because the Group is muted.");
				}
				return null;
			}
			if (MasterAudio.SoloedGroups.Count > 0 && !MasterAudio.SoloedGroups.Contains(group))
			{
				if (flag)
				{
					MasterAudio.LogMessage("MasterAudio skipped playing sound: " + sType + " because there are one or more Groups soloed. This one is not.");
				}
				return null;
			}
			audioGroupInfo.PlayedForWarming = MasterAudio.IsWarming;
			if (group.curVariationMode == MasterAudioGroup.VariationMode.Normal)
			{
				switch (group.limitMode)
				{
				case MasterAudioGroup.LimitMode.None:
					MasterAudio.SetLastPlayed(audioGroupInfo);
					break;
				case MasterAudioGroup.LimitMode.FrameBased:
					if (Time.frameCount - audioGroupInfo.LastFramePlayed < group.limitPerXFrames)
					{
						if (flag)
						{
							MasterAudio.LogMessage("Master Audio skipped playing sound: " + sType + " due to Group's Per Frame Limit.");
						}
						return null;
					}
					audioGroupInfo.LastFramePlayed = Time.frameCount;
					break;
				case MasterAudioGroup.LimitMode.TimeBased:
					if (group.minimumTimeBetween > 0f)
					{
						if (Time.realtimeSinceStartup < audioGroupInfo.LastTimePlayed + group.minimumTimeBetween)
						{
							if (flag)
							{
								MasterAudio.LogMessage("MasterAudio skipped playing sound: " + sType + " due to Group's Min Seconds Between setting.");
							}
							return null;
						}
						audioGroupInfo.LastTimePlayed = Time.realtimeSinceStartup;
					}
					break;
				}
			}
			else
			{
				MasterAudio.SetLastPlayed(audioGroupInfo);
			}
			List<MasterAudio.AudioInfo> sources = audioGroupInfo.Sources;
			bool flag2 = string.IsNullOrEmpty(variationName);
			if (sources.Count == 0)
			{
				if (flag)
				{
					MasterAudio.LogMessage("Sound Group {" + sType + "} has no active variations.");
				}
				return null;
			}
			if (group.curVariationMode == MasterAudioGroup.VariationMode.Normal && audioGroupInfo.Group.limitPolyphony)
			{
				int voiceLimitCount = audioGroupInfo.Group.voiceLimitCount;
				int num = 0;
				for (int j = 0; j < audioGroupInfo.Sources.Count; j++)
				{
					if (!(audioGroupInfo.Sources[j].Source == null))
					{
						if (audioGroupInfo.Sources[j].Source.isPlaying)
						{
							num++;
							if (num >= voiceLimitCount)
							{
								if (flag)
								{
									MasterAudio.LogMessage("Polyphony limit of group: " + audioGroupInfo.Group.GameObjectName + " exceeded. Will not play this sound for this instance.");
								}
								return null;
							}
						}
					}
				}
			}
			GroupBus busForGroup = audioGroupInfo.Group.BusForGroup;
			if (busForGroup != null && busForGroup.BusVoiceLimitReached)
			{
				if (!busForGroup.stopOldest)
				{
					if (flag)
					{
						MasterAudio.LogMessage("Bus voice limit has been reached. Cannot play the sound: " + audioGroupInfo.Group.GameObjectName + " until one voice has stopped playing. You can turn on the 'Stop Oldest' option for the bus to change ");
					}
					return null;
				}
				MasterAudio.StopOldestSoundOnBus(busForGroup);
			}
			MasterAudio.AudioInfo audioInfo = null;
			if (sources.Count == 1)
			{
				if (flag)
				{
					MasterAudio.LogMessage("Cueing only child of " + sType);
				}
				audioInfo = sources[0];
			}
			List<int> list = null;
			int? randomIndex = null;
			List<int> list2 = null;
			int num2 = -1;
			if (audioInfo == null)
			{
				if (!MasterAudio._randomizer.ContainsKey(sType))
				{
					Debug.Log("Sound Group {" + sType + "} has no active Variations.");
					return null;
				}
				if (flag2)
				{
					list = MasterAudio._randomizer[sType];
					randomIndex = new int?(0);
					num2 = list[randomIndex.Value];
					audioInfo = sources[num2];
					list2 = MasterAudio._randomizerLeftovers[sType];
					list2.Remove(num2);
					if (flag)
					{
						MasterAudio.LogMessage(string.Format("Cueing child {0} of {1}", list[randomIndex.Value], sType));
					}
				}
				else
				{
					bool flag3 = false;
					int num3 = 0;
					for (int k = 0; k < sources.Count; k++)
					{
						MasterAudio.AudioInfo audioInfo2 = sources[k];
						if (!(audioInfo2.Source.name != variationName))
						{
							num3++;
							if (audioInfo2.Variation.IsAvailableToPlay)
							{
								audioInfo = audioInfo2;
								flag3 = true;
								num2 = k;
								break;
							}
						}
					}
					if (!flag3)
					{
						if (num3 == 0)
						{
							if (flag)
							{
								MasterAudio.LogMessage("Can't find variation {" + variationName + "} of " + sType);
							}
						}
						else if (flag)
						{
							MasterAudio.LogMessage("Can't find non-busy variation {" + variationName + "} of " + sType);
						}
						return null;
					}
					if (flag)
					{
						MasterAudio.LogMessage(string.Format("Cueing child named '{0}' of {1}", variationName, sType));
					}
				}
			}
			if (audioInfo.Variation == null)
			{
				return null;
			}
			if (audioInfo.Variation.audLocation == MasterAudio.AudioLocation.Clip && audioInfo.Variation.VarAudio.clip == null)
			{
				if (flag)
				{
					MasterAudio.LogMessage(string.Format("Child named '{0}' of {1} has no audio assigned to it so nothing will be played.", audioInfo.Variation.name, sType));
				}
				MasterAudio.RemoveClipAndRefillIfEmpty(audioGroupInfo, flag2, randomIndex, list, sType, num2, flag);
				return null;
			}
			if (audioGroupInfo.Group.curVariationMode == MasterAudioGroup.VariationMode.Dialog)
			{
				if (audioGroupInfo.Group.useDialogFadeOut)
				{
					MasterAudio.FadeOutAllOfSound(audioGroupInfo.Group.GameObjectName, audioGroupInfo.Group.dialogFadeOutTime);
				}
				else
				{
					MasterAudio.StopAllOfSound(audioGroupInfo.Group.GameObjectName);
				}
			}
			bool flag4 = false;
			bool flag5 = false;
			PlaySoundResult playSoundResult;
			bool flag8;
			do
			{
				playSoundResult = MasterAudio.PlaySoundIfAvailable(audioInfo, sourcePosition, volumePercentage, ref flag5, pitch, audioGroupInfo, sourceTrans, attachToSource, delaySoundTime, useVector3, makePlaySoundResult, isChaining, isSingleSubscribedPlay);
				bool flag6 = makePlaySoundResult && playSoundResult != null && (playSoundResult.SoundPlayed || playSoundResult.SoundScheduled);
				bool flag7 = !makePlaySoundResult && flag5;
				flag8 = (flag6 || flag7);
				if (flag8)
				{
					flag4 = true;
					if (!MasterAudio.IsWarming)
					{
						MasterAudio.RemoveClipAndRefillIfEmpty(audioGroupInfo, flag2, randomIndex, list, sType, num2, flag);
					}
				}
				else if (flag2)
				{
					if (list2 != null && list2.Count > 0)
					{
						audioInfo = sources[list2[0]];
						if (flag)
						{
							MasterAudio.LogMessage("Child was busy. Cueing child {" + sources[list2[0]].Source.name + "} of " + sType);
						}
						list2.RemoveAt(0);
					}
				}
				else
				{
					if (flag)
					{
						MasterAudio.LogMessage("Child was busy. Since you wanted a named Variation, no others to try. Aborting.");
					}
					if (list2 != null)
					{
						list2.Clear();
					}
				}
			}
			while (!flag4 && list2 != null && list2.Count > 0);
			if (!flag8)
			{
				if (flag)
				{
					MasterAudio.LogMessage("All children of " + sType + " were busy. Will not play this sound for this instance.");
				}
			}
			else
			{
				if (audioGroupInfo.Group.childGroupMode == MasterAudioGroup.ChildGroupMode.TriggerLinkedGroupsWhenPlayed && !triggeredAsChildGroup && !MasterAudio.IsWarming)
				{
					for (int l = 0; l < audioGroupInfo.Group.childSoundGroups.Count; l++)
					{
						string sType3 = audioGroupInfo.Group.childSoundGroups[l];
						MasterAudio.PlaySoundAtVolume(sType3, volumePercentage, sourcePosition, pitch, sourceTrans, null, attachToSource, delaySoundTime, useVector3, false, false, false, true);
					}
				}
				if (audioGroupInfo.Group.soundPlayedEventActive)
				{
					MasterAudio.FireCustomEvent(audioGroupInfo.Group.soundPlayedCustomEvent, MasterAudio.Instance._trans.position, true);
				}
			}
			return playSoundResult;
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x0003C778 File Offset: 0x0003A978
		private static void SetLastPlayed(MasterAudio.AudioGroupInfo grp)
		{
			grp.LastTimePlayed = Time.realtimeSinceStartup;
			grp.LastFramePlayed = Time.frameCount;
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x0003C790 File Offset: 0x0003A990
		private static void RemoveClipAndRefillIfEmpty(MasterAudio.AudioGroupInfo grp, bool isNonSpecific, int? randomIndex, List<int> choices, string sType, int pickedChoice, bool loggingEnabledForGrp)
		{
			if (isNonSpecific && randomIndex != null)
			{
				choices.RemoveAt(randomIndex.Value);
				MasterAudio._clipsPlayedBySoundTypeOldestFirst[sType].Add(pickedChoice);
				if (choices.Count == 0)
				{
					if (loggingEnabledForGrp)
					{
						MasterAudio.LogMessage("Refilling Variation pool: " + sType);
					}
					MasterAudio.RefillSoundGroupPool(sType);
				}
			}
			if (grp.Group.curVariationSequence == MasterAudioGroup.VariationSequence.TopToBottom && grp.Group.useInactivePeriodPoolRefill)
			{
				MasterAudio.UpdateRefillTime(sType, grp.Group.inactivePeriodSeconds);
			}
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x0003C82C File Offset: 0x0003AA2C
		private static PlaySoundResult PlaySoundIfAvailable(MasterAudio.AudioInfo info, Vector3 sourcePosition, float volumePercentage, ref bool forgetSoundPlayed, float? pitch = null, MasterAudio.AudioGroupInfo audioGroup = null, Transform sourceTrans = null, bool attachToSource = false, float delaySoundTime = 0f, bool useVector3 = false, bool makePlaySoundResult = false, bool isChaining = false, bool isSingleSubscribedPlay = false)
		{
			if (info.Source == null)
			{
				return null;
			}
			MasterAudioGroup group = audioGroup.Group;
			if (group.curVariationMode == MasterAudioGroup.VariationMode.Normal && info.Source.isPlaying)
			{
				float audioPlayedPercentage = AudioUtil.GetAudioPlayedPercentage(info.Source);
				int retriggerPercentage = group.retriggerPercentage;
				if (audioPlayedPercentage < (float)retriggerPercentage)
				{
					return null;
				}
			}
			info.Variation.Stop(false);
			info.Variation.ObjectToFollow = null;
			bool flag = MasterAudio.Instance.prioritizeOnDistance && (MasterAudio.Instance.useClipAgePriority || info.Variation.ParentGroup.useClipAgePriority);
			if (useVector3)
			{
				info.Source.transform.position = sourcePosition;
				if (MasterAudio.Instance.prioritizeOnDistance)
				{
					AudioPrioritizer.Set3DPriority(info.Source, flag);
				}
			}
			else if (sourceTrans != null)
			{
				if (attachToSource)
				{
					info.Variation.ObjectToFollow = sourceTrans;
				}
				else
				{
					info.Source.transform.position = sourceTrans.position;
					info.Variation.ObjectToTriggerFrom = sourceTrans;
				}
				if (MasterAudio.Instance.prioritizeOnDistance)
				{
					AudioPrioritizer.Set3DPriority(info.Source, flag);
				}
			}
			else
			{
				if (MasterAudio.Instance.prioritizeOnDistance)
				{
					AudioPrioritizer.Set2DSoundPriority(info.Source);
				}
				info.Source.transform.localPosition = Vector3.zero;
			}
			float groupMasterVolume = group.groupMasterVolume;
			float busVolume = MasterAudio.GetBusVolume(group);
			float num = info.OriginalVolume;
			float num2 = 0f;
			if (info.Variation.useRandomVolume)
			{
				num2 = UnityEngine.Random.Range(info.Variation.randomVolumeMin, info.Variation.randomVolumeMax);
				SoundGroupVariation.RandomVolumeMode randomVolumeMode = info.Variation.randomVolumeMode;
				if (randomVolumeMode != SoundGroupVariation.RandomVolumeMode.AddToClipVolume)
				{
					if (randomVolumeMode == SoundGroupVariation.RandomVolumeMode.IgnoreClipVolume)
					{
						num = num2;
					}
				}
				else
				{
					num += num2;
				}
			}
			float num3 = num * groupMasterVolume * busVolume * MasterAudio.Instance._masterAudioVolume;
			float num4 = num3 * volumePercentage;
			float num5 = num4;
			info.Source.volume = num5;
			info.LastPercentageVolume = volumePercentage;
			info.LastRandomVolume = num2;
			if (!info.Variation.GameObj.activeInHierarchy)
			{
				return null;
			}
			PlaySoundResult playSoundResult = null;
			if (makePlaySoundResult)
			{
				playSoundResult = new PlaySoundResult
				{
					ActingVariation = info.Variation
				};
				if (delaySoundTime > 0f)
				{
					playSoundResult.SoundScheduled = true;
				}
				else
				{
					playSoundResult.SoundPlayed = true;
				}
			}
			else
			{
				forgetSoundPlayed = true;
			}
			string gameObjectName = group.GameObjectName;
			bool flag2 = group.curVariationMode == MasterAudioGroup.VariationMode.LoopedChain;
			if (flag2)
			{
				if (!isChaining)
				{
					group.ChainLoopCount = 0;
				}
				Transform objectToFollow = info.Variation.ObjectToFollow;
				if (group.ActiveVoices > 0 && !isChaining)
				{
					MasterAudio.StopAllOfSound(gameObjectName);
				}
				info.Variation.ObjectToFollow = objectToFollow;
			}
			info.Variation.Play(pitch, num5, gameObjectName, volumePercentage, num5, pitch, sourceTrans, attachToSource, delaySoundTime, isChaining, isSingleSubscribedPlay);
			return playSoundResult;
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x0003CB4C File Offset: 0x0003AD4C
		public static void DuckSoundGroup(string soundGroupName, AudioSource aSource)
		{
			MasterAudio instance = MasterAudio.Instance;
			if (!instance.EnableMusicDucking || !instance.duckingBySoundType.ContainsKey(soundGroupName) || aSource.clip == null)
			{
				return;
			}
			DuckGroupInfo duckGroupInfo = instance.duckingBySoundType[soundGroupName];
			float length = aSource.clip.length;
			float pitch = aSource.pitch;
			List<PlaylistController> instances = PlaylistController.Instances;
			for (int i = 0; i < instances.Count; i++)
			{
				instances[i].DuckMusicForTime(length, pitch, duckGroupInfo.riseVolStart);
			}
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x0003CBE8 File Offset: 0x0003ADE8
		private static void StopPauseOrUnpauseSoundsOfTransform(Transform trans, List<MasterAudio.AudioInfo> varList, MasterAudio.VariationCommand varCmd)
		{
			MasterAudioGroup masterAudioGroup = null;
			for (int i = 0; i < varList.Count; i++)
			{
				SoundGroupVariation variation = varList[i].Variation;
				if (variation.WasTriggeredFromTransform(trans))
				{
					if (masterAudioGroup == null)
					{
						string gameObjectName = variation.ParentGroup.GameObjectName;
						masterAudioGroup = MasterAudio.GrabGroup(gameObjectName, true);
					}
					bool stopEndDetection = masterAudioGroup != null && masterAudioGroup.curVariationMode == MasterAudioGroup.VariationMode.LoopedChain;
					switch (varCmd)
					{
					case MasterAudio.VariationCommand.Stop:
						variation.Stop(stopEndDetection);
						break;
					case MasterAudio.VariationCommand.Pause:
						variation.Pause();
						break;
					case MasterAudio.VariationCommand.Unpause:
						if (AudioUtil.IsAudioPaused(variation.VarAudio))
						{
							variation.VarAudio.Play();
						}
						break;
					}
				}
			}
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x0003CCBC File Offset: 0x0003AEBC
		public static void StopAllSoundsOfTransform(Transform trans)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return;
			}
			foreach (string key in MasterAudio.AudioSourcesBySoundType.Keys)
			{
				List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[key].Sources;
				MasterAudio.StopPauseOrUnpauseSoundsOfTransform(trans, sources, MasterAudio.VariationCommand.Stop);
			}
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x0003CD44 File Offset: 0x0003AF44
		public static void StopSoundGroupOfTransform(Transform trans, string sType)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return;
			}
			if (!MasterAudio.AudioSourcesBySoundType.ContainsKey(sType))
			{
				Debug.LogWarning("Could not locate group '" + sType + "'.");
				return;
			}
			List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[sType].Sources;
			MasterAudio.StopPauseOrUnpauseSoundsOfTransform(trans, sources, MasterAudio.VariationCommand.Stop);
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x0003CD9C File Offset: 0x0003AF9C
		public static void PauseAllSoundsOfTransform(Transform trans)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return;
			}
			foreach (string key in MasterAudio.AudioSourcesBySoundType.Keys)
			{
				List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[key].Sources;
				MasterAudio.StopPauseOrUnpauseSoundsOfTransform(trans, sources, MasterAudio.VariationCommand.Pause);
			}
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x0003CE24 File Offset: 0x0003B024
		public static void PauseSoundGroupOfTransform(Transform trans, string sType)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return;
			}
			if (!MasterAudio.AudioSourcesBySoundType.ContainsKey(sType))
			{
				Debug.LogWarning("Could not locate group '" + sType + "'.");
				return;
			}
			List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[sType].Sources;
			MasterAudio.StopPauseOrUnpauseSoundsOfTransform(trans, sources, MasterAudio.VariationCommand.Pause);
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x0003CE7C File Offset: 0x0003B07C
		public static void UnpauseAllSoundsOfTransform(Transform trans)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return;
			}
			foreach (string key in MasterAudio.AudioSourcesBySoundType.Keys)
			{
				List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[key].Sources;
				MasterAudio.StopPauseOrUnpauseSoundsOfTransform(trans, sources, MasterAudio.VariationCommand.Unpause);
			}
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x0003CF04 File Offset: 0x0003B104
		public static void UnpauseSoundGroupOfTransform(Transform trans, string sType)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return;
			}
			if (!MasterAudio.AudioSourcesBySoundType.ContainsKey(sType))
			{
				Debug.LogWarning("Could not locate group '" + sType + "'.");
				return;
			}
			List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[sType].Sources;
			MasterAudio.StopPauseOrUnpauseSoundsOfTransform(trans, sources, MasterAudio.VariationCommand.Unpause);
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x0003CF5C File Offset: 0x0003B15C
		public static void FadeOutSoundGroupOfTransform(Transform trans, string sType, float fadeTime)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return;
			}
			if (!MasterAudio.AudioSourcesBySoundType.ContainsKey(sType))
			{
				Debug.LogWarning("Could not locate group '" + sType + "'.");
				return;
			}
			List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[sType].Sources;
			for (int i = 0; i < sources.Count; i++)
			{
				SoundGroupVariation variation = sources[i].Variation;
				if (variation.WasTriggeredFromTransform(trans))
				{
					variation.FadeOutNow(fadeTime);
				}
			}
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x0003CFE8 File Offset: 0x0003B1E8
		public static void StopAllOfSound(string sType)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return;
			}
			if (!MasterAudio.AudioSourcesBySoundType.ContainsKey(sType))
			{
				Debug.LogWarning("Could not locate group '" + sType + "'.");
				return;
			}
			List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[sType].Sources;
			MasterAudioGroup masterAudioGroup = MasterAudio.GrabGroup(sType, true);
			bool stopEndDetection = masterAudioGroup != null && masterAudioGroup.curVariationMode == MasterAudioGroup.VariationMode.LoopedChain;
			foreach (MasterAudio.AudioInfo audioInfo in sources)
			{
				audioInfo.Variation.Stop(stopEndDetection);
			}
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x0003D0B4 File Offset: 0x0003B2B4
		public static void FadeOutAllOfSound(string sType, float fadeTime)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return;
			}
			if (!MasterAudio.AudioSourcesBySoundType.ContainsKey(sType))
			{
				Debug.LogWarning("Could not locate group '" + sType + "'.");
				return;
			}
			List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[sType].Sources;
			foreach (MasterAudio.AudioInfo audioInfo in sources)
			{
				audioInfo.Variation.FadeOutNow(fadeTime);
			}
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x0003D15C File Offset: 0x0003B35C
		public static List<SoundGroupVariation> GetAllPlayingVariations()
		{
			List<SoundGroupVariation> list = new List<SoundGroupVariation>(32);
			foreach (string key in MasterAudio.AudioSourcesBySoundType.Keys)
			{
				List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[key].Sources;
				for (int i = 0; i < sources.Count; i++)
				{
					SoundGroupVariation variation = sources[i].Variation;
					if (variation.IsPlaying)
					{
						list.Add(variation);
					}
				}
			}
			return list;
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x0003D21C File Offset: 0x0003B41C
		public static List<SoundGroupVariation> GetAllPlayingVariationsInBus(string busName)
		{
			List<SoundGroupVariation> list = new List<SoundGroupVariation>(32);
			int busIndex = MasterAudio.GetBusIndex(busName, false);
			if (busIndex < 0)
			{
				return list;
			}
			foreach (KeyValuePair<string, MasterAudio.AudioGroupInfo> keyValuePair in MasterAudio.AudioSourcesBySoundType)
			{
				MasterAudio.AudioGroupInfo value = keyValuePair.Value;
				MasterAudioGroup group = value.Group;
				if (group.busIndex == busIndex)
				{
					for (int i = 0; i < value.Sources.Count; i++)
					{
						SoundGroupVariation variation = value.Sources[i].Variation;
						if (variation.IsPlaying)
						{
							list.Add(variation);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x0003D2DC File Offset: 0x0003B4DC
		public static void CreateGroupVariationFromClip(string sType, AudioClip clip, string variationName, float volume = 1f, float pitch = 1f)
		{
			if (!MasterAudio.SoundsReady)
			{
				Debug.LogError("MasterAudio not finished initializing sounds. Cannot create change variation clip yet.");
				return;
			}
			if (!MasterAudio.AudioSourcesBySoundType.ContainsKey(sType))
			{
				Debug.LogWarning("Could not locate group '" + sType + "'.");
				return;
			}
			MasterAudio.AudioGroupInfo audioGroupInfo = MasterAudio.AudioSourcesBySoundType[sType];
			bool flag = false;
			for (int i = 0; i < audioGroupInfo.Sources.Count; i++)
			{
				MasterAudio.AudioInfo audioInfo = audioGroupInfo.Sources[i];
				if (!(audioInfo.Variation.name != variationName))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				MasterAudio.LogWarning("You already have a Variation for this Group named '" + variationName + "'. \n\nPlease rename these Variations when finished to be unique, or you may not be able to play them by name if you have a need to.");
			}
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(MasterAudio.Instance.soundGroupVariationTemplate.gameObject, audioGroupInfo.Group.transform.position, Quaternion.identity);
			gameObject.transform.name = variationName;
			gameObject.transform.parent = audioGroupInfo.Group.transform;
			AudioSource component = gameObject.GetComponent<AudioSource>();
			component.clip = clip;
			component.pitch = pitch;
			SoundGroupVariation component2 = gameObject.GetComponent<SoundGroupVariation>();
			if (component2.VariationUpdater != null)
			{
				component2.DisableUpdater();
			}
			MasterAudio.AudioInfo item = new MasterAudio.AudioInfo(component2, component2.VarAudio, volume);
			audioGroupInfo.Sources.Add(item);
			if (!MasterAudio._randomizer.ContainsKey(sType))
			{
				return;
			}
			MasterAudio._randomizer[sType].Add(audioGroupInfo.Sources.Count - 1);
			MasterAudio._randomizerLeftovers[sType].Add(audioGroupInfo.Sources.Count - 1);
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x0003D494 File Offset: 0x0003B694
		public static void ChangeVariationPitch(string sType, bool changeAllVariations, string variationName, float pitch)
		{
			if (!MasterAudio.SoundsReady)
			{
				Debug.LogError("MasterAudio not finished initializing sounds. Cannot change variation clip yet.");
				return;
			}
			if (!MasterAudio.AudioSourcesBySoundType.ContainsKey(sType))
			{
				Debug.LogWarning("Could not locate group '" + sType + "'.");
				return;
			}
			MasterAudio.AudioGroupInfo audioGroupInfo = MasterAudio.AudioSourcesBySoundType[sType];
			int num = 0;
			for (int i = 0; i < audioGroupInfo.Sources.Count; i++)
			{
				MasterAudio.AudioInfo audioInfo = audioGroupInfo.Sources[i];
				if (changeAllVariations || !(audioInfo.Source.transform.name != variationName))
				{
					audioInfo.Variation.original_pitch = pitch;
					AudioSource varAudio = audioInfo.Variation.VarAudio;
					if (varAudio != null)
					{
						varAudio.pitch = pitch;
					}
					num++;
				}
			}
			if (num == 0 && !changeAllVariations)
			{
				Debug.Log("Could not find any matching variations of Sound Group '" + sType + "' to change the pitch of.");
			}
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x0003D58C File Offset: 0x0003B78C
		public static void ChangeVariationVolume(string sType, bool changeAllVariations, string variationName, float volume)
		{
			if (!MasterAudio.SoundsReady)
			{
				Debug.LogError("MasterAudio not finished initializing sounds. Cannot change variation clip yet.");
				return;
			}
			if (!MasterAudio.AudioSourcesBySoundType.ContainsKey(sType))
			{
				Debug.LogWarning("Could not locate group '" + sType + "'.");
				return;
			}
			MasterAudio.AudioGroupInfo audioGroupInfo = MasterAudio.AudioSourcesBySoundType[sType];
			int num = 0;
			for (int i = 0; i < audioGroupInfo.Sources.Count; i++)
			{
				MasterAudio.AudioInfo audioInfo = audioGroupInfo.Sources[i];
				if (changeAllVariations || !(audioInfo.Source.transform.name != variationName))
				{
					audioInfo.OriginalVolume = volume;
					num++;
				}
			}
			if (num == 0 && !changeAllVariations)
			{
				Debug.Log("Could not find any matching variations of Sound Group '" + sType + "' to change the volume of.");
			}
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x0003D660 File Offset: 0x0003B860
		public static void ChangeVariationClipFromResources(string sType, bool changeAllVariations, string variationName, string resourceFileName)
		{
			if (!MasterAudio.SoundsReady)
			{
				Debug.LogError("MasterAudio not finished initializing sounds. Cannot create change variation clip yet.");
				return;
			}
			AudioClip audioClip = Resources.Load(resourceFileName) as AudioClip;
			if (audioClip == null)
			{
				MasterAudio.LogWarning("Resource file '" + resourceFileName + "' could not be located.");
				return;
			}
			MasterAudio.ChangeVariationClip(sType, changeAllVariations, variationName, audioClip);
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x0003D6BC File Offset: 0x0003B8BC
		public static void ChangeVariationClip(string sType, bool changeAllVariations, string variationName, AudioClip clip)
		{
			if (!MasterAudio.SoundsReady)
			{
				Debug.LogError("MasterAudio not finished initializing sounds. Cannot create change variation clip yet.");
				return;
			}
			if (!MasterAudio.AudioSourcesBySoundType.ContainsKey(sType))
			{
				Debug.LogWarning("Could not locate group '" + sType + "'.");
				return;
			}
			MasterAudio.AudioGroupInfo audioGroupInfo = MasterAudio.AudioSourcesBySoundType[sType];
			for (int i = 0; i < audioGroupInfo.Sources.Count; i++)
			{
				MasterAudio.AudioInfo audioInfo = audioGroupInfo.Sources[i];
				if (changeAllVariations || audioInfo.Source.transform.name == variationName)
				{
					audioInfo.Source.clip = clip;
				}
			}
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x0003D768 File Offset: 0x0003B968
		public static float GetVariationLength(string sType, string variationName)
		{
			MasterAudioGroup masterAudioGroup = MasterAudio.GrabGroup(sType, true);
			if (masterAudioGroup == null)
			{
				return -1f;
			}
			SoundGroupVariation soundGroupVariation = null;
			foreach (SoundGroupVariation soundGroupVariation2 in masterAudioGroup.groupVariations)
			{
				if (!(soundGroupVariation2.name != variationName))
				{
					soundGroupVariation = soundGroupVariation2;
					break;
				}
			}
			if (soundGroupVariation == null)
			{
				MasterAudio.LogError(string.Concat(new string[]
				{
					"Could not find Variation '",
					variationName,
					"' in Sound Group '",
					sType,
					"'."
				}));
				return -1f;
			}
			if (soundGroupVariation.audLocation == MasterAudio.AudioLocation.ResourceFile)
			{
				MasterAudio.LogError(string.Concat(new string[]
				{
					"Variation '",
					variationName,
					"' in Sound Group '",
					sType,
					"' length cannot be determined because it's a Resource Files."
				}));
				return -1f;
			}
			if (soundGroupVariation.audLocation == MasterAudio.AudioLocation.FileOnInternet)
			{
				MasterAudio.LogError(string.Concat(new string[]
				{
					"Variation '",
					variationName,
					"' in Sound Group '",
					sType,
					"' length cannot be determined because it's an Internet File."
				}));
				return -1f;
			}
			AudioClip clip = soundGroupVariation.VarAudio.clip;
			if (clip == null)
			{
				MasterAudio.LogError(string.Concat(new string[]
				{
					"Variation '",
					variationName,
					"' in Sound Group '",
					sType,
					"' has no Audio Clip."
				}));
				return -1f;
			}
			if (soundGroupVariation.VarAudio.pitch > 0f)
			{
				return clip.length / soundGroupVariation.VarAudio.pitch;
			}
			MasterAudio.LogError(string.Concat(new string[]
			{
				"Variation '",
				variationName,
				"' in Sound Group '",
				sType,
				"' has negative or zero pitch. Cannot compute length."
			}));
			return -1f;
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x0003D974 File Offset: 0x0003BB74
		public static void RefillSoundGroupPool(string sType)
		{
			MasterAudioGroup masterAudioGroup = MasterAudio.GrabGroup(sType, false);
			if (masterAudioGroup == null)
			{
				return;
			}
			List<int> list = MasterAudio._randomizer[sType];
			List<int> list2 = MasterAudio._clipsPlayedBySoundTypeOldestFirst[sType];
			if (list.Count > 0)
			{
				list2.AddRange(list);
				list.Clear();
			}
			int? num = null;
			if (list2.Count > 0)
			{
				num = new int?(list2[list2.Count - 1]);
			}
			if (masterAudioGroup.curVariationSequence == MasterAudioGroup.VariationSequence.Randomized)
			{
				ArrayListUtil.SortIntArray(ref list2);
				if (num != null && num.Value == list2[0])
				{
					int item = list2[0];
					list2.RemoveAt(0);
					list2.Insert(UnityEngine.Random.Range(1, list2.Count), item);
				}
			}
			list.AddRange(list2);
			MasterAudio._randomizerLeftovers[sType].AddRange(list2);
			list2.Clear();
			if (masterAudioGroup.curVariationMode == MasterAudioGroup.VariationMode.LoopedChain)
			{
				masterAudioGroup.ChainLoopCount++;
			}
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x0003DA80 File Offset: 0x0003BC80
		public static bool SoundGroupExists(string sType)
		{
			MasterAudioGroup x = MasterAudio.GrabGroup(sType, false);
			return x != null;
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x0003DA9C File Offset: 0x0003BC9C
		public static void PauseSoundGroup(string sType)
		{
			MasterAudioGroup x = MasterAudio.GrabGroup(sType, true);
			if (x == null)
			{
				return;
			}
			List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[sType].Sources;
			for (int i = 0; i < sources.Count; i++)
			{
				SoundGroupVariation variation = sources[i].Variation;
				variation.Pause();
			}
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x0003DAFC File Offset: 0x0003BCFC
		public static void SetGroupSpatialBlend(string sType)
		{
			MasterAudioGroup x = MasterAudio.GrabGroup(sType, true);
			if (x == null)
			{
				return;
			}
			List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[sType].Sources;
			for (int i = 0; i < sources.Count; i++)
			{
				SoundGroupVariation variation = sources[i].Variation;
				variation.SetSpatialBlend();
			}
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x0003DB5C File Offset: 0x0003BD5C
		public void RouteGroupToUnityMixerGroup(string sType, AudioMixerGroup mixerGroup)
		{
			MasterAudioGroup x = MasterAudio.GrabGroup(sType, true);
			if (x == null)
			{
				return;
			}
			List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[sType].Sources;
			for (int i = 0; i < sources.Count; i++)
			{
				SoundGroupVariation variation = sources[i].Variation;
				variation.VarAudio.outputAudioMixerGroup = mixerGroup;
			}
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x0003DBC0 File Offset: 0x0003BDC0
		public static void UnpauseSoundGroup(string sType)
		{
			MasterAudioGroup x = MasterAudio.GrabGroup(sType, true);
			if (x == null)
			{
				return;
			}
			List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[sType].Sources;
			for (int i = 0; i < sources.Count; i++)
			{
				SoundGroupVariation variation = sources[i].Variation;
				if (AudioUtil.IsAudioPaused(variation.VarAudio))
				{
					variation.VarAudio.Play();
				}
			}
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x0003DC38 File Offset: 0x0003BE38
		public static void FadeSoundGroupToVolume(string sType, float newVolume, float fadeTime, Action completionCallback = null)
		{
			if (newVolume < 0f || newVolume > 1f)
			{
				Debug.LogError("Illegal volume passed to FadeSoundGroupToVolume: '" + newVolume + "'. Legal volumes are between 0 and 1");
				return;
			}
			if (fadeTime <= 0.1f)
			{
				MasterAudio.SetGroupVolume(sType, newVolume);
				if (completionCallback != null)
				{
					completionCallback();
				}
				return;
			}
			MasterAudioGroup masterAudioGroup = MasterAudio.GrabGroup(sType, true);
			if (masterAudioGroup == null)
			{
				return;
			}
			if (newVolume < 0f || newVolume > 1f)
			{
				Debug.Log("Cannot fade Sound Group '" + sType + "'. Invalid volume specified. Volume should be between 0 and 1.");
				return;
			}
			GroupFadeInfo groupFadeInfo = MasterAudio.GroupFades.Find((GroupFadeInfo obj) => obj.NameOfGroup == sType);
			if (groupFadeInfo != null)
			{
				groupFadeInfo.IsActive = false;
			}
			float volumeStep = (newVolume - masterAudioGroup.groupMasterVolume) / (fadeTime / AudioUtil.FrameTime());
			GroupFadeInfo groupFadeInfo2 = new GroupFadeInfo
			{
				NameOfGroup = sType,
				ActingGroup = masterAudioGroup,
				VolumeStep = volumeStep,
				TargetVolume = newVolume
			};
			if (completionCallback != null)
			{
				groupFadeInfo2.completionAction = completionCallback;
			}
			MasterAudio.GroupFades.Add(groupFadeInfo2);
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x0003DD78 File Offset: 0x0003BF78
		public static void RemoveSoundGroup(Transform groupTrans)
		{
			if (MasterAudio.SafeInstance == null || groupTrans == null)
			{
				return;
			}
			string name = groupTrans.name;
			MasterAudio instance = MasterAudio.Instance;
			if (instance.duckingBySoundType.ContainsKey(name))
			{
				instance.duckingBySoundType.Remove(name);
			}
			MasterAudio._randomizer.Remove(name);
			MasterAudio._randomizerLeftovers.Remove(name);
			MasterAudio._clipsPlayedBySoundTypeOldestFirst.Remove(name);
			MasterAudio.AudioSourcesBySoundType.Remove(name);
			MasterAudio.LastTimeSoundGroupPlayed.Remove(name);
			for (int i = 0; i < groupTrans.childCount; i++)
			{
				Transform child = groupTrans.GetChild(i);
				AudioSource component = child.GetComponent<AudioSource>();
				SoundGroupVariation component2 = child.GetComponent<SoundGroupVariation>();
				MasterAudio.AudioLocation audLocation = component2.audLocation;
				if (audLocation != MasterAudio.AudioLocation.ResourceFile)
				{
					if (audLocation == MasterAudio.AudioLocation.FileOnInternet)
					{
						AudioResourceOptimizer.DeleteAudioSourceFromList(component2.internetFileUrl, component);
					}
				}
				else
				{
					AudioResourceOptimizer.DeleteAudioSourceFromList(component2.resourceFileName, component);
				}
			}
			groupTrans.parent = null;
			UnityEngine.Object.Destroy(groupTrans.gameObject);
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x0003DE90 File Offset: 0x0003C090
		public static Transform CreateNewSoundGroup(DynamicSoundGroup aGroup, string creatorObjectName, bool errorOnExisting = true)
		{
			if (!MasterAudio.SceneHasMasterAudio)
			{
				return null;
			}
			if (!MasterAudio.SoundsReady)
			{
				Debug.LogError("MasterAudio not finished initializing sounds. Cannot create new group yet.");
				return null;
			}
			string name = aGroup.transform.name;
			MasterAudio instance = MasterAudio.Instance;
			if (MasterAudio.Instance.Trans.FindChild(name) != null)
			{
				if (errorOnExisting)
				{
					Debug.LogError("Cannot add a new Sound Group named '" + name + "' because there is already a Sound Group of that name.");
				}
				return null;
			}
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(instance.soundGroupTemplate.gameObject, instance.Trans.position, Quaternion.identity);
			Transform transform = gameObject.transform;
			transform.name = UtilStrings.TrimSpace(name);
			transform.parent = MasterAudio.Instance.Trans;
			for (int i = 0; i < aGroup.groupVariations.Count; i++)
			{
				DynamicGroupVariation dynamicGroupVariation = aGroup.groupVariations[i];
				for (int j = 0; j < dynamicGroupVariation.weight; j++)
				{
					GameObject gameObject2 = (GameObject)UnityEngine.Object.Instantiate(dynamicGroupVariation.gameObject, transform.position, Quaternion.identity);
					gameObject2.transform.parent = transform;
					UnityEngine.Object.Destroy(gameObject2.GetComponent<DynamicGroupVariation>());
					gameObject2.AddComponent<SoundGroupVariation>();
					SoundGroupVariation component = gameObject2.GetComponent<SoundGroupVariation>();
					string text = component.name;
					int num = text.IndexOf("(Clone)");
					if (num >= 0)
					{
						text = text.Substring(0, num);
					}
					AudioSource component2 = dynamicGroupVariation.GetComponent<AudioSource>();
					switch (dynamicGroupVariation.audLocation)
					{
					case MasterAudio.AudioLocation.Clip:
					{
						AudioClip clip = component2.clip;
						component.VarAudio.clip = clip;
						break;
					}
					case MasterAudio.AudioLocation.ResourceFile:
						AudioResourceOptimizer.AddTargetForClip(dynamicGroupVariation.resourceFileName, component.VarAudio);
						component.resourceFileName = dynamicGroupVariation.resourceFileName;
						component.useLocalization = dynamicGroupVariation.useLocalization;
						break;
					case MasterAudio.AudioLocation.FileOnInternet:
						AudioResourceOptimizer.AddTargetForClip(dynamicGroupVariation.internetFileUrl, component.VarAudio);
						component.internetFileUrl = dynamicGroupVariation.internetFileUrl;
						break;
					}
					component.audLocation = dynamicGroupVariation.audLocation;
					component.original_pitch = component2.pitch;
					component.transform.name = text;
					component.isExpanded = dynamicGroupVariation.isExpanded;
					component.useRandomPitch = dynamicGroupVariation.useRandomPitch;
					component.randomPitchMode = dynamicGroupVariation.randomPitchMode;
					component.randomPitchMin = dynamicGroupVariation.randomPitchMin;
					component.randomPitchMax = dynamicGroupVariation.randomPitchMax;
					component.useRandomVolume = dynamicGroupVariation.useRandomVolume;
					component.randomVolumeMode = dynamicGroupVariation.randomVolumeMode;
					component.randomVolumeMin = dynamicGroupVariation.randomVolumeMin;
					component.randomVolumeMax = dynamicGroupVariation.randomVolumeMax;
					component.useFades = dynamicGroupVariation.useFades;
					component.fadeInTime = dynamicGroupVariation.fadeInTime;
					component.fadeOutTime = dynamicGroupVariation.fadeOutTime;
					component.useIntroSilence = dynamicGroupVariation.useIntroSilence;
					component.introSilenceMin = dynamicGroupVariation.introSilenceMin;
					component.introSilenceMax = dynamicGroupVariation.introSilenceMax;
					component.fxTailTime = dynamicGroupVariation.fxTailTime;
					component.useRandomStartTime = dynamicGroupVariation.useRandomStartTime;
					component.randomStartMinPercent = dynamicGroupVariation.randomStartMinPercent;
					component.randomStartMaxPercent = dynamicGroupVariation.randomStartMaxPercent;
					if (component.LowPassFilter != null && !component.LowPassFilter.enabled)
					{
						UnityEngine.Object.Destroy(component.LowPassFilter);
					}
					if (component.HighPassFilter != null && !component.HighPassFilter.enabled)
					{
						UnityEngine.Object.Destroy(component.HighPassFilter);
					}
					if (component.DistortionFilter != null && !component.DistortionFilter.enabled)
					{
						UnityEngine.Object.Destroy(component.DistortionFilter);
					}
					if (component.ChorusFilter != null && !component.ChorusFilter.enabled)
					{
						UnityEngine.Object.Destroy(component.ChorusFilter);
					}
					if (component.EchoFilter != null && !component.EchoFilter.enabled)
					{
						UnityEngine.Object.Destroy(component.EchoFilter);
					}
					if (component.ReverbFilter != null && !component.ReverbFilter.enabled)
					{
						UnityEngine.Object.Destroy(component.ReverbFilter);
					}
				}
			}
			MasterAudioGroup component3 = gameObject.GetComponent<MasterAudioGroup>();
			component3.retriggerPercentage = aGroup.retriggerPercentage;
			float? groupVolume = PersistentAudioSettings.GetGroupVolume(aGroup.name);
			if (groupVolume != null)
			{
				component3.groupMasterVolume = groupVolume.Value;
			}
			else
			{
				component3.groupMasterVolume = aGroup.groupMasterVolume;
			}
			component3.limitMode = aGroup.limitMode;
			component3.limitPerXFrames = aGroup.limitPerXFrames;
			component3.minimumTimeBetween = aGroup.minimumTimeBetween;
			component3.limitPolyphony = aGroup.limitPolyphony;
			component3.voiceLimitCount = aGroup.voiceLimitCount;
			component3.curVariationSequence = aGroup.curVariationSequence;
			component3.useInactivePeriodPoolRefill = aGroup.useInactivePeriodPoolRefill;
			component3.inactivePeriodSeconds = aGroup.inactivePeriodSeconds;
			component3.curVariationMode = aGroup.curVariationMode;
			component3.useDialogFadeOut = aGroup.useDialogFadeOut;
			component3.dialogFadeOutTime = aGroup.dialogFadeOutTime;
			component3.chainLoopDelayMin = aGroup.chainLoopDelayMin;
			component3.chainLoopDelayMax = aGroup.chainLoopDelayMax;
			component3.chainLoopMode = aGroup.chainLoopMode;
			component3.chainLoopNumLoops = aGroup.chainLoopNumLoops;
			component3.childGroupMode = aGroup.childGroupMode;
			component3.childSoundGroups = aGroup.childSoundGroups;
			component3.soundPlayedEventActive = aGroup.soundPlayedEventActive;
			component3.soundPlayedCustomEvent = aGroup.soundPlayedCustomEvent;
			component3.targetDespawnedBehavior = aGroup.targetDespawnedBehavior;
			component3.despawnFadeTime = aGroup.despawnFadeTime;
			component3.resourceClipsAllLoadAsync = aGroup.resourceClipsAllLoadAsync;
			component3.logSound = aGroup.logSound;
			component3.alwaysHighestPriority = aGroup.alwaysHighestPriority;
			component3.spatialBlendType = aGroup.spatialBlendType;
			component3.spatialBlend = aGroup.spatialBlend;
			List<MasterAudio.AudioInfo> list = new List<MasterAudio.AudioInfo>();
			List<int> list2 = new List<int>();
			for (int k = 0; k < gameObject.transform.childCount; k++)
			{
				list2.Add(k);
				Transform child = gameObject.transform.GetChild(k);
				AudioSource component4 = child.GetComponent<AudioSource>();
				SoundGroupVariation component = child.GetComponent<SoundGroupVariation>();
				list.Add(new MasterAudio.AudioInfo(component, component4, component4.volume));
				if (component.VariationUpdater != null)
				{
					component.DisableUpdater();
				}
			}
			MasterAudio.AudioSourcesBySoundType.Add(name, new MasterAudio.AudioGroupInfo(list, component3));
			if (component3.curVariationSequence == MasterAudioGroup.VariationSequence.Randomized)
			{
				ArrayListUtil.SortIntArray(ref list2);
			}
			MasterAudio._randomizer.Add(name, list2);
			MasterAudio._randomizerLeftovers.Add(name, new List<int>(list2.Count));
			MasterAudio._randomizerLeftovers[name].AddRange(list2);
			MasterAudio._clipsPlayedBySoundTypeOldestFirst.Add(name, new List<int>(list2.Count));
			if (string.IsNullOrEmpty(aGroup.busName))
			{
				return transform;
			}
			component3.busIndex = MasterAudio.GetBusIndex(aGroup.busName, true);
			if (component3.BusForGroup != null && component3.BusForGroup.isMuted)
			{
				MasterAudio.MuteGroup(component3.name);
			}
			return transform;
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x0003E5EC File Offset: 0x0003C7EC
		public static float GetGroupVolume(string sType)
		{
			MasterAudioGroup masterAudioGroup = MasterAudio.GrabGroup(sType, true);
			if (masterAudioGroup == null)
			{
				return 0f;
			}
			return masterAudioGroup.groupMasterVolume;
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x0003E61C File Offset: 0x0003C81C
		public static void SetGroupVolume(string sType, float volumeLevel)
		{
			MasterAudioGroup masterAudioGroup = MasterAudio.GrabGroup(sType, Application.isPlaying);
			if (masterAudioGroup == null || MasterAudio.AppIsShuttingDown)
			{
				return;
			}
			masterAudioGroup.groupMasterVolume = volumeLevel;
			MasterAudio.AudioGroupInfo audioGroupInfo = MasterAudio.AudioSourcesBySoundType[sType];
			float busVolume = MasterAudio.GetBusVolume(masterAudioGroup);
			for (int i = 0; i < audioGroupInfo.Sources.Count; i++)
			{
				MasterAudio.AudioInfo audioInfo = audioGroupInfo.Sources[i];
				AudioSource source = audioInfo.Source;
				if (!(source == null))
				{
					float volume;
					if (audioInfo.Variation.randomVolumeMode == SoundGroupVariation.RandomVolumeMode.AddToClipVolume)
					{
						volume = audioInfo.OriginalVolume * audioInfo.LastPercentageVolume * masterAudioGroup.groupMasterVolume * busVolume * MasterAudio.Instance._masterAudioVolume + audioInfo.LastRandomVolume;
					}
					else
					{
						volume = audioInfo.OriginalVolume * audioInfo.LastPercentageVolume * masterAudioGroup.groupMasterVolume * busVolume * MasterAudio.Instance._masterAudioVolume;
					}
					source.volume = volume;
				}
			}
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x0003E71C File Offset: 0x0003C91C
		public static void MuteGroup(string sType)
		{
			MasterAudioGroup masterAudioGroup = MasterAudio.GrabGroup(sType, true);
			if (masterAudioGroup == null)
			{
				return;
			}
			MasterAudio.SoloedGroups.Remove(masterAudioGroup);
			masterAudioGroup.isSoloed = false;
			MasterAudio.SetGroupMuteStatus(masterAudioGroup, sType, true);
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x0003E75C File Offset: 0x0003C95C
		public static void UnmuteGroup(string sType)
		{
			MasterAudioGroup masterAudioGroup = MasterAudio.GrabGroup(sType, true);
			if (masterAudioGroup == null)
			{
				return;
			}
			MasterAudio.SetGroupMuteStatus(masterAudioGroup, sType, false);
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x0003E788 File Offset: 0x0003C988
		private static void SetGroupMuteStatus(MasterAudioGroup aGroup, string sType, bool isMute)
		{
			aGroup.isMuted = isMute;
			MasterAudio.AudioGroupInfo audioGroupInfo = MasterAudio.AudioSourcesBySoundType[sType];
			for (int i = 0; i < audioGroupInfo.Sources.Count; i++)
			{
				MasterAudio.AudioInfo audioInfo = audioGroupInfo.Sources[i];
				AudioSource source = audioInfo.Source;
				source.mute = isMute;
			}
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x0003E7E0 File Offset: 0x0003C9E0
		public static void SoloGroup(string sType)
		{
			MasterAudioGroup masterAudioGroup = MasterAudio.GrabGroup(sType, true);
			if (masterAudioGroup == null)
			{
				return;
			}
			masterAudioGroup.isMuted = false;
			masterAudioGroup.isSoloed = true;
			MasterAudio.SoloedGroups.Add(masterAudioGroup);
			MasterAudio.SetGroupMuteStatus(masterAudioGroup, sType, false);
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x0003E824 File Offset: 0x0003CA24
		public static void UnsoloGroup(string sType)
		{
			MasterAudioGroup masterAudioGroup = MasterAudio.GrabGroup(sType, true);
			if (masterAudioGroup == null)
			{
				return;
			}
			masterAudioGroup.isSoloed = false;
			MasterAudio.SoloedGroups.Remove(masterAudioGroup);
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x0003E85C File Offset: 0x0003CA5C
		public static MasterAudioGroup GrabGroup(string sType, bool logIfMissing = true)
		{
			if (!MasterAudio.AudioSourcesBySoundType.ContainsKey(sType))
			{
				if (logIfMissing)
				{
					Debug.LogError("Could not grab Sound Group '" + sType + "' because it does not exist in this scene.");
				}
				return null;
			}
			MasterAudio.AudioGroupInfo audioGroupInfo = MasterAudio.AudioSourcesBySoundType[sType];
			return audioGroupInfo.Group;
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x0003E8AC File Offset: 0x0003CAAC
		public static Transform FindGroupTransform(string sType)
		{
			Transform transform = MasterAudio.Instance.Trans.FindChild(sType);
			if (transform != null)
			{
				return transform;
			}
			DynamicSoundGroupCreator[] array = UnityEngine.Object.FindObjectsOfType<DynamicSoundGroupCreator>();
			for (int i = 0; i < array.Count<DynamicSoundGroupCreator>(); i++)
			{
				DynamicSoundGroupCreator dynamicSoundGroupCreator = array[i];
				transform = dynamicSoundGroupCreator.transform.FindChild(sType);
				if (transform != null)
				{
					return transform;
				}
			}
			return null;
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x0003E918 File Offset: 0x0003CB18
		public static List<MasterAudio.AudioInfo> GetAllVariationsOfGroup(string sType, bool logIfMissing = true)
		{
			if (!MasterAudio.AudioSourcesBySoundType.ContainsKey(sType))
			{
				if (logIfMissing)
				{
					Debug.LogError("Could not grab Sound Group '" + sType + "' because it does not exist in this scene.");
				}
				return null;
			}
			MasterAudio.AudioGroupInfo audioGroupInfo = MasterAudio.AudioSourcesBySoundType[sType];
			return audioGroupInfo.Sources;
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x0003E964 File Offset: 0x0003CB64
		public static MasterAudio.AudioGroupInfo GetGroupInfo(string sType)
		{
			if (!MasterAudio.AudioSourcesBySoundType.ContainsKey(sType))
			{
				return null;
			}
			return MasterAudio.AudioSourcesBySoundType[sType];
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x0003E990 File Offset: 0x0003CB90
		public void SetSpatialBlendForMixer()
		{
			foreach (string groupSpatialBlend in MasterAudio.AudioSourcesBySoundType.Keys)
			{
				MasterAudio.SetGroupSpatialBlend(groupSpatialBlend);
			}
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x0003E9FC File Offset: 0x0003CBFC
		public static void PauseMixer()
		{
			foreach (string key in MasterAudio.AudioSourcesBySoundType.Keys)
			{
				MasterAudio.PauseSoundGroup(MasterAudio.AudioSourcesBySoundType[key].Group.GameObjectName);
			}
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x0003EA7C File Offset: 0x0003CC7C
		public static void UnpauseMixer()
		{
			foreach (string key in MasterAudio.AudioSourcesBySoundType.Keys)
			{
				MasterAudio.UnpauseSoundGroup(MasterAudio.AudioSourcesBySoundType[key].Group.GameObjectName);
			}
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x0003EAFC File Offset: 0x0003CCFC
		public static void StopMixer()
		{
			foreach (string key in MasterAudio.AudioSourcesBySoundType.Keys)
			{
				MasterAudio.StopAllOfSound(MasterAudio.AudioSourcesBySoundType[key].Group.GameObjectName);
			}
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x0003EB7C File Offset: 0x0003CD7C
		public static void UnsubscribeFromAllVariations()
		{
			foreach (string key in MasterAudio.AudioSourcesBySoundType.Keys)
			{
				List<MasterAudio.AudioInfo> sources = MasterAudio.AudioSourcesBySoundType[key].Sources;
				for (int i = 0; i < sources.Count; i++)
				{
					sources[i].Variation.ClearSubscribers();
				}
			}
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x0003EC18 File Offset: 0x0003CE18
		public static void StopEverything()
		{
			MasterAudio.StopMixer();
			MasterAudio.StopAllPlaylists();
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x0003EC24 File Offset: 0x0003CE24
		public static void PauseEverything()
		{
			MasterAudio.PauseMixer();
			MasterAudio.PauseAllPlaylists();
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x0003EC30 File Offset: 0x0003CE30
		public static void UnpauseEverything()
		{
			MasterAudio.UnpauseMixer();
			MasterAudio.ResumeAllPlaylists();
		}

		// Token: 0x0600120E RID: 4622 RVA: 0x0003EC3C File Offset: 0x0003CE3C
		public static void MuteEverything()
		{
			MasterAudio.MixerMuted = true;
			MasterAudio.MuteAllPlaylists();
		}

		// Token: 0x0600120F RID: 4623 RVA: 0x0003EC4C File Offset: 0x0003CE4C
		public static void UnmuteEverything()
		{
			MasterAudio.MixerMuted = false;
			MasterAudio.UnmuteAllPlaylists();
		}

		// Token: 0x06001210 RID: 4624 RVA: 0x0003EC5C File Offset: 0x0003CE5C
		private static int GetBusIndex(string busName, bool alertMissing)
		{
			for (int i = 0; i < MasterAudio.GroupBuses.Count; i++)
			{
				if (MasterAudio.GroupBuses[i].busName == busName)
				{
					return i + 2;
				}
			}
			if (alertMissing)
			{
				MasterAudio.LogWarning("Could not find bus '" + busName + "'.");
			}
			return -1;
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x0003ECC0 File Offset: 0x0003CEC0
		private static GroupBus GetBusByIndex(int busIndex)
		{
			if (busIndex < 2)
			{
				return null;
			}
			return MasterAudio.GroupBuses[busIndex - 2];
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x0003ECD8 File Offset: 0x0003CED8
		public static void ChangeBusPitch(string busName, float pitch)
		{
			int busIndex = MasterAudio.GetBusIndex(busName, true);
			if (busIndex < 0)
			{
				return;
			}
			foreach (KeyValuePair<string, MasterAudio.AudioGroupInfo> keyValuePair in MasterAudio.AudioSourcesBySoundType)
			{
				MasterAudio.AudioGroupInfo value = keyValuePair.Value;
				MasterAudioGroup group = value.Group;
				if (group.busIndex == busIndex)
				{
					MasterAudio.ChangeVariationPitch(group.GameObjectName, true, string.Empty, pitch);
				}
			}
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x0003ED4C File Offset: 0x0003CF4C
		public static void MuteBus(string busName)
		{
			int busIndex = MasterAudio.GetBusIndex(busName, true);
			if (busIndex < 0)
			{
				return;
			}
			GroupBus groupBus = MasterAudio.GrabBusByName(busName);
			groupBus.isMuted = true;
			if (groupBus.isSoloed)
			{
				MasterAudio.UnsoloBus(busName);
			}
			foreach (KeyValuePair<string, MasterAudio.AudioGroupInfo> keyValuePair in MasterAudio.AudioSourcesBySoundType)
			{
				MasterAudio.AudioGroupInfo value = keyValuePair.Value;
				MasterAudioGroup group = value.Group;
				if (group.busIndex == busIndex)
				{
					MasterAudio.MuteGroup(group.GameObjectName);
				}
			}
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x0003EDDC File Offset: 0x0003CFDC
		public static void UnmuteBus(string busName)
		{
			int busIndex = MasterAudio.GetBusIndex(busName, true);
			if (busIndex < 0)
			{
				return;
			}
			GroupBus groupBus = MasterAudio.GrabBusByName(busName);
			groupBus.isMuted = false;
			foreach (KeyValuePair<string, MasterAudio.AudioGroupInfo> keyValuePair in MasterAudio.AudioSourcesBySoundType)
			{
				MasterAudio.AudioGroupInfo value = keyValuePair.Value;
				MasterAudioGroup group = value.Group;
				if (group.busIndex == busIndex)
				{
					MasterAudio.UnmuteGroup(group.GameObjectName);
				}
			}
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x0003EE5C File Offset: 0x0003D05C
		public static void ToggleMuteBus(string busName)
		{
			int busIndex = MasterAudio.GetBusIndex(busName, true);
			if (busIndex < 0)
			{
				return;
			}
			GroupBus groupBus = MasterAudio.GrabBusByName(busName);
			if (groupBus.isMuted)
			{
				MasterAudio.UnmuteBus(busName);
			}
			else
			{
				MasterAudio.MuteBus(busName);
			}
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x0003EE9C File Offset: 0x0003D09C
		public static void PauseBus(string busName)
		{
			int busIndex = MasterAudio.GetBusIndex(busName, true);
			if (busIndex < 0)
			{
				return;
			}
			foreach (KeyValuePair<string, MasterAudio.AudioGroupInfo> keyValuePair in MasterAudio.AudioSourcesBySoundType)
			{
				MasterAudio.AudioGroupInfo value = keyValuePair.Value;
				MasterAudioGroup group = value.Group;
				if (group.busIndex == busIndex)
				{
					MasterAudio.PauseSoundGroup(group.GameObjectName);
				}
			}
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x0003EF0C File Offset: 0x0003D10C
		public static void SoloBus(string busName)
		{
			int busIndex = MasterAudio.GetBusIndex(busName, true);
			if (busIndex < 0)
			{
				return;
			}
			GroupBus groupBus = MasterAudio.GrabBusByName(busName);
			groupBus.isSoloed = true;
			if (groupBus.isMuted)
			{
				MasterAudio.UnmuteBus(busName);
			}
			foreach (KeyValuePair<string, MasterAudio.AudioGroupInfo> keyValuePair in MasterAudio.AudioSourcesBySoundType)
			{
				MasterAudio.AudioGroupInfo value = keyValuePair.Value;
				MasterAudioGroup group = value.Group;
				if (group.busIndex == busIndex)
				{
					MasterAudio.SoloGroup(group.GameObjectName);
				}
			}
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x0003EF9C File Offset: 0x0003D19C
		public static void UnsoloBus(string busName)
		{
			int busIndex = MasterAudio.GetBusIndex(busName, true);
			if (busIndex < 0)
			{
				return;
			}
			GroupBus groupBus = MasterAudio.GrabBusByName(busName);
			groupBus.isSoloed = false;
			foreach (KeyValuePair<string, MasterAudio.AudioGroupInfo> keyValuePair in MasterAudio.AudioSourcesBySoundType)
			{
				MasterAudio.AudioGroupInfo value = keyValuePair.Value;
				MasterAudioGroup group = value.Group;
				if (group.busIndex == busIndex)
				{
					MasterAudio.UnsoloGroup(group.GameObjectName);
				}
			}
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x0003F01C File Offset: 0x0003D21C
		public void RouteBusToUnityMixerGroup(string busName, AudioMixerGroup mixerGroup)
		{
			int busIndex = MasterAudio.GetBusIndex(busName, true);
			if (busIndex < 0)
			{
				return;
			}
			foreach (KeyValuePair<string, MasterAudio.AudioGroupInfo> keyValuePair in MasterAudio.AudioSourcesBySoundType)
			{
				MasterAudio.AudioGroupInfo value = keyValuePair.Value;
				MasterAudioGroup group = value.Group;
				if (group.busIndex == busIndex)
				{
					this.RouteGroupToUnityMixerGroup(group.name, mixerGroup);
				}
			}
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x0003F08C File Offset: 0x0003D28C
		private static void StopOldestSoundOnBus(GroupBus bus)
		{
			int busIndex = MasterAudio.GetBusIndex(bus.busName, true);
			if (busIndex < 0)
			{
				return;
			}
			Dictionary<string, MasterAudio.AudioGroupInfo>.Enumerator enumerator = MasterAudio.AudioSourcesBySoundType.GetEnumerator();
			SoundGroupVariation soundGroupVariation = null;
			float num = -1f;
			while (enumerator.MoveNext())
			{
				KeyValuePair<string, MasterAudio.AudioGroupInfo> keyValuePair = enumerator.Current;
				MasterAudio.AudioGroupInfo value = keyValuePair.Value;
				MasterAudioGroup group = value.Group;
				if (group.busIndex == busIndex)
				{
					if (group.ActiveVoices != 0)
					{
						for (int i = 0; i < value.Sources.Count; i++)
						{
							SoundGroupVariation variation = value.Sources[i].Variation;
							if (variation.PlaySoundParm.IsPlaying)
							{
								if (soundGroupVariation == null)
								{
									soundGroupVariation = variation;
									num = variation.LastTimePlayed;
								}
								else if (variation.LastTimePlayed < num)
								{
									soundGroupVariation = variation;
									num = variation.LastTimePlayed;
								}
							}
						}
					}
				}
			}
			if (soundGroupVariation != null)
			{
				soundGroupVariation.Stop(false);
			}
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x0003F1A8 File Offset: 0x0003D3A8
		public static void StopBus(string busName)
		{
			int busIndex = MasterAudio.GetBusIndex(busName, true);
			if (busIndex < 0)
			{
				return;
			}
			foreach (KeyValuePair<string, MasterAudio.AudioGroupInfo> keyValuePair in MasterAudio.AudioSourcesBySoundType)
			{
				MasterAudio.AudioGroupInfo value = keyValuePair.Value;
				MasterAudioGroup group = value.Group;
				if (group.busIndex == busIndex)
				{
					MasterAudio.StopAllOfSound(group.GameObjectName);
				}
			}
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x0003F218 File Offset: 0x0003D418
		public static void UnpauseBus(string busName)
		{
			int busIndex = MasterAudio.GetBusIndex(busName, true);
			if (busIndex < 0)
			{
				return;
			}
			foreach (KeyValuePair<string, MasterAudio.AudioGroupInfo> keyValuePair in MasterAudio.AudioSourcesBySoundType)
			{
				MasterAudio.AudioGroupInfo value = keyValuePair.Value;
				MasterAudioGroup group = value.Group;
				if (group.busIndex == busIndex)
				{
					MasterAudio.UnpauseSoundGroup(group.GameObjectName);
				}
			}
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x0003F288 File Offset: 0x0003D488
		public static bool CreateBus(string busName, bool errorOnExisting = true)
		{
			List<GroupBus> list = MasterAudio.GroupBuses.FindAll((GroupBus obj) => obj.busName == busName);
			if (list.Count > 0)
			{
				if (errorOnExisting)
				{
					MasterAudio.LogError("You already have a bus named '" + busName + "'. Not creating a second one.");
				}
				return false;
			}
			GroupBus item = new GroupBus
			{
				busName = busName
			};
			float? busVolume = PersistentAudioSettings.GetBusVolume(busName);
			MasterAudio.GroupBuses.Add(item);
			if (busVolume != null)
			{
				MasterAudio.SetBusVolumeByName(busName, busVolume.Value);
			}
			return true;
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x0003F334 File Offset: 0x0003D534
		public static void DeleteBusByName(string busName)
		{
			int busIndex = MasterAudio.GetBusIndex(busName, false);
			if (busIndex > 0)
			{
				MasterAudio.DeleteBus(busIndex);
			}
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x0003F358 File Offset: 0x0003D558
		public static void DeleteBus(int busIndex)
		{
			MasterAudio.GroupBuses.RemoveAt(busIndex - 2);
			foreach (KeyValuePair<string, MasterAudio.AudioGroupInfo> keyValuePair in MasterAudio.AudioSourcesBySoundType)
			{
				MasterAudioGroup group = keyValuePair.Value.Group;
				if (group.busIndex != -1)
				{
					if (group.busIndex == busIndex)
					{
						group.busIndex = -1;
						MasterAudio.Instance.RouteGroupToUnityMixerGroup(group.name, null);
					}
					else if (group.busIndex > busIndex)
					{
						group.busIndex--;
					}
				}
			}
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x0003F3F8 File Offset: 0x0003D5F8
		public static float GetBusVolume(MasterAudioGroup maGroup)
		{
			float result = 1f;
			if (maGroup.busIndex >= 2)
			{
				result = MasterAudio.GroupBuses[maGroup.busIndex - 2].volume;
			}
			return result;
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x0003F430 File Offset: 0x0003D630
		public static void FadeBusToVolume(string busName, float newVolume, float fadeTime, Action completionCallback = null)
		{
			if (newVolume < 0f || newVolume > 1f)
			{
				Debug.LogError("Illegal volume passed to FadeBusToVolume: '" + newVolume + "'. Legal volumes are between 0 and 1");
				return;
			}
			if (fadeTime <= 0.1f)
			{
				MasterAudio.SetBusVolumeByName(busName, newVolume);
				if (completionCallback != null)
				{
					completionCallback();
				}
				return;
			}
			GroupBus groupBus = MasterAudio.GrabBusByName(busName);
			if (groupBus == null)
			{
				Debug.Log("Could not find bus '" + busName + "' to fade it.");
				return;
			}
			if (newVolume < 0f || newVolume > 1f)
			{
				Debug.Log("Cannot fade bus '" + busName + "'. Invalid volume specified. Volume should be between 0 and 1.");
				return;
			}
			BusFadeInfo busFadeInfo = MasterAudio.BusFades.Find((BusFadeInfo obj) => obj.NameOfBus == busName);
			if (busFadeInfo != null)
			{
				busFadeInfo.IsActive = false;
			}
			float volumeStep = (newVolume - groupBus.volume) / (fadeTime / AudioUtil.FrameTime());
			BusFadeInfo busFadeInfo2 = new BusFadeInfo
			{
				NameOfBus = busName,
				ActingBus = groupBus,
				VolumeStep = volumeStep,
				TargetVolume = newVolume
			};
			if (completionCallback != null)
			{
				busFadeInfo2.completionAction = completionCallback;
			}
			MasterAudio.BusFades.Add(busFadeInfo2);
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x0003F584 File Offset: 0x0003D784
		public static void SetBusVolumeByName(string busName, float newVolume)
		{
			GroupBus groupBus = MasterAudio.GrabBusByName(busName);
			if (groupBus == null)
			{
				Debug.LogError("bus '" + busName + "' not found!");
				return;
			}
			MasterAudio.SetBusVolume(groupBus, newVolume);
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x0003F5BC File Offset: 0x0003D7BC
		private static void SetBusVolume(GroupBus bus, float newVolume)
		{
			bus.volume = newVolume;
			foreach (string key in MasterAudio.AudioSourcesBySoundType.Keys)
			{
				MasterAudio.AudioGroupInfo audioGroupInfo = MasterAudio.AudioSourcesBySoundType[key];
				GroupBus busByIndex = MasterAudio.GetBusByIndex(audioGroupInfo.Group.busIndex);
				if (busByIndex != null && !(busByIndex.busName != bus.busName))
				{
					for (int i = 0; i < audioGroupInfo.Sources.Count; i++)
					{
						MasterAudio.AudioInfo audioInfo = audioGroupInfo.Sources[i];
						AudioSource source = audioInfo.Source;
						if (source.isPlaying)
						{
							float num = audioGroupInfo.Group.groupMasterVolume * bus.volume * MasterAudio.Instance._masterAudioVolume;
							float volume = audioInfo.OriginalVolume * audioInfo.LastPercentageVolume * num + audioInfo.LastRandomVolume;
							source.volume = volume;
							SoundGroupVariation component = source.GetComponent<SoundGroupVariation>();
							component.SetGroupVolume = num;
						}
					}
				}
			}
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x0003F700 File Offset: 0x0003D900
		public static GroupBus GrabBusByName(string busName)
		{
			for (int i = 0; i < MasterAudio.GroupBuses.Count; i++)
			{
				GroupBus groupBus = MasterAudio.GroupBuses[i];
				if (groupBus.busName == busName)
				{
					return groupBus;
				}
			}
			return null;
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x0003F748 File Offset: 0x0003D948
		public static void AddSoundGroupToDuckList(string sType, float riseVolumeStart)
		{
			MasterAudio instance = MasterAudio.Instance;
			if (instance.duckingBySoundType.ContainsKey(sType))
			{
				return;
			}
			instance.duckingBySoundType.Add(sType, new DuckGroupInfo
			{
				soundType = sType,
				riseVolStart = riseVolumeStart
			});
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x0003F790 File Offset: 0x0003D990
		public static void RemoveSoundGroupFromDuckList(string sType)
		{
			MasterAudio instance = MasterAudio.Instance;
			if (!instance.duckingBySoundType.ContainsKey(sType))
			{
				return;
			}
			instance.duckingBySoundType.Remove(sType);
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x0003F7C4 File Offset: 0x0003D9C4
		public static MasterAudio.Playlist GrabPlaylist(string playlistName, bool logErrorIfNotFound = true)
		{
			if (playlistName == "[None]")
			{
				return null;
			}
			for (int i = 0; i < MasterAudio.MusicPlaylists.Count; i++)
			{
				MasterAudio.Playlist playlist = MasterAudio.MusicPlaylists[i];
				if (playlist.playlistName == playlistName)
				{
					return playlist;
				}
			}
			if (logErrorIfNotFound)
			{
				Debug.LogError("Could not find Playlist '" + playlistName + "'.");
			}
			return null;
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x0003F83C File Offset: 0x0003DA3C
		public static void ChangePlaylistPitch(string playlistName, float pitch, string songName = null)
		{
			MasterAudio.Playlist playlist = MasterAudio.GrabPlaylist(playlistName, true);
			if (playlist == null)
			{
				return;
			}
			for (int i = 0; i < playlist.MusicSettings.Count; i++)
			{
				MusicSetting musicSetting = playlist.MusicSettings[i];
				if (string.IsNullOrEmpty(songName) || !(musicSetting.alias != songName) || !(musicSetting.songName != songName))
				{
					musicSetting.pitch = pitch;
				}
			}
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x0003F8BC File Offset: 0x0003DABC
		public static void MutePlaylist()
		{
			MasterAudio.MutePlaylist("~only~");
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x0003F8C8 File Offset: 0x0003DAC8
		public static void MutePlaylist(string playlistControllerName)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			List<PlaylistController> list = new List<PlaylistController>();
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "PausePlaylist"))
				{
					return;
				}
				list.Add(instances[0]);
			}
			else
			{
				PlaylistController playlistController = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController != null)
				{
					list.Add(playlistController);
				}
			}
			MasterAudio.MutePlaylists(list);
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x0003F938 File Offset: 0x0003DB38
		public static void MuteAllPlaylists()
		{
			MasterAudio.MutePlaylists(PlaylistController.Instances);
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x0003F944 File Offset: 0x0003DB44
		private static void MutePlaylists(List<PlaylistController> playlists)
		{
			if (playlists.Count == PlaylistController.Instances.Count)
			{
				MasterAudio.PlaylistsMuted = true;
			}
			for (int i = 0; i < playlists.Count; i++)
			{
				PlaylistController playlistController = playlists[i];
				playlistController.MutePlaylist();
			}
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x0003F994 File Offset: 0x0003DB94
		public static void UnmutePlaylist()
		{
			MasterAudio.UnmutePlaylist("~only~");
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x0003F9A0 File Offset: 0x0003DBA0
		public static void UnmutePlaylist(string playlistControllerName)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			List<PlaylistController> list = new List<PlaylistController>();
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "PausePlaylist"))
				{
					return;
				}
				list.Add(instances[0]);
			}
			else
			{
				PlaylistController playlistController = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController != null)
				{
					list.Add(playlistController);
				}
			}
			MasterAudio.UnmutePlaylists(list);
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x0003FA10 File Offset: 0x0003DC10
		public static void UnmuteAllPlaylists()
		{
			MasterAudio.UnmutePlaylists(PlaylistController.Instances);
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x0003FA1C File Offset: 0x0003DC1C
		private static void UnmutePlaylists(List<PlaylistController> playlists)
		{
			if (playlists.Count == PlaylistController.Instances.Count)
			{
				MasterAudio.PlaylistsMuted = false;
			}
			for (int i = 0; i < playlists.Count; i++)
			{
				PlaylistController playlistController = playlists[i];
				playlistController.UnmutePlaylist();
			}
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x0003FA6C File Offset: 0x0003DC6C
		public static void ToggleMutePlaylist()
		{
			MasterAudio.ToggleMutePlaylist("~only~");
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x0003FA78 File Offset: 0x0003DC78
		public static void ToggleMutePlaylist(string playlistControllerName)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			List<PlaylistController> list = new List<PlaylistController>();
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "PausePlaylist"))
				{
					return;
				}
				list.Add(instances[0]);
			}
			else
			{
				PlaylistController playlistController = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController != null)
				{
					list.Add(playlistController);
				}
			}
			MasterAudio.ToggleMutePlaylists(list);
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x0003FAE8 File Offset: 0x0003DCE8
		public static void ToggleMuteAllPlaylists()
		{
			MasterAudio.ToggleMutePlaylists(PlaylistController.Instances);
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x0003FAF4 File Offset: 0x0003DCF4
		private static void ToggleMutePlaylists(List<PlaylistController> playlists)
		{
			for (int i = 0; i < playlists.Count; i++)
			{
				PlaylistController playlistController = playlists[i];
				playlistController.ToggleMutePlaylist();
			}
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x0003FB28 File Offset: 0x0003DD28
		public static void PausePlaylist()
		{
			MasterAudio.PausePlaylist("~only~");
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x0003FB34 File Offset: 0x0003DD34
		public static void PausePlaylist(string playlistControllerName)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			List<PlaylistController> list = new List<PlaylistController>();
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "PausePlaylist"))
				{
					return;
				}
				list.Add(instances[0]);
			}
			else
			{
				PlaylistController playlistController = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController != null)
				{
					list.Add(playlistController);
				}
			}
			MasterAudio.PausePlaylists(list);
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x0003FBA4 File Offset: 0x0003DDA4
		public static void PauseAllPlaylists()
		{
			MasterAudio.PausePlaylists(PlaylistController.Instances);
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x0003FBB0 File Offset: 0x0003DDB0
		private static void PausePlaylists(List<PlaylistController> playlists)
		{
			for (int i = 0; i < playlists.Count; i++)
			{
				PlaylistController playlistController = playlists[i];
				playlistController.PausePlaylist();
			}
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x0003FBE4 File Offset: 0x0003DDE4
		public static void ResumePlaylist()
		{
			MasterAudio.ResumePlaylist("~only~");
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x0003FBF0 File Offset: 0x0003DDF0
		public static void ResumePlaylist(string playlistControllerName)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			List<PlaylistController> list = new List<PlaylistController>();
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "ResumePlaylist"))
				{
					return;
				}
				list.Add(instances[0]);
			}
			else
			{
				PlaylistController playlistController = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController != null)
				{
					list.Add(playlistController);
				}
			}
			MasterAudio.ResumePlaylists(list);
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x0003FC60 File Offset: 0x0003DE60
		public static void ResumeAllPlaylists()
		{
			MasterAudio.ResumePlaylists(PlaylistController.Instances);
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x0003FC6C File Offset: 0x0003DE6C
		private static void ResumePlaylists(List<PlaylistController> controllers)
		{
			for (int i = 0; i < controllers.Count; i++)
			{
				PlaylistController playlistController = controllers[i];
				playlistController.ResumePlaylist();
			}
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x0003FCA0 File Offset: 0x0003DEA0
		public static void StopPlaylist()
		{
			MasterAudio.StopPlaylist("~only~");
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x0003FCAC File Offset: 0x0003DEAC
		public static void StopPlaylist(string playlistControllerName)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			List<PlaylistController> list = new List<PlaylistController>();
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "StopPlaylist"))
				{
					return;
				}
				list.Add(instances[0]);
			}
			else
			{
				PlaylistController playlistController = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController != null)
				{
					list.Add(playlistController);
				}
			}
			MasterAudio.StopPlaylists(list);
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x0003FD1C File Offset: 0x0003DF1C
		public static void StopAllPlaylists()
		{
			MasterAudio.StopPlaylists(PlaylistController.Instances);
		}

		// Token: 0x06001240 RID: 4672 RVA: 0x0003FD28 File Offset: 0x0003DF28
		private static void StopPlaylists(List<PlaylistController> playlists)
		{
			for (int i = 0; i < playlists.Count; i++)
			{
				PlaylistController playlistController = playlists[i];
				playlistController.StopPlaylist(false);
			}
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x0003FD5C File Offset: 0x0003DF5C
		public static void TriggerNextPlaylistClip()
		{
			MasterAudio.TriggerNextPlaylistClip("~only~");
		}

		// Token: 0x06001242 RID: 4674 RVA: 0x0003FD68 File Offset: 0x0003DF68
		public static void TriggerNextPlaylistClip(string playlistControllerName)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			List<PlaylistController> list = new List<PlaylistController>();
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "TriggerNextPlaylistClip"))
				{
					return;
				}
				list.Add(instances[0]);
			}
			else
			{
				PlaylistController playlistController = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController != null)
				{
					list.Add(playlistController);
				}
			}
			MasterAudio.NextPlaylistClips(list);
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x0003FDD8 File Offset: 0x0003DFD8
		public static void TriggerNextClipAllPlaylists()
		{
			MasterAudio.NextPlaylistClips(PlaylistController.Instances);
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x0003FDE4 File Offset: 0x0003DFE4
		private static void NextPlaylistClips(List<PlaylistController> playlists)
		{
			for (int i = 0; i < playlists.Count; i++)
			{
				PlaylistController playlistController = playlists[i];
				playlistController.PlayNextSong();
			}
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x0003FE18 File Offset: 0x0003E018
		public static void TriggerRandomPlaylistClip()
		{
			MasterAudio.TriggerRandomPlaylistClip("~only~");
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x0003FE24 File Offset: 0x0003E024
		public static void TriggerRandomPlaylistClip(string playlistControllerName)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			List<PlaylistController> list = new List<PlaylistController>();
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "TriggerRandomPlaylistClip"))
				{
					return;
				}
				list.Add(instances[0]);
			}
			else
			{
				PlaylistController playlistController = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController != null)
				{
					list.Add(playlistController);
				}
			}
			MasterAudio.RandomPlaylistClips(list);
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x0003FE94 File Offset: 0x0003E094
		public static void TriggerRandomClipAllPlaylists()
		{
			MasterAudio.RandomPlaylistClips(PlaylistController.Instances);
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x0003FEA0 File Offset: 0x0003E0A0
		private static void RandomPlaylistClips(List<PlaylistController> playlists)
		{
			for (int i = 0; i < playlists.Count; i++)
			{
				PlaylistController playlistController = playlists[i];
				playlistController.PlayRandomSong();
			}
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x0003FED4 File Offset: 0x0003E0D4
		public static void RestartPlaylist()
		{
			MasterAudio.RestartPlaylist("~only~");
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x0003FEE0 File Offset: 0x0003E0E0
		public static void RestartPlaylist(string playlistControllerName)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			PlaylistController playlistController;
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "RestartPlaylist"))
				{
					return;
				}
				playlistController = instances[0];
			}
			else
			{
				PlaylistController playlistController2 = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController2 == null)
				{
					return;
				}
				playlistController = playlistController2;
			}
			if (playlistController != null)
			{
				MasterAudio.RestartPlaylists(new List<PlaylistController>
				{
					playlistController
				});
			}
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x0003FF58 File Offset: 0x0003E158
		public static void RestartAllPlaylists()
		{
			MasterAudio.RestartPlaylists(PlaylistController.Instances);
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x0003FF64 File Offset: 0x0003E164
		private static void RestartPlaylists(List<PlaylistController> playlists)
		{
			for (int i = 0; i < playlists.Count; i++)
			{
				PlaylistController playlistController = playlists[i];
				playlistController.RestartPlaylist();
			}
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x0003FF98 File Offset: 0x0003E198
		public static void StartPlaylist(string playlistName)
		{
			MasterAudio.StartPlaylist("~only~", playlistName);
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x0003FFA8 File Offset: 0x0003E1A8
		public static void StartPlaylist(string playlistControllerName, string playlistName)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			List<PlaylistController> list = new List<PlaylistController>();
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "PausePlaylist"))
				{
					return;
				}
				list.Add(instances[0]);
			}
			else
			{
				PlaylistController playlistController = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController != null)
				{
					list.Add(playlistController);
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				list[i].StartPlaylist(playlistName);
			}
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x00040034 File Offset: 0x0003E234
		public static void StopLoopingAllCurrentSongs()
		{
			MasterAudio.StopLoopingCurrentSongs(PlaylistController.Instances);
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x00040040 File Offset: 0x0003E240
		public static void StopLoopingCurrentSong()
		{
			MasterAudio.StopLoopingCurrentSong("~only~");
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x0004004C File Offset: 0x0003E24C
		public static void StopLoopingCurrentSong(string playlistControllerName)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			PlaylistController playlistController;
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "StopLoopingCurrentSong"))
				{
					return;
				}
				playlistController = instances[0];
			}
			else
			{
				PlaylistController playlistController2 = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController2 == null)
				{
					return;
				}
				playlistController = playlistController2;
			}
			if (playlistController != null)
			{
				MasterAudio.StopLoopingCurrentSongs(new List<PlaylistController>
				{
					playlistController
				});
			}
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x000400C4 File Offset: 0x0003E2C4
		private static void StopLoopingCurrentSongs(List<PlaylistController> playlistControllers)
		{
			for (int i = 0; i < playlistControllers.Count; i++)
			{
				PlaylistController playlistController = playlistControllers[i];
				playlistController.StopLoopingCurrentSong();
			}
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x000400F8 File Offset: 0x0003E2F8
		public static void QueuePlaylistClip(string clipName)
		{
			MasterAudio.QueuePlaylistClip("~only~", clipName);
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x00040108 File Offset: 0x0003E308
		public static void QueuePlaylistClip(string playlistControllerName, string clipName)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			PlaylistController playlistController;
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "QueuePlaylistClip"))
				{
					return;
				}
				playlistController = instances[0];
			}
			else
			{
				PlaylistController playlistController2 = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController2 == null)
				{
					return;
				}
				playlistController = playlistController2;
			}
			if (playlistController != null)
			{
				playlistController.QueuePlaylistClip(clipName);
			}
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x00040174 File Offset: 0x0003E374
		public static bool TriggerPlaylistClip(string clipName)
		{
			return MasterAudio.TriggerPlaylistClip("~only~", clipName);
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x00040184 File Offset: 0x0003E384
		public static bool TriggerPlaylistClip(string playlistControllerName, string clipName)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			PlaylistController playlistController;
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "TriggerPlaylistClip"))
				{
					return false;
				}
				playlistController = instances[0];
			}
			else
			{
				PlaylistController playlistController2 = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController2 == null)
				{
					return false;
				}
				playlistController = playlistController2;
			}
			return !(playlistController == null) && playlistController.TriggerPlaylistClip(clipName);
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x000401F4 File Offset: 0x0003E3F4
		public static void ChangePlaylistByName(string playlistName, bool playFirstClip = true)
		{
			MasterAudio.ChangePlaylistByName("~only~", playlistName, playFirstClip);
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x00040204 File Offset: 0x0003E404
		public static void ChangePlaylistByName(string playlistControllerName, string playlistName, bool playFirstClip = true)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			PlaylistController playlistController;
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "ChangePlaylistByName"))
				{
					return;
				}
				playlistController = instances[0];
			}
			else
			{
				PlaylistController playlistController2 = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController2 == null)
				{
					return;
				}
				playlistController = playlistController2;
			}
			if (playlistController != null)
			{
				playlistController.ChangePlaylist(playlistName, playFirstClip);
			}
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x00040270 File Offset: 0x0003E470
		public static void FadePlaylistToVolume(float targetVolume, float fadeTime)
		{
			MasterAudio.FadePlaylistToVolume("~only~", targetVolume, fadeTime);
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x00040280 File Offset: 0x0003E480
		public static void FadePlaylistToVolume(string playlistControllerName, float targetVolume, float fadeTime)
		{
			List<PlaylistController> instances = PlaylistController.Instances;
			List<PlaylistController> list = new List<PlaylistController>();
			if (playlistControllerName == "~only~")
			{
				if (!MasterAudio.IsOkToCallOnlyPlaylistMethod(instances, "FadePlaylistToVolume"))
				{
					return;
				}
				list.Add(instances[0]);
			}
			else
			{
				PlaylistController playlistController = PlaylistController.InstanceByName(playlistControllerName, true);
				if (playlistController != null)
				{
					list.Add(playlistController);
				}
			}
			MasterAudio.FadePlaylists(list, targetVolume, fadeTime);
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x000402F0 File Offset: 0x0003E4F0
		public static void FadeAllPlaylistsToVolume(float targetVolume, float fadeTime)
		{
			MasterAudio.FadePlaylists(PlaylistController.Instances, targetVolume, fadeTime);
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00040300 File Offset: 0x0003E500
		private static void FadePlaylists(List<PlaylistController> playlists, float targetVolume, float fadeTime)
		{
			if (targetVolume < 0f || targetVolume > 1f)
			{
				Debug.LogError("Illegal volume passed to FadePlaylistToVolume: '" + targetVolume + "'. Legal volumes are between 0 and 1");
				return;
			}
			for (int i = 0; i < playlists.Count; i++)
			{
				PlaylistController playlistController = playlists[i];
				playlistController.FadeToVolume(targetVolume, fadeTime, null);
			}
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x00040368 File Offset: 0x0003E568
		public static void CreatePlaylist(MasterAudio.Playlist playlist, bool errorOnDuplicate)
		{
			MasterAudio.Playlist playlist2 = MasterAudio.GrabPlaylist(playlist.playlistName, false);
			if (playlist2 != null)
			{
				if (errorOnDuplicate)
				{
					Debug.LogError("You already have a Playlist Controller with the name '" + playlist2.playlistName + "'. You must name them all uniquely. Not adding duplicate named Playlist.");
				}
				return;
			}
			MasterAudio.MusicPlaylists.Add(playlist);
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x000403B4 File Offset: 0x0003E5B4
		public static void DeletePlaylist(string playlistName)
		{
			if (MasterAudio.SafeInstance == null)
			{
				return;
			}
			MasterAudio.Playlist playlist = MasterAudio.GrabPlaylist(playlistName, true);
			if (playlist == null)
			{
				return;
			}
			for (int i = 0; i < PlaylistController.Instances.Count; i++)
			{
				PlaylistController playlistController = PlaylistController.Instances[i];
				if (!(playlistController.PlaylistName != playlistName))
				{
					playlistController.StopPlaylist(false);
					break;
				}
			}
			MasterAudio.MusicPlaylists.Remove(playlist);
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x00040438 File Offset: 0x0003E638
		public static void AddSongToPlaylist(string playlistName, AudioClip song, bool loopSong = false, float songPitch = 1f, float songVolume = 1f)
		{
			MasterAudio.Playlist playlist = MasterAudio.GrabPlaylist(playlistName, true);
			if (playlist == null)
			{
				return;
			}
			MusicSetting item = new MusicSetting
			{
				clip = song,
				isExpanded = true,
				isLoop = loopSong,
				pitch = songPitch,
				volume = songVolume
			};
			playlist.MusicSettings.Add(item);
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06001260 RID: 4704 RVA: 0x0004048C File Offset: 0x0003E68C
		// (set) Token: 0x06001261 RID: 4705 RVA: 0x00040498 File Offset: 0x0003E698
		public static float PlaylistMasterVolume
		{
			get
			{
				return MasterAudio.Instance._masterPlaylistVolume;
			}
			set
			{
				MasterAudio.Instance._masterPlaylistVolume = value;
				List<PlaylistController> instances = PlaylistController.Instances;
				for (int i = 0; i < instances.Count; i++)
				{
					instances[i].UpdateMasterVolume();
				}
			}
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x000404DC File Offset: 0x0003E6DC
		public static void ReDownloadAllInternetFiles()
		{
			List<SoundGroupVariation> list = new List<SoundGroupVariation>();
			foreach (string key in MasterAudio.AudioSourcesBySoundType.Keys)
			{
				for (int i = 0; i < MasterAudio.AudioSourcesBySoundType[key].Sources.Count; i++)
				{
					AudioSource source = MasterAudio.AudioSourcesBySoundType[key].Sources[i].Source;
					SoundGroupVariation component = source.GetComponent<SoundGroupVariation>();
					if (!(component == null))
					{
						if (component.audLocation == MasterAudio.AudioLocation.FileOnInternet)
						{
							AudioResourceOptimizer.RemoveLoadedInternetClip(component.internetFileUrl);
							component.internetFileLoadStatus = MasterAudio.InternetFileLoadStatus.Loading;
							list.Add(component);
						}
					}
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				SoundGroupVariation soundGroupVariation = list[j];
				soundGroupVariation.Stop(false);
				AudioResourceOptimizer.AddTargetForClip(soundGroupVariation.internetFileUrl, soundGroupVariation.VarAudio);
				soundGroupVariation.LoadInternetFile();
			}
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x00040618 File Offset: 0x0003E818
		public static void AddCustomEventReceiver(ICustomEventReceiver receiver, Transform receiverTrans)
		{
			if (MasterAudio.AppIsShuttingDown)
			{
				return;
			}
			IList<AudioEventGroup> allEvents = receiver.GetAllEvents();
			for (int i = 0; i < allEvents.Count; i++)
			{
				AudioEventGroup audioEventGroup = allEvents[i];
				if (receiver.SubscribesToEvent(audioEventGroup.customEventName))
				{
					if (!MasterAudio.ReceiversByEventName.ContainsKey(audioEventGroup.customEventName))
					{
						MasterAudio.ReceiversByEventName.Add(audioEventGroup.customEventName, new Dictionary<ICustomEventReceiver, Transform>
						{
							{
								receiver,
								receiverTrans
							}
						});
					}
					else
					{
						Dictionary<ICustomEventReceiver, Transform> dictionary = MasterAudio.ReceiversByEventName[audioEventGroup.customEventName];
						if (!dictionary.ContainsKey(receiver))
						{
							dictionary.Add(receiver, receiverTrans);
						}
					}
				}
			}
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x000406D4 File Offset: 0x0003E8D4
		public static void RemoveCustomEventReceiver(ICustomEventReceiver receiver)
		{
			if (MasterAudio.AppIsShuttingDown || MasterAudio.SafeInstance == null)
			{
				return;
			}
			for (int i = 0; i < MasterAudio.Instance.customEvents.Count; i++)
			{
				CustomEvent customEvent = MasterAudio.Instance.customEvents[i];
				if (receiver.SubscribesToEvent(customEvent.EventName))
				{
					Dictionary<ICustomEventReceiver, Transform> dictionary = MasterAudio.ReceiversByEventName[customEvent.EventName];
					dictionary.Remove(receiver);
				}
			}
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x0004075C File Offset: 0x0003E95C
		public static List<Transform> ReceiversForEvent(string customEventName)
		{
			List<Transform> list = new List<Transform>();
			if (!MasterAudio.ReceiversByEventName.ContainsKey(customEventName))
			{
				return list;
			}
			Dictionary<ICustomEventReceiver, Transform> dictionary = MasterAudio.ReceiversByEventName[customEventName];
			foreach (ICustomEventReceiver customEventReceiver in dictionary.Keys)
			{
				if (customEventReceiver.SubscribesToEvent(customEventName))
				{
					list.Add(dictionary[customEventReceiver]);
				}
			}
			return list;
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x000407FC File Offset: 0x0003E9FC
		public static void CreateCustomEvent(string customEventName, MasterAudio.CustomEventReceiveMode eventReceiveMode, float distanceThreshold, bool errorOnDuplicate = true)
		{
			if (MasterAudio.AppIsShuttingDown)
			{
				return;
			}
			if (MasterAudio.Instance.customEvents.FindAll((CustomEvent obj) => obj.EventName == customEventName).Count > 0)
			{
				if (errorOnDuplicate)
				{
					Debug.LogError("You already have a Custom Event named '" + customEventName + "'. No need to add it again.");
				}
				return;
			}
			CustomEvent item = new CustomEvent(customEventName)
			{
				eventReceiveMode = eventReceiveMode,
				distanceThreshold = distanceThreshold
			};
			MasterAudio.Instance.customEvents.Add(item);
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x00040894 File Offset: 0x0003EA94
		public static void DeleteCustomEvent(string customEventName)
		{
			if (MasterAudio.AppIsShuttingDown || MasterAudio.SafeInstance == null)
			{
				return;
			}
			MasterAudio.Instance.customEvents.RemoveAll((CustomEvent obj) => obj.EventName == customEventName);
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x000408E8 File Offset: 0x0003EAE8
		private static CustomEvent GetCustomEventByName(string customEventName)
		{
			List<CustomEvent> list = MasterAudio.Instance.customEvents.FindAll((CustomEvent obj) => obj.EventName == customEventName);
			return (list.Count <= 0) ? null : list[0];
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x00040938 File Offset: 0x0003EB38
		public static void FireCustomEvent(string customEventName, Vector3 originPoint, bool logDupe = true)
		{
			if (MasterAudio.AppIsShuttingDown)
			{
				return;
			}
			if ("[None]" == customEventName)
			{
				return;
			}
			if (!MasterAudio.CustomEventExists(customEventName) && !MasterAudio.IsWarming)
			{
				Debug.LogError("Custom Event '" + customEventName + "' was not found in Master Audio.");
				return;
			}
			CustomEvent customEventByName = MasterAudio.GetCustomEventByName(customEventName);
			if (customEventByName == null)
			{
				return;
			}
			if (customEventByName.frameLastFired >= Time.frameCount)
			{
				if (logDupe)
				{
					Debug.LogWarning("Already fired Custom Event '" + customEventName + "' this frame or later. Cannot be fired twice in the same frame.");
				}
				return;
			}
			customEventByName.frameLastFired = Time.frameCount;
			if (!MasterAudio.Instance.disableLogging && MasterAudio.Instance.logCustomEvents)
			{
				Debug.Log("Firing Custom Event: " + customEventName);
			}
			float? num = null;
			switch (customEventByName.eventReceiveMode)
			{
			case MasterAudio.CustomEventReceiveMode.WhenDistanceLessThan:
			case MasterAudio.CustomEventReceiveMode.WhenDistanceMoreThan:
				num = new float?(customEventByName.distanceThreshold * customEventByName.distanceThreshold);
				break;
			case MasterAudio.CustomEventReceiveMode.Never:
				if (MasterAudio.Instance.LogSounds)
				{
					Debug.LogWarning("Custom Event '" + customEventName + "' not being transmitted because it is set to 'Never transmit'.");
				}
				return;
			}
			if (!MasterAudio.ReceiversByEventName.ContainsKey(customEventName))
			{
				return;
			}
			Dictionary<ICustomEventReceiver, Transform> dictionary = MasterAudio.ReceiversByEventName[customEventName];
			foreach (ICustomEventReceiver customEventReceiver in dictionary.Keys)
			{
				MasterAudio.CustomEventReceiveMode eventReceiveMode = customEventByName.eventReceiveMode;
				if (eventReceiveMode != MasterAudio.CustomEventReceiveMode.WhenDistanceLessThan)
				{
					if (eventReceiveMode == MasterAudio.CustomEventReceiveMode.WhenDistanceMoreThan)
					{
						float sqrMagnitude = (dictionary[customEventReceiver].position - originPoint).sqrMagnitude;
						if (num != null && sqrMagnitude < num.Value)
						{
							continue;
						}
					}
				}
				else
				{
					float sqrMagnitude2 = (dictionary[customEventReceiver].position - originPoint).sqrMagnitude;
					if (num != null && sqrMagnitude2 > num.Value)
					{
						continue;
					}
				}
				customEventReceiver.ReceiveEvent(customEventName, originPoint);
			}
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x00040B8C File Offset: 0x0003ED8C
		public static bool CustomEventExists(string customEventName)
		{
			return MasterAudio.AppIsShuttingDown || MasterAudio.Instance.customEvents.FindAll((CustomEvent obj) => obj.EventName == customEventName).Count > 0;
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x00040BD8 File Offset: 0x0003EDD8
		private static bool LoggingEnabledForGroup(MasterAudioGroup grp)
		{
			return !MasterAudio.IsWarming && !MasterAudio.Instance.disableLogging && ((grp != null && grp.logSound) || MasterAudio.Instance.LogSounds);
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x00040C28 File Offset: 0x0003EE28
		private static void LogMessage(string message)
		{
			Debug.Log(string.Concat(new object[]
			{
				"T: ",
				Time.time,
				" - MasterAudio ",
				message
			}));
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600126D RID: 4717 RVA: 0x00040C5C File Offset: 0x0003EE5C
		// (set) Token: 0x0600126E RID: 4718 RVA: 0x00040C68 File Offset: 0x0003EE68
		public static bool LogSoundsEnabled
		{
			get
			{
				return MasterAudio.Instance.LogSounds;
			}
			set
			{
				MasterAudio.Instance.LogSounds = value;
			}
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x00040C78 File Offset: 0x0003EE78
		public static void LogWarning(string msg)
		{
			if (MasterAudio.Instance.disableLogging)
			{
				return;
			}
			Debug.LogWarning(msg);
		}

		// Token: 0x06001270 RID: 4720 RVA: 0x00040C90 File Offset: 0x0003EE90
		public static void LogError(string msg)
		{
			if (MasterAudio.Instance.disableLogging)
			{
				return;
			}
			Debug.LogError(msg);
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x00040CA8 File Offset: 0x0003EEA8
		public static void LogNoPlaylist(string playlistControllerName, string methodName)
		{
			MasterAudio.LogWarning(string.Concat(new string[]
			{
				"There is currently no Playlist assigned to Playlist Controller '",
				playlistControllerName,
				"'. Cannot call '",
				methodName,
				"' method."
			}));
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x00040CE8 File Offset: 0x0003EEE8
		private static bool IsOkToCallOnlyPlaylistMethod(List<PlaylistController> pcs, string methodName)
		{
			if (pcs.Count == 0)
			{
				MasterAudio.LogError(string.Format("You have no Playlist Controllers in the Scene. You cannot '{0}'.", methodName));
				return false;
			}
			if (pcs.Count > 1)
			{
				MasterAudio.LogError(string.Format("You cannot call '{0}' without specifying a Playlist Controller name when you have more than one Playlist Controller.", methodName));
				return false;
			}
			return true;
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06001273 RID: 4723 RVA: 0x00040D34 File Offset: 0x0003EF34
		// (set) Token: 0x06001274 RID: 4724 RVA: 0x00040D74 File Offset: 0x0003EF74
		public static Transform ListenerTrans
		{
			get
			{
				if (MasterAudio._listenerTrans == null)
				{
					AudioListener audioListener = UnityEngine.Object.FindObjectOfType<AudioListener>();
					if (audioListener != null)
					{
						MasterAudio._listenerTrans = audioListener.transform;
					}
				}
				return MasterAudio._listenerTrans;
			}
			set
			{
				MasterAudio._listenerTrans = value;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x00040D7C File Offset: 0x0003EF7C
		public static Transform AudioListenerTransform
		{
			get
			{
				if (MasterAudio._audListenerTrans != null)
				{
					return MasterAudio._audListenerTrans;
				}
				AudioListener audioListener = (AudioListener)UnityEngine.Object.FindObjectOfType(typeof(AudioListener));
				MasterAudio._audListenerTrans = ((!(audioListener == null)) ? audioListener.transform : null);
				return MasterAudio._audListenerTrans;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06001276 RID: 4726 RVA: 0x00040DD8 File Offset: 0x0003EFD8
		public static PlaylistController OnlyPlaylistController
		{
			get
			{
				List<PlaylistController> instances = PlaylistController.Instances;
				if (instances.Count != 0)
				{
					return instances[0];
				}
				Debug.LogError("There are no Playlist Controller in this Scene.");
				return null;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06001277 RID: 4727 RVA: 0x00040E0C File Offset: 0x0003F00C
		public static bool IsWarming
		{
			get
			{
				return MasterAudio.Instance._warming;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06001278 RID: 4728 RVA: 0x00040E18 File Offset: 0x0003F018
		// (set) Token: 0x06001279 RID: 4729 RVA: 0x00040E80 File Offset: 0x0003F080
		public MasterAudio.MixerWidthMode MixerWidth
		{
			get
			{
				if (!PlayerPrefs.HasKey("~MA_MixerWidth~"))
				{
					PlayerPrefs.SetString("~MA_MixerWidth~", MasterAudio.MixerWidthMode.Narrow.ToString());
				}
				MasterAudio.MixerWidthMode result = MasterAudio.MixerWidthMode.Narrow;
				if (!string.IsNullOrEmpty(PlayerPrefs.GetString("~MA_MixerWidth~")))
				{
					result = (MasterAudio.MixerWidthMode)((int)Enum.Parse(typeof(MasterAudio.MixerWidthMode), PlayerPrefs.GetString("~MA_MixerWidth~")));
				}
				return result;
			}
			set
			{
				PlayerPrefs.SetString("~MA_MixerWidth~", value.ToString());
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600127A RID: 4730 RVA: 0x00040E98 File Offset: 0x0003F098
		// (set) Token: 0x0600127B RID: 4731 RVA: 0x00040EA4 File Offset: 0x0003F0A4
		public static bool MixerMuted
		{
			get
			{
				return MasterAudio.Instance.mixerMuted;
			}
			set
			{
				MasterAudio.Instance.mixerMuted = value;
				if (value)
				{
					foreach (string key in MasterAudio.AudioSourcesBySoundType.Keys)
					{
						MasterAudio.MuteGroup(MasterAudio.AudioSourcesBySoundType[key].Group.GameObjectName);
					}
				}
				else
				{
					foreach (string key2 in MasterAudio.AudioSourcesBySoundType.Keys)
					{
						MasterAudio.UnmuteGroup(MasterAudio.AudioSourcesBySoundType[key2].Group.GameObjectName);
					}
				}
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600127C RID: 4732 RVA: 0x00040FA4 File Offset: 0x0003F1A4
		// (set) Token: 0x0600127D RID: 4733 RVA: 0x00040FB0 File Offset: 0x0003F1B0
		public static bool PlaylistsMuted
		{
			get
			{
				return MasterAudio.Instance.playlistsMuted;
			}
			set
			{
				MasterAudio.Instance.playlistsMuted = value;
				List<PlaylistController> instances = PlaylistController.Instances;
				for (int i = 0; i < instances.Count; i++)
				{
					if (value)
					{
						instances[i].MutePlaylist();
					}
					else
					{
						instances[i].UnmutePlaylist();
					}
				}
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600127E RID: 4734 RVA: 0x00041008 File Offset: 0x0003F208
		// (set) Token: 0x0600127F RID: 4735 RVA: 0x00041010 File Offset: 0x0003F210
		public bool EnableMusicDucking
		{
			get
			{
				return this.enableMusicDucking;
			}
			set
			{
				this.enableMusicDucking = value;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06001280 RID: 4736 RVA: 0x0004101C File Offset: 0x0003F21C
		// (set) Token: 0x06001281 RID: 4737 RVA: 0x00041024 File Offset: 0x0003F224
		public float DuckedVolumeMultiplier
		{
			get
			{
				return this.duckedVolumeMultiplier;
			}
			set
			{
				this.duckedVolumeMultiplier = value;
				List<PlaylistController> instances = PlaylistController.Instances;
				for (int i = 0; i < instances.Count; i++)
				{
					instances[i].UpdateDuckedVolumeMultiplier();
				}
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06001282 RID: 4738 RVA: 0x00041064 File Offset: 0x0003F264
		public float MasterCrossFadeTime
		{
			get
			{
				return this.crossFadeTime;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06001283 RID: 4739 RVA: 0x0004106C File Offset: 0x0003F26C
		public static List<MasterAudio.Playlist> MusicPlaylists
		{
			get
			{
				return MasterAudio.Instance.musicPlaylists;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06001284 RID: 4740 RVA: 0x00041078 File Offset: 0x0003F278
		public static List<GroupBus> GroupBuses
		{
			get
			{
				return MasterAudio.Instance.groupBuses;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06001285 RID: 4741 RVA: 0x00041084 File Offset: 0x0003F284
		public static List<string> RuntimeSoundGroupNames
		{
			get
			{
				if (!Application.isPlaying)
				{
					return new List<string>();
				}
				return new List<string>(MasterAudio.AudioSourcesBySoundType.Keys);
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06001286 RID: 4742 RVA: 0x000410A8 File Offset: 0x0003F2A8
		public static List<string> RuntimeBusNames
		{
			get
			{
				if (!Application.isPlaying)
				{
					return new List<string>();
				}
				List<string> list = new List<string>();
				for (int i = 0; i < MasterAudio.Instance.groupBuses.Count; i++)
				{
					list.Add(MasterAudio.Instance.groupBuses[i].busName);
				}
				return list;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x00041108 File Offset: 0x0003F308
		public static MasterAudio SafeInstance
		{
			get
			{
				if (MasterAudio._instance != null)
				{
					return MasterAudio._instance;
				}
				MasterAudio._instance = (MasterAudio)UnityEngine.Object.FindObjectOfType(typeof(MasterAudio));
				return MasterAudio._instance;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06001288 RID: 4744 RVA: 0x0004114C File Offset: 0x0003F34C
		// (set) Token: 0x06001289 RID: 4745 RVA: 0x000411B4 File Offset: 0x0003F3B4
		public static MasterAudio Instance
		{
			get
			{
				if (MasterAudio._instance != null)
				{
					return MasterAudio._instance;
				}
				MasterAudio._instance = (MasterAudio)UnityEngine.Object.FindObjectOfType(typeof(MasterAudio));
				if (MasterAudio._instance == null && Application.isPlaying)
				{
					Debug.LogError("There is no Master Audio prefab in this Scene. Subsequent method calls will fail.");
				}
				return MasterAudio._instance;
			}
			set
			{
				MasterAudio._instance = null;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600128A RID: 4746 RVA: 0x000411BC File Offset: 0x0003F3BC
		public static bool SoundsReady
		{
			get
			{
				return MasterAudio.Instance != null && MasterAudio.Instance._soundsLoaded;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600128B RID: 4747 RVA: 0x000411DC File Offset: 0x0003F3DC
		// (set) Token: 0x0600128C RID: 4748 RVA: 0x000411E4 File Offset: 0x0003F3E4
		public static bool AppIsShuttingDown { get; set; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x0600128D RID: 4749 RVA: 0x000411EC File Offset: 0x0003F3EC
		public List<string> GroupNames
		{
			get
			{
				List<string> list = new List<string>
				{
					"[Type In]",
					"[None]"
				};
				List<string> list2 = new List<string>(this.Trans.childCount);
				for (int i = 0; i < this.Trans.childCount; i++)
				{
					list2.Add(this.Trans.GetChild(i).name);
				}
				list2.Sort();
				list.AddRange(list2);
				return list;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x0600128E RID: 4750 RVA: 0x0004126C File Offset: 0x0003F46C
		public List<string> BusNames
		{
			get
			{
				List<string> list = new List<string>
				{
					"[Type In]",
					"[None]"
				};
				for (int i = 0; i < this.groupBuses.Count; i++)
				{
					list.Add(this.groupBuses[i].busName);
				}
				return list;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x000412CC File Offset: 0x0003F4CC
		public List<string> PlaylistNames
		{
			get
			{
				List<string> list = new List<string>
				{
					"[Type In]",
					"[None]"
				};
				for (int i = 0; i < this.musicPlaylists.Count; i++)
				{
					list.Add(this.musicPlaylists[i].playlistName);
				}
				return list;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06001290 RID: 4752 RVA: 0x0004132C File Offset: 0x0003F52C
		public Transform Trans
		{
			get
			{
				if (this._trans != null)
				{
					return this._trans;
				}
				this._trans = base.GetComponent<Transform>();
				return this._trans;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x00041364 File Offset: 0x0003F564
		public bool ShouldShowUnityAudioMixerGroupAssignments
		{
			get
			{
				return this.showUnityMixerGroupAssignment;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06001292 RID: 4754 RVA: 0x0004136C File Offset: 0x0003F56C
		public List<string> CustomEventNames
		{
			get
			{
				List<string> list = new List<string>
				{
					"[Type In]",
					"[None]"
				};
				List<CustomEvent> list2 = MasterAudio.Instance.customEvents;
				for (int i = 0; i < list2.Count; i++)
				{
					list.Add(list2[i].EventName);
				}
				return list;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x000413CC File Offset: 0x0003F5CC
		// (set) Token: 0x06001294 RID: 4756 RVA: 0x000413D8 File Offset: 0x0003F5D8
		public static float MasterVolumeLevel
		{
			get
			{
				return MasterAudio.Instance._masterAudioVolume;
			}
			set
			{
				MasterAudio.Instance._masterAudioVolume = value;
				if (!Application.isPlaying)
				{
					return;
				}
				foreach (KeyValuePair<string, MasterAudio.AudioGroupInfo> keyValuePair in MasterAudio.AudioSourcesBySoundType)
				{
					MasterAudioGroup group = keyValuePair.Value.Group;
					MasterAudio.SetGroupVolume(group.GameObjectName, group.groupMasterVolume);
				}
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06001295 RID: 4757 RVA: 0x00041440 File Offset: 0x0003F640
		private static bool SceneHasMasterAudio
		{
			get
			{
				return MasterAudio.Instance != null;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06001296 RID: 4758 RVA: 0x00041450 File Offset: 0x0003F650
		public static bool IgnoreTimeScale
		{
			get
			{
				return MasterAudio.Instance.ignoreTimeScale;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x0004145C File Offset: 0x0003F65C
		public static YieldInstruction InnerLoopDelay
		{
			get
			{
				return MasterAudio._innerLoopDelay;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06001298 RID: 4760 RVA: 0x00041464 File Offset: 0x0003F664
		// (set) Token: 0x06001299 RID: 4761 RVA: 0x000414B4 File Offset: 0x0003F6B4
		public static SystemLanguage DynamicLanguage
		{
			get
			{
				if (!PlayerPrefs.HasKey("~MA_Language_Key~"))
				{
					PlayerPrefs.SetString("~MA_Language_Key~", SystemLanguage.Unknown.ToString());
				}
				return (SystemLanguage)((int)Enum.Parse(typeof(SystemLanguage), PlayerPrefs.GetString("~MA_Language_Key~")));
			}
			set
			{
				PlayerPrefs.SetString("~MA_Language_Key~", value.ToString());
				AudioResourceOptimizer.ClearSupportLanguageFolder();
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x000414D0 File Offset: 0x0003F6D0
		// (set) Token: 0x0600129B RID: 4763 RVA: 0x000414FC File Offset: 0x0003F6FC
		public static bool UseDbScaleForVolume
		{
			get
			{
				if (!PlayerPrefs.HasKey("~MA_UseDbScaleForVolume~"))
				{
					PlayerPrefs.SetInt("~MA_UseDbScaleForVolume~", 0);
				}
				return PlayerPrefs.GetInt("~MA_UseDbScaleForVolume~") > 0;
			}
			set
			{
				PlayerPrefs.SetInt("~MA_UseDbScaleForVolume~", (!value) ? 0 : 1);
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600129C RID: 4764 RVA: 0x00041518 File Offset: 0x0003F718
		// (set) Token: 0x0600129D RID: 4765 RVA: 0x00041544 File Offset: 0x0003F744
		public static bool UseCentsForPitch
		{
			get
			{
				if (!PlayerPrefs.HasKey("~MA_UseCentsForPitch~"))
				{
					PlayerPrefs.SetInt("~MA_UseCentsForPitch~", 0);
				}
				return PlayerPrefs.GetInt("~MA_UseCentsForPitch~") > 0;
			}
			set
			{
				PlayerPrefs.SetInt("~MA_UseCentsForPitch~", (!value) ? 0 : 1);
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x0600129E RID: 4766 RVA: 0x00041560 File Offset: 0x0003F760
		// (set) Token: 0x0600129F RID: 4767 RVA: 0x0004158C File Offset: 0x0003F78C
		public static bool HideLogoNav
		{
			get
			{
				if (!PlayerPrefs.HasKey("~MA_HideLogoNav~"))
				{
					PlayerPrefs.SetInt("~MA_HideLogoNav~", 0);
				}
				return PlayerPrefs.GetInt("~MA_HideLogoNav~") > 0;
			}
			set
			{
				PlayerPrefs.SetInt("~MA_HideLogoNav~", (!value) ? 0 : 1);
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060012A0 RID: 4768 RVA: 0x000415A8 File Offset: 0x0003F7A8
		public static float ReprioritizeTime
		{
			get
			{
				if (MasterAudio._repriTime < 0f)
				{
					MasterAudio._repriTime = (float)(MasterAudio.Instance.rePrioritizeEverySecIndex + 1) * 0.1f;
				}
				return MasterAudio._repriTime;
			}
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x000415E4 File Offset: 0x0003F7E4
		public static bool HasAsyncResourceLoaderFeature()
		{
			return true;
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x000415E8 File Offset: 0x0003F7E8
		// (set) Token: 0x060012A3 RID: 4771 RVA: 0x000415F0 File Offset: 0x0003F7F0
		public static string ProspectiveMAPath
		{
			get
			{
				return MasterAudio._prospectiveMAFolder;
			}
			set
			{
				MasterAudio._prospectiveMAFolder = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060012A4 RID: 4772 RVA: 0x000415F8 File Offset: 0x0003F7F8
		// (set) Token: 0x060012A5 RID: 4773 RVA: 0x00041630 File Offset: 0x0003F830
		public static string MasterAudioFolderPath
		{
			get
			{
				if (!PlayerPrefs.HasKey("~MA_InstallationPath~"))
				{
					PlayerPrefs.SetString("~MA_InstallationPath~", "Assets/Plugins/DarkTonic/MasterAudio");
				}
				return PlayerPrefs.GetString("~MA_InstallationPath~");
			}
			set
			{
				PlayerPrefs.SetString("~MA_InstallationPath~", value);
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060012A6 RID: 4774 RVA: 0x00041640 File Offset: 0x0003F840
		public static string GroupTemplateFolder
		{
			get
			{
				return MasterAudio.MasterAudioFolderPath + "/Sources/Prefabs/GroupTemplates/";
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060012A7 RID: 4775 RVA: 0x00041654 File Offset: 0x0003F854
		public static string AudioSourceTemplateFolder
		{
			get
			{
				return MasterAudio.MasterAudioFolderPath + "/Sources/Prefabs/AudioSourceTemplates/";
			}
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x00041668 File Offset: 0x0003F868
		public static GameObject CreateMasterAudio()
		{
			UnityEngine.Object @object = Resources.Load(MasterAudio.MasterAudioFolderPath + "/Prefabs/MasterAudio.prefab", typeof(GameObject));
			if (@object == null)
			{
				Debug.LogError("Could not find MasterAudio prefab. Please update the Installation Path in the Master Audio Manager window if you have moved the folder from its default location, then try again.");
				return null;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(@object) as GameObject;
			gameObject.name = "MasterAudio";
			return gameObject;
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x000416C4 File Offset: 0x0003F8C4
		public static GameObject CreatePlaylistController()
		{
			UnityEngine.Object @object = Resources.Load(MasterAudio.MasterAudioFolderPath + "/Prefabs/PlaylistController.prefab", typeof(GameObject));
			if (@object == null)
			{
				Debug.LogError("Could not find PlaylistController prefab. Please update the Installation Path in the Master Audio Manager window if you have moved the folder from its default location, then try again.");
				return null;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(@object) as GameObject;
			gameObject.name = "PlaylistController";
			return gameObject;
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x00041720 File Offset: 0x0003F920
		public static GameObject CreateDynamicSoundGroupCreator()
		{
			UnityEngine.Object @object = Resources.Load(MasterAudio.MasterAudioFolderPath + "/Prefabs/DynamicSoundGroupCreator.prefab", typeof(GameObject));
			if (@object == null)
			{
				Debug.LogError("Could not find DynamicSoundGroupCreator prefab. Please update the Installation Path in the Master Audio Manager window if you have moved the folder from its default location, then try again.");
				return null;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(@object) as GameObject;
			gameObject.name = "DynamicSoundGroupCreator";
			return gameObject;
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x0004177C File Offset: 0x0003F97C
		public static GameObject CreateSoundGroupOrganizer()
		{
			UnityEngine.Object @object = Resources.Load(MasterAudio.MasterAudioFolderPath + "/Prefabs/SoundGroupOrganizer.prefab", typeof(GameObject));
			if (@object == null)
			{
				Debug.LogError("Could not find SoundGroupOrganizer prefab. Please update the Installation Path in the Master Audio Manager window if you have moved the folder from its default location, then try again.");
				return null;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(@object) as GameObject;
			gameObject.name = "SoundGroupOrganizer";
			return gameObject;
		}

		// Token: 0x04000C12 RID: 3090
		public const string MasterAudioDefaultFolder = "Assets/Plugins/DarkTonic/MasterAudio";

		// Token: 0x04000C13 RID: 3091
		public const string PreviewText = "Fading & random settings are ignored by preview in edit mode.";

		// Token: 0x04000C14 RID: 3092
		public const float SemiTonePitchFactor = 1.05946f;

		// Token: 0x04000C15 RID: 3093
		public const float SpatialBlend_2DValue = 0f;

		// Token: 0x04000C16 RID: 3094
		public const float SpatialBlend_3DValue = 1f;

		// Token: 0x04000C17 RID: 3095
		public const int FramesEarlyToTrigger = 2;

		// Token: 0x04000C18 RID: 3096
		public const string StoredLanguageNameKey = "~MA_Language_Key~";

		// Token: 0x04000C19 RID: 3097
		public const string UseDbKey = "~MA_UseDbScaleForVolume~";

		// Token: 0x04000C1A RID: 3098
		public const string UseCentsPitchKey = "~MA_UseCentsForPitch~";

		// Token: 0x04000C1B RID: 3099
		public const string HideLogoNavKey = "~MA_HideLogoNav~";

		// Token: 0x04000C1C RID: 3100
		public const string InstallationFolderKey = "~MA_InstallationPath~";

		// Token: 0x04000C1D RID: 3101
		public const string MixerWidthSettingKey = "~MA_MixerWidth~";

		// Token: 0x04000C1E RID: 3102
		public const string GizmoFileName = "MasterAudio Icon.png";

		// Token: 0x04000C1F RID: 3103
		public const int HardCodedBusOptions = 2;

		// Token: 0x04000C20 RID: 3104
		public const string AllBusesName = "[All]";

		// Token: 0x04000C21 RID: 3105
		public const string NoGroupName = "[None]";

		// Token: 0x04000C22 RID: 3106
		public const string DynamicGroupName = "[Type In]";

		// Token: 0x04000C23 RID: 3107
		public const string NoPlaylistName = "[No Playlist]";

		// Token: 0x04000C24 RID: 3108
		public const string NoVoiceLimitName = "[NO LMT]";

		// Token: 0x04000C25 RID: 3109
		public const string OnlyPlaylistControllerName = "~only~";

		// Token: 0x04000C26 RID: 3110
		public const float InnerLoopCheckInterval = 0.1f;

		// Token: 0x04000C27 RID: 3111
		public static readonly YieldInstruction EndOfFrameDelay = new WaitForEndOfFrame();

		// Token: 0x04000C28 RID: 3112
		public MasterAudio.AudioLocation bulkLocationMode;

		// Token: 0x04000C29 RID: 3113
		public string groupTemplateName = "Default Single";

		// Token: 0x04000C2A RID: 3114
		public string audioSourceTemplateName = "Max Distance 500";

		// Token: 0x04000C2B RID: 3115
		public bool showGroupCreation = true;

		// Token: 0x04000C2C RID: 3116
		public bool useGroupTemplates;

		// Token: 0x04000C2D RID: 3117
		public MasterAudio.DragGroupMode curDragGroupMode;

		// Token: 0x04000C2E RID: 3118
		public List<GameObject> groupTemplates = new List<GameObject>(10);

		// Token: 0x04000C2F RID: 3119
		public List<GameObject> audioSourceTemplates = new List<GameObject>(10);

		// Token: 0x04000C30 RID: 3120
		public bool mixerMuted;

		// Token: 0x04000C31 RID: 3121
		public bool playlistsMuted;

		// Token: 0x04000C32 RID: 3122
		public MasterAudio.LanguageMode langMode;

		// Token: 0x04000C33 RID: 3123
		public SystemLanguage testLanguage = SystemLanguage.English;

		// Token: 0x04000C34 RID: 3124
		public SystemLanguage defaultLanguage = SystemLanguage.English;

		// Token: 0x04000C35 RID: 3125
		public List<SystemLanguage> supportedLanguages = new List<SystemLanguage>
		{
			SystemLanguage.English
		};

		// Token: 0x04000C36 RID: 3126
		public string busFilter = string.Empty;

		// Token: 0x04000C37 RID: 3127
		public bool useTextGroupFilter;

		// Token: 0x04000C38 RID: 3128
		public string textGroupFilter = string.Empty;

		// Token: 0x04000C39 RID: 3129
		public bool resourceClipsPauseDoNotUnload;

		// Token: 0x04000C3A RID: 3130
		public bool resourceClipsAllLoadAsync = true;

		// Token: 0x04000C3B RID: 3131
		public Transform playlistControllerPrefab;

		// Token: 0x04000C3C RID: 3132
		public bool persistBetweenScenes;

		// Token: 0x04000C3D RID: 3133
		public bool areGroupsExpanded = true;

		// Token: 0x04000C3E RID: 3134
		public Transform soundGroupTemplate;

		// Token: 0x04000C3F RID: 3135
		public Transform soundGroupVariationTemplate;

		// Token: 0x04000C40 RID: 3136
		public List<GroupBus> groupBuses = new List<GroupBus>();

		// Token: 0x04000C41 RID: 3137
		public bool busesShownInNarrow = true;

		// Token: 0x04000C42 RID: 3138
		public bool groupByBus = true;

		// Token: 0x04000C43 RID: 3139
		public bool showGizmos = true;

		// Token: 0x04000C44 RID: 3140
		public bool showAdvancedSettings = true;

		// Token: 0x04000C45 RID: 3141
		public bool showLocalization = true;

		// Token: 0x04000C46 RID: 3142
		public bool playListExpanded = true;

		// Token: 0x04000C47 RID: 3143
		public bool playlistsExpanded = true;

		// Token: 0x04000C48 RID: 3144
		public MasterAudio.AllMusicSpatialBlendType musicSpatialBlendType;

		// Token: 0x04000C49 RID: 3145
		public float musicSpatialBlend;

		// Token: 0x04000C4A RID: 3146
		public MasterAudio.AllMixerSpatialBlendType mixerSpatialBlendType = MasterAudio.AllMixerSpatialBlendType.ForceAllTo3D;

		// Token: 0x04000C4B RID: 3147
		public float mixerSpatialBlend = 1f;

		// Token: 0x04000C4C RID: 3148
		public MasterAudio.ItemSpatialBlendType newGroupSpatialType = MasterAudio.ItemSpatialBlendType.ForceTo3D;

		// Token: 0x04000C4D RID: 3149
		public float newGroupSpatialBlend = 1f;

		// Token: 0x04000C4E RID: 3150
		public List<MasterAudio.Playlist> musicPlaylists = new List<MasterAudio.Playlist>
		{
			new MasterAudio.Playlist()
		};

		// Token: 0x04000C4F RID: 3151
		public float _masterAudioVolume = 1f;

		// Token: 0x04000C50 RID: 3152
		public bool ignoreTimeScale;

		// Token: 0x04000C51 RID: 3153
		public bool followAudioListener = true;

		// Token: 0x04000C52 RID: 3154
		public bool useGaplessPlaylists;

		// Token: 0x04000C53 RID: 3155
		public bool saveRuntimeChanges;

		// Token: 0x04000C54 RID: 3156
		public bool prioritizeOnDistance;

		// Token: 0x04000C55 RID: 3157
		public int rePrioritizeEverySecIndex;

		// Token: 0x04000C56 RID: 3158
		public bool visualAdvancedExpanded = true;

		// Token: 0x04000C57 RID: 3159
		public bool logAdvancedExpanded = true;

		// Token: 0x04000C58 RID: 3160
		public bool showFadingSettings;

		// Token: 0x04000C59 RID: 3161
		public bool stopZeroVolumeVariations;

		// Token: 0x04000C5A RID: 3162
		public bool stopZeroVolumeGroups;

		// Token: 0x04000C5B RID: 3163
		public bool stopZeroVolumeBuses;

		// Token: 0x04000C5C RID: 3164
		public bool stopZeroVolumePlaylists;

		// Token: 0x04000C5D RID: 3165
		public bool resourceAdvancedExpanded = true;

		// Token: 0x04000C5E RID: 3166
		public bool useClipAgePriority;

		// Token: 0x04000C5F RID: 3167
		public bool LogSounds;

		// Token: 0x04000C60 RID: 3168
		public bool logCustomEvents;

		// Token: 0x04000C61 RID: 3169
		public bool disableLogging;

		// Token: 0x04000C62 RID: 3170
		public bool showMusicDucking;

		// Token: 0x04000C63 RID: 3171
		public bool enableMusicDucking = true;

		// Token: 0x04000C64 RID: 3172
		public List<DuckGroupInfo> musicDuckingSounds = new List<DuckGroupInfo>();

		// Token: 0x04000C65 RID: 3173
		public float defaultRiseVolStart = 0.5f;

		// Token: 0x04000C66 RID: 3174
		public float duckedVolumeMultiplier = 0.5f;

		// Token: 0x04000C67 RID: 3175
		public float crossFadeTime = 1f;

		// Token: 0x04000C68 RID: 3176
		public float _masterPlaylistVolume = 1f;

		// Token: 0x04000C69 RID: 3177
		public bool showGroupSelect;

		// Token: 0x04000C6A RID: 3178
		public bool hideGroupsWithNoActiveVars;

		// Token: 0x04000C6B RID: 3179
		public string newEventName = "my event";

		// Token: 0x04000C6C RID: 3180
		public bool showCustomEvents = true;

		// Token: 0x04000C6D RID: 3181
		public List<CustomEvent> customEvents = new List<CustomEvent>();

		// Token: 0x04000C6E RID: 3182
		public Dictionary<string, DuckGroupInfo> duckingBySoundType = new Dictionary<string, DuckGroupInfo>();

		// Token: 0x04000C6F RID: 3183
		public int frames;

		// Token: 0x04000C70 RID: 3184
		public static bool _editMAFolder = false;

		// Token: 0x04000C71 RID: 3185
		public bool showUnityMixerGroupAssignment = true;

		// Token: 0x04000C72 RID: 3186
		private Transform _trans;

		// Token: 0x04000C73 RID: 3187
		private bool _soundsLoaded;

		// Token: 0x04000C74 RID: 3188
		private bool _warming;

		// Token: 0x04000C75 RID: 3189
		private static readonly Dictionary<string, MasterAudio.AudioGroupInfo> AudioSourcesBySoundType = new Dictionary<string, MasterAudio.AudioGroupInfo>();

		// Token: 0x04000C76 RID: 3190
		private static Dictionary<string, List<int>> _randomizer = new Dictionary<string, List<int>>();

		// Token: 0x04000C77 RID: 3191
		private static Dictionary<string, List<int>> _randomizerLeftovers = new Dictionary<string, List<int>>();

		// Token: 0x04000C78 RID: 3192
		private static Dictionary<string, List<int>> _clipsPlayedBySoundTypeOldestFirst = new Dictionary<string, List<int>>();

		// Token: 0x04000C79 RID: 3193
		private static readonly List<MasterAudioGroup> SoloedGroups = new List<MasterAudioGroup>();

		// Token: 0x04000C7A RID: 3194
		private static readonly List<BusFadeInfo> BusFades = new List<BusFadeInfo>();

		// Token: 0x04000C7B RID: 3195
		private static readonly List<GroupFadeInfo> GroupFades = new List<GroupFadeInfo>();

		// Token: 0x04000C7C RID: 3196
		private static readonly Dictionary<string, Dictionary<ICustomEventReceiver, Transform>> ReceiversByEventName = new Dictionary<string, Dictionary<ICustomEventReceiver, Transform>>();

		// Token: 0x04000C7D RID: 3197
		private static readonly Dictionary<string, PlaylistController> PlaylistControllersByName = new Dictionary<string, PlaylistController>();

		// Token: 0x04000C7E RID: 3198
		private static readonly Dictionary<string, MasterAudio.SoundGroupRefillInfo> LastTimeSoundGroupPlayed = new Dictionary<string, MasterAudio.SoundGroupRefillInfo>();

		// Token: 0x04000C7F RID: 3199
		private static MasterAudio _instance;

		// Token: 0x04000C80 RID: 3200
		private static AudioSource _previewerInstance;

		// Token: 0x04000C81 RID: 3201
		private static Transform _audListenerTrans;

		// Token: 0x04000C82 RID: 3202
		private static float _repriTime = -1f;

		// Token: 0x04000C83 RID: 3203
		private static List<string> _groupsToRemove;

		// Token: 0x04000C84 RID: 3204
		private static string _prospectiveMAFolder = string.Empty;

		// Token: 0x04000C85 RID: 3205
		private static Transform _listenerTrans;

		// Token: 0x04000C86 RID: 3206
		private static YieldInstruction _innerLoopDelay;

		// Token: 0x04000C87 RID: 3207
		public static readonly List<MasterAudio.SoundGroupCommand> GroupCommandsWithNoGroupSelector = new List<MasterAudio.SoundGroupCommand>
		{
			MasterAudio.SoundGroupCommand.None,
			MasterAudio.SoundGroupCommand.PauseAllSoundsOfTransform,
			MasterAudio.SoundGroupCommand.StopAllSoundsOfTransform,
			MasterAudio.SoundGroupCommand.UnpauseAllSoundsOfTransform
		};

		// Token: 0x04000C88 RID: 3208
		public static readonly List<MasterAudio.SoundGroupCommand> GroupCommandsWithNoAllGroupSelector = new List<MasterAudio.SoundGroupCommand>
		{
			MasterAudio.SoundGroupCommand.None,
			MasterAudio.SoundGroupCommand.FadeOutSoundGroupOfTransform,
			MasterAudio.SoundGroupCommand.PauseSoundGroupOfTransform,
			MasterAudio.SoundGroupCommand.UnpauseSoundGroupOfTransform,
			MasterAudio.SoundGroupCommand.StopSoundGroupOfTransform
		};

		// Token: 0x0200023A RID: 570
		public enum AllMusicSpatialBlendType
		{
			// Token: 0x04000C8D RID: 3213
			ForceAllTo2D,
			// Token: 0x04000C8E RID: 3214
			ForceAllTo3D,
			// Token: 0x04000C8F RID: 3215
			ForceAllToCustom,
			// Token: 0x04000C90 RID: 3216
			AllowDifferentPerController
		}

		// Token: 0x0200023B RID: 571
		public enum AllMixerSpatialBlendType
		{
			// Token: 0x04000C92 RID: 3218
			ForceAllTo2D,
			// Token: 0x04000C93 RID: 3219
			ForceAllTo3D,
			// Token: 0x04000C94 RID: 3220
			ForceAllToCustom,
			// Token: 0x04000C95 RID: 3221
			AllowDifferentPerGroup
		}

		// Token: 0x0200023C RID: 572
		public enum ItemSpatialBlendType
		{
			// Token: 0x04000C97 RID: 3223
			ForceTo2D,
			// Token: 0x04000C98 RID: 3224
			ForceTo3D,
			// Token: 0x04000C99 RID: 3225
			ForceToCustom,
			// Token: 0x04000C9A RID: 3226
			UseCurveFromAudioSource
		}

		// Token: 0x0200023D RID: 573
		public enum InternetFileLoadStatus
		{
			// Token: 0x04000C9C RID: 3228
			Loading,
			// Token: 0x04000C9D RID: 3229
			Loaded,
			// Token: 0x04000C9E RID: 3230
			Failed
		}

		// Token: 0x0200023E RID: 574
		public enum MixerWidthMode
		{
			// Token: 0x04000CA0 RID: 3232
			Narrow,
			// Token: 0x04000CA1 RID: 3233
			Normal,
			// Token: 0x04000CA2 RID: 3234
			Wide
		}

		// Token: 0x0200023F RID: 575
		public enum CustomEventReceiveMode
		{
			// Token: 0x04000CA4 RID: 3236
			Always,
			// Token: 0x04000CA5 RID: 3237
			WhenDistanceLessThan,
			// Token: 0x04000CA6 RID: 3238
			WhenDistanceMoreThan,
			// Token: 0x04000CA7 RID: 3239
			Never
		}

		// Token: 0x02000240 RID: 576
		public enum AudioLocation
		{
			// Token: 0x04000CA9 RID: 3241
			Clip,
			// Token: 0x04000CAA RID: 3242
			ResourceFile,
			// Token: 0x04000CAB RID: 3243
			FileOnInternet
		}

		// Token: 0x02000241 RID: 577
		public enum BusCommand
		{
			// Token: 0x04000CAD RID: 3245
			None,
			// Token: 0x04000CAE RID: 3246
			FadeToVolume,
			// Token: 0x04000CAF RID: 3247
			Mute,
			// Token: 0x04000CB0 RID: 3248
			Pause,
			// Token: 0x04000CB1 RID: 3249
			Solo,
			// Token: 0x04000CB2 RID: 3250
			Unmute,
			// Token: 0x04000CB3 RID: 3251
			Unpause,
			// Token: 0x04000CB4 RID: 3252
			Unsolo,
			// Token: 0x04000CB5 RID: 3253
			Stop,
			// Token: 0x04000CB6 RID: 3254
			ChangeBusPitch,
			// Token: 0x04000CB7 RID: 3255
			ToggleMute
		}

		// Token: 0x02000242 RID: 578
		public enum DragGroupMode
		{
			// Token: 0x04000CB9 RID: 3257
			OneGroupPerClip,
			// Token: 0x04000CBA RID: 3258
			OneGroupWithVariations
		}

		// Token: 0x02000243 RID: 579
		public enum EventSoundFunctionType
		{
			// Token: 0x04000CBC RID: 3260
			PlaySound,
			// Token: 0x04000CBD RID: 3261
			GroupControl,
			// Token: 0x04000CBE RID: 3262
			BusControl,
			// Token: 0x04000CBF RID: 3263
			PlaylistControl,
			// Token: 0x04000CC0 RID: 3264
			CustomEventControl,
			// Token: 0x04000CC1 RID: 3265
			GlobalControl,
			// Token: 0x04000CC2 RID: 3266
			UnityMixerControl,
			// Token: 0x04000CC3 RID: 3267
			PersistentSettingsControl
		}

		// Token: 0x02000244 RID: 580
		public enum LanguageMode
		{
			// Token: 0x04000CC5 RID: 3269
			UseDeviceSetting,
			// Token: 0x04000CC6 RID: 3270
			SpecificLanguage,
			// Token: 0x04000CC7 RID: 3271
			DynamicallySet
		}

		// Token: 0x02000245 RID: 581
		public enum UnityMixerCommand
		{
			// Token: 0x04000CC9 RID: 3273
			None,
			// Token: 0x04000CCA RID: 3274
			TransitionToSnapshot,
			// Token: 0x04000CCB RID: 3275
			TransitionToSnapshotBlend
		}

		// Token: 0x02000246 RID: 582
		public enum PlaylistCommand
		{
			// Token: 0x04000CCD RID: 3277
			None,
			// Token: 0x04000CCE RID: 3278
			ChangePlaylist,
			// Token: 0x04000CCF RID: 3279
			FadeToVolume,
			// Token: 0x04000CD0 RID: 3280
			PlayClip,
			// Token: 0x04000CD1 RID: 3281
			PlayRandomSong,
			// Token: 0x04000CD2 RID: 3282
			PlayNextSong,
			// Token: 0x04000CD3 RID: 3283
			Pause,
			// Token: 0x04000CD4 RID: 3284
			Resume,
			// Token: 0x04000CD5 RID: 3285
			Stop,
			// Token: 0x04000CD6 RID: 3286
			Mute,
			// Token: 0x04000CD7 RID: 3287
			Unmute,
			// Token: 0x04000CD8 RID: 3288
			ToggleMute,
			// Token: 0x04000CD9 RID: 3289
			Restart,
			// Token: 0x04000CDA RID: 3290
			Start,
			// Token: 0x04000CDB RID: 3291
			StopLoopingCurrentSong
		}

		// Token: 0x02000247 RID: 583
		public enum CustomEventCommand
		{
			// Token: 0x04000CDD RID: 3293
			None,
			// Token: 0x04000CDE RID: 3294
			FireEvent
		}

		// Token: 0x02000248 RID: 584
		public enum GlobalCommand
		{
			// Token: 0x04000CE0 RID: 3296
			None,
			// Token: 0x04000CE1 RID: 3297
			PauseMixer,
			// Token: 0x04000CE2 RID: 3298
			UnpauseMixer,
			// Token: 0x04000CE3 RID: 3299
			StopMixer,
			// Token: 0x04000CE4 RID: 3300
			StopEverything,
			// Token: 0x04000CE5 RID: 3301
			PauseEverything,
			// Token: 0x04000CE6 RID: 3302
			UnpauseEverything,
			// Token: 0x04000CE7 RID: 3303
			MuteEverything,
			// Token: 0x04000CE8 RID: 3304
			UnmuteEverything,
			// Token: 0x04000CE9 RID: 3305
			SetMasterMixerVolume,
			// Token: 0x04000CEA RID: 3306
			SetMasterPlaylistVolume
		}

		// Token: 0x02000249 RID: 585
		public enum SoundGroupCommand
		{
			// Token: 0x04000CEC RID: 3308
			None,
			// Token: 0x04000CED RID: 3309
			FadeToVolume,
			// Token: 0x04000CEE RID: 3310
			FadeOutAllOfSound,
			// Token: 0x04000CEF RID: 3311
			Mute,
			// Token: 0x04000CF0 RID: 3312
			Pause,
			// Token: 0x04000CF1 RID: 3313
			Solo,
			// Token: 0x04000CF2 RID: 3314
			StopAllOfSound,
			// Token: 0x04000CF3 RID: 3315
			Unmute,
			// Token: 0x04000CF4 RID: 3316
			Unpause,
			// Token: 0x04000CF5 RID: 3317
			Unsolo,
			// Token: 0x04000CF6 RID: 3318
			StopAllSoundsOfTransform,
			// Token: 0x04000CF7 RID: 3319
			PauseAllSoundsOfTransform,
			// Token: 0x04000CF8 RID: 3320
			UnpauseAllSoundsOfTransform,
			// Token: 0x04000CF9 RID: 3321
			StopSoundGroupOfTransform,
			// Token: 0x04000CFA RID: 3322
			PauseSoundGroupOfTransform,
			// Token: 0x04000CFB RID: 3323
			UnpauseSoundGroupOfTransform,
			// Token: 0x04000CFC RID: 3324
			FadeOutSoundGroupOfTransform,
			// Token: 0x04000CFD RID: 3325
			RefillSoundGroupPool
		}

		// Token: 0x0200024A RID: 586
		public enum PersistentSettingsCommand
		{
			// Token: 0x04000CFF RID: 3327
			None,
			// Token: 0x04000D00 RID: 3328
			SetBusVolume,
			// Token: 0x04000D01 RID: 3329
			SetGroupVolume,
			// Token: 0x04000D02 RID: 3330
			SetMixerVolume,
			// Token: 0x04000D03 RID: 3331
			SetMusicVolume,
			// Token: 0x04000D04 RID: 3332
			MixerMuteToggle,
			// Token: 0x04000D05 RID: 3333
			MusicMuteToggle
		}

		// Token: 0x0200024B RID: 587
		public enum SongFadeInPosition
		{
			// Token: 0x04000D07 RID: 3335
			NewClipFromBeginning = 1,
			// Token: 0x04000D08 RID: 3336
			NewClipFromLastKnownPosition = 3,
			// Token: 0x04000D09 RID: 3337
			SynchronizeClips = 5
		}

		// Token: 0x0200024C RID: 588
		public enum SoundSpawnLocationMode
		{
			// Token: 0x04000D0B RID: 3339
			MasterAudioLocation,
			// Token: 0x04000D0C RID: 3340
			CallerLocation,
			// Token: 0x04000D0D RID: 3341
			AttachToCaller
		}

		// Token: 0x0200024D RID: 589
		public enum VariationCommand
		{
			// Token: 0x04000D0F RID: 3343
			None,
			// Token: 0x04000D10 RID: 3344
			Stop,
			// Token: 0x04000D11 RID: 3345
			Pause,
			// Token: 0x04000D12 RID: 3346
			Unpause
		}

		// Token: 0x0200024E RID: 590
		[Serializable]
		public class AudioGroupInfo
		{
			// Token: 0x060012AE RID: 4782 RVA: 0x000417F0 File Offset: 0x0003F9F0
			public AudioGroupInfo(List<MasterAudio.AudioInfo> sources, MasterAudioGroup groupScript)
			{
				this.Sources = sources;
				this.LastFramePlayed = -50;
				this.LastTimePlayed = -50f;
				this.Group = groupScript;
				this.PlayedForWarming = false;
			}

			// Token: 0x04000D13 RID: 3347
			public List<MasterAudio.AudioInfo> Sources;

			// Token: 0x04000D14 RID: 3348
			public int LastFramePlayed;

			// Token: 0x04000D15 RID: 3349
			public float LastTimePlayed;

			// Token: 0x04000D16 RID: 3350
			public MasterAudioGroup Group;

			// Token: 0x04000D17 RID: 3351
			public bool PlayedForWarming;
		}

		// Token: 0x0200024F RID: 591
		[Serializable]
		public class AudioInfo
		{
			// Token: 0x060012AF RID: 4783 RVA: 0x0004182C File Offset: 0x0003FA2C
			public AudioInfo(SoundGroupVariation variation, AudioSource source, float origVol)
			{
				this.Variation = variation;
				this.Source = source;
				this.OriginalVolume = origVol;
				this.LastPercentageVolume = 1f;
				this.LastRandomVolume = 0f;
			}

			// Token: 0x04000D18 RID: 3352
			public AudioSource Source;

			// Token: 0x04000D19 RID: 3353
			public float OriginalVolume;

			// Token: 0x04000D1A RID: 3354
			public float LastPercentageVolume;

			// Token: 0x04000D1B RID: 3355
			public float LastRandomVolume;

			// Token: 0x04000D1C RID: 3356
			public SoundGroupVariation Variation;
		}

		// Token: 0x02000250 RID: 592
		[Serializable]
		public class Playlist
		{
			// Token: 0x060012B0 RID: 4784 RVA: 0x00041860 File Offset: 0x0003FA60
			public Playlist()
			{
				this.MusicSettings = new List<MusicSetting>();
			}

			// Token: 0x04000D1D RID: 3357
			public bool isExpanded = true;

			// Token: 0x04000D1E RID: 3358
			public string playlistName = "new playlist";

			// Token: 0x04000D1F RID: 3359
			public MasterAudio.SongFadeInPosition songTransitionType = MasterAudio.SongFadeInPosition.NewClipFromBeginning;

			// Token: 0x04000D20 RID: 3360
			public List<MusicSetting> MusicSettings;

			// Token: 0x04000D21 RID: 3361
			public MasterAudio.AudioLocation bulkLocationMode;

			// Token: 0x04000D22 RID: 3362
			public MasterAudio.Playlist.CrossfadeTimeMode crossfadeMode;

			// Token: 0x04000D23 RID: 3363
			public float crossFadeTime = 1f;

			// Token: 0x04000D24 RID: 3364
			public bool fadeInFirstSong;

			// Token: 0x04000D25 RID: 3365
			public bool fadeOutLastSong;

			// Token: 0x04000D26 RID: 3366
			public bool resourceClipsAllLoadAsync = true;

			// Token: 0x02000251 RID: 593
			public enum CrossfadeTimeMode
			{
				// Token: 0x04000D28 RID: 3368
				UseMasterSetting,
				// Token: 0x04000D29 RID: 3369
				Override
			}
		}

		// Token: 0x02000252 RID: 594
		[Serializable]
		public class SoundGroupRefillInfo
		{
			// Token: 0x060012B1 RID: 4785 RVA: 0x000418AC File Offset: 0x0003FAAC
			public SoundGroupRefillInfo(float lastTimePlayed, float inactivePeriodSeconds)
			{
				this.LastTimePlayed = lastTimePlayed;
				this.InactivePeriodSeconds = inactivePeriodSeconds;
			}

			// Token: 0x04000D2A RID: 3370
			public float LastTimePlayed;

			// Token: 0x04000D2B RID: 3371
			public float InactivePeriodSeconds;
		}
	}
}
