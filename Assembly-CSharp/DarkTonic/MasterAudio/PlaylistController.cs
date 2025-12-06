using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000260 RID: 608
	[RequireComponent(typeof(AudioSource))]
	[AudioScriptOrder(-80)]
	public class PlaylistController : MonoBehaviour
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060012E9 RID: 4841 RVA: 0x000428FC File Offset: 0x00040AFC
		// (remove) Token: 0x060012EA RID: 4842 RVA: 0x00042918 File Offset: 0x00040B18
		public event PlaylistController.SongChangedEventHandler SongChanged;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060012EB RID: 4843 RVA: 0x00042934 File Offset: 0x00040B34
		// (remove) Token: 0x060012EC RID: 4844 RVA: 0x00042950 File Offset: 0x00040B50
		public event PlaylistController.SongEndedEventHandler SongEnded;

		// Token: 0x060012ED RID: 4845 RVA: 0x0004296C File Offset: 0x00040B6C
		private void Awake()
		{
			base.useGUILayout = false;
			if (this.ControllerIsReady)
			{
				return;
			}
			this.ControllerIsReady = false;
			PlaylistController[] array = (PlaylistController[])UnityEngine.Object.FindObjectsOfType(typeof(PlaylistController));
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].ControllerName == this.ControllerName)
				{
					num++;
				}
			}
			if (num > 1)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				Debug.Log("More than one Playlist Controller prefab exists in this Scene with the same name. Destroying the one called '" + this.ControllerName + "'. You may wish to set up a Bootstrapper Scene so this does not occur.");
				return;
			}
			this._duckingMode = PlaylistController.AudioDuckingMode.NotDucking;
			this._currentSong = null;
			PlaylistController._songsPlayedFromPlaylist = 0;
			AudioSource[] components = base.GetComponents<AudioSource>();
			if (components.Length < 2)
			{
				Debug.LogError("This prefab should have exactly two Audio Source components. Please revert it.");
				return;
			}
			MasterAudio safeInstance = MasterAudio.SafeInstance;
			this._willPersist = (safeInstance != null && safeInstance.persistBetweenScenes);
			this._audio1 = components[0];
			this._audio2 = components[1];
			this._audio1.clip = null;
			this._audio2.clip = null;
			if (this._audio1.playOnAwake || this._audio2.playOnAwake)
			{
				Debug.LogWarning("One or more 'Play on Awake' checkboxes in the Audio Sources on Playlist Controller '" + base.name + "' are checked. These are not used in Master Audio. Make sure to uncheck them before hitting Play next time. For Playlist Controllers, use the similarly named checkbox 'Start Playlist on Awake' in the Playlist Controller's Inspector.");
			}
			this._activeAudio = this._audio1;
			this._transitioningAudio = this._audio2;
			this._audio1.outputAudioMixerGroup = this.mixerChannel;
			this._audio2.outputAudioMixerGroup = this.mixerChannel;
			this.SetSpatialBlend();
			this._curFadeMode = PlaylistController.FadeMode.None;
			this._fadeCompleteCallback = null;
			this._lostFocus = false;
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x00042B14 File Offset: 0x00040D14
		public void SetSpatialBlend()
		{
			if (MasterAudio.SafeInstance == null)
			{
				return;
			}
			switch (MasterAudio.Instance.musicSpatialBlendType)
			{
			case MasterAudio.AllMusicSpatialBlendType.ForceAllTo2D:
				this.SetAudioSpatialBlend(0f);
				break;
			case MasterAudio.AllMusicSpatialBlendType.ForceAllTo3D:
				this.SetAudioSpatialBlend(1f);
				break;
			case MasterAudio.AllMusicSpatialBlendType.ForceAllToCustom:
				this.SetAudioSpatialBlend(MasterAudio.Instance.musicSpatialBlend);
				break;
			case MasterAudio.AllMusicSpatialBlendType.AllowDifferentPerController:
				switch (this.spatialBlendType)
				{
				case MasterAudio.ItemSpatialBlendType.ForceTo2D:
					this.SetAudioSpatialBlend(0f);
					break;
				case MasterAudio.ItemSpatialBlendType.ForceTo3D:
					this.SetAudioSpatialBlend(1f);
					break;
				case MasterAudio.ItemSpatialBlendType.ForceToCustom:
					this.SetAudioSpatialBlend(this.spatialBlend);
					break;
				}
				break;
			}
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x00042BEC File Offset: 0x00040DEC
		private void SetAudiosIfEmpty()
		{
			AudioSource[] components = base.GetComponents<AudioSource>();
			this._audio1 = components[0];
			this._audio2 = components[1];
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x00042C14 File Offset: 0x00040E14
		private void SetAudioSpatialBlend(float blend)
		{
			if (this._audio1 == null)
			{
				this.SetAudiosIfEmpty();
			}
			this._audio1.spatialBlend = blend;
			this._audio2.spatialBlend = blend;
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x00042C48 File Offset: 0x00040E48
		private void Start()
		{
			if (this.ControllerIsReady)
			{
				return;
			}
			if (this.IsMuted)
			{
				this.MutePlaylist();
			}
			if (!string.IsNullOrEmpty(this.startPlaylistName) && this._currentPlaylist == null)
			{
				this.InitializePlaylist();
			}
			this.ControllerIsReady = true;
			if (this._currentPlaylist != null && this.startPlaylistOnAwake)
			{
				this.PlayNextOrRandom(PlaylistController.AudioPlayType.PlayNow);
			}
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x00042CB8 File Offset: 0x00040EB8
		private void CoUpdate()
		{
			if (this.CanSchedule && !this.CurrentPlaylistSource.loop && this._scheduledSongsByAudioSource.Count > 0 && this._scheduledSongsByAudioSource.ContainsKey(this._audioClip))
			{
				double num = this.CalculateNextTrackStartTime();
				double num2 = this._scheduledSongsByAudioSource[this._audioClip];
				if (num != num2)
				{
					this._audioClip.Stop();
					this.ScheduleClipPlay(num);
				}
			}
			if (this._curFadeMode != PlaylistController.FadeMode.GradualFade)
			{
				return;
			}
			if (this._activeAudio == null)
			{
				return;
			}
			float num3 = this._playlistVolume + this._slowFadeVolStep;
			if (this._slowFadeVolStep > 0f)
			{
				num3 = Math.Min(num3, this._slowFadeTargetVolume);
			}
			else
			{
				num3 = Math.Max(num3, this._slowFadeTargetVolume);
			}
			this._playlistVolume = num3;
			this.UpdateMasterVolume();
			if (num3 != this._slowFadeTargetVolume)
			{
				return;
			}
			if (MasterAudio.Instance.stopZeroVolumePlaylists && this._slowFadeTargetVolume == 0f)
			{
				this.StopPlaylist(false);
			}
			if (this._fadeCompleteCallback != null)
			{
				this._fadeCompleteCallback();
				this._fadeCompleteCallback = null;
			}
			this._curFadeMode = PlaylistController.FadeMode.None;
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x00042DFC File Offset: 0x00040FFC
		private void OnEnable()
		{
			PlaylistController._instances = null;
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x00042E04 File Offset: 0x00041004
		private void OnDisable()
		{
			PlaylistController._instances = null;
			if (this.ActiveAudioSource != null && this.ActiveAudioSource.clip != null && !this._willPersist)
			{
				this.StopPlaylist(false);
			}
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x00042E50 File Offset: 0x00041050
		private void OnApplicationPause(bool pauseStatus)
		{
			this._lostFocus = pauseStatus;
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x00042E5C File Offset: 0x0004105C
		private void Update()
		{
			this.CoUpdate();
			if (this._lostFocus)
			{
				return;
			}
			if (this.IsCrossFading)
			{
				if (this._activeAudio.volume >= this._activeAudioEndVolume)
				{
					this.CeaseAudioSource(this._transitioningAudio);
					this.IsCrossFading = false;
					if (this.CanSchedule && !this._nextSongScheduled)
					{
						this.PlayNextOrRandom(PlaylistController.AudioPlayType.Schedule);
					}
					this.SetDuckProperties();
				}
				float num = Math.Max(this.CrossFadeTime, 0.001f);
				float num2 = (Time.realtimeSinceStartup - this._crossFadeStartTime) / num;
				this._activeAudio.volume = num2 * this._activeAudioEndVolume;
				this._transitioningAudio.volume = this._transitioningAudioStartVolume * (1f - num2);
			}
			if (!this._activeAudio.loop && this._activeAudio.clip != null)
			{
				if (!this.IsAutoAdvance && !this._activeAudio.isPlaying)
				{
					this.CeaseAudioSource(this._activeAudio);
					return;
				}
				if (!AudioUtil.IsAudioPaused(this._activeAudio))
				{
					bool flag;
					if (!this._activeAudio.isPlaying)
					{
						flag = true;
					}
					else
					{
						float num3 = this._activeAudio.clip.length - this._activeAudio.time - this.CrossFadeTime * this._activeAudio.pitch;
						float num4 = Time.deltaTime * 2f * this._activeAudio.pitch;
						flag = (num3 <= num4);
					}
					if (flag)
					{
						if (this._currentPlaylist.fadeOutLastSong)
						{
							if (this.isShuffle)
							{
								if (this._clipsRemaining.Count == 0 || !this.IsAutoAdvance)
								{
									this.FadeOutPlaylist();
									return;
								}
							}
							else if (this._currentSequentialClipIndex >= this._currentPlaylist.MusicSettings.Count || this._currentPlaylist.MusicSettings.Count == 1 || !this.IsAutoAdvance)
							{
								this.FadeOutPlaylist();
								return;
							}
						}
						if (this.IsAutoAdvance && !this._nextSongRequested)
						{
							if (this.CanSchedule)
							{
								this.FadeInScheduledSong();
							}
							else
							{
								this.PlayNextOrRandom(PlaylistController.AudioPlayType.PlayNow);
							}
						}
					}
				}
			}
			if (this.IsCrossFading)
			{
				return;
			}
			this.AudioDucking();
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x000430BC File Offset: 0x000412BC
		public static PlaylistController InstanceByName(string playlistControllerName, bool errorIfNotFound = true)
		{
			PlaylistController playlistController = PlaylistController.Instances.Find((PlaylistController obj) => obj != null && obj.ControllerName == playlistControllerName);
			if (playlistController != null)
			{
				return playlistController;
			}
			if (errorIfNotFound)
			{
				Debug.LogError("Could not find Playlist Controller '" + playlistControllerName + "'.");
			}
			return null;
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x0004311C File Offset: 0x0004131C
		public void ClearQueue()
		{
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			this._queuedSongs.Clear();
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x00043140 File Offset: 0x00041340
		public void ToggleMutePlaylist()
		{
			if (Application.isPlaying && !this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			if (this.IsMuted)
			{
				this.UnmutePlaylist();
			}
			else
			{
				this.MutePlaylist();
			}
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x0004318C File Offset: 0x0004138C
		public void MutePlaylist()
		{
			this.PlaylistIsMuted = true;
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x00043198 File Offset: 0x00041398
		public void UnmutePlaylist()
		{
			this.PlaylistIsMuted = false;
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x000431A4 File Offset: 0x000413A4
		public void UpdateDuckedVolumeMultiplier()
		{
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			if (Application.isPlaying)
			{
				this.SetDuckProperties();
			}
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x000431D8 File Offset: 0x000413D8
		public void PausePlaylist()
		{
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			if (this._activeAudio == null || this._transitioningAudio == null)
			{
				return;
			}
			this._activeAudio.Pause();
			this._transitioningAudio.Pause();
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x00043234 File Offset: 0x00041434
		public bool ResumePlaylist()
		{
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return false;
			}
			if (this._activeAudio == null || this._transitioningAudio == null)
			{
				return false;
			}
			if (this._activeAudio.clip == null)
			{
				return false;
			}
			this._activeAudio.Play();
			this._transitioningAudio.Play();
			return true;
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x000432AC File Offset: 0x000414AC
		public void StopPlaylist(bool onlyFadingClip = false)
		{
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			if (!Application.isPlaying)
			{
				return;
			}
			this._currentSong = null;
			if (!onlyFadingClip)
			{
				this.CeaseAudioSource(this._activeAudio);
			}
			this.CeaseAudioSource(this._transitioningAudio);
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x00043300 File Offset: 0x00041500
		public void FadeToVolume(float targetVolume, float fadeTime, Action callback = null)
		{
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			if (fadeTime <= 0.1f)
			{
				this._playlistVolume = targetVolume;
				this.UpdateMasterVolume();
				this._curFadeMode = PlaylistController.FadeMode.None;
				return;
			}
			this._curFadeMode = PlaylistController.FadeMode.GradualFade;
			this._slowFadeTargetVolume = targetVolume;
			this._slowFadeVolStep = (this._slowFadeTargetVolume - this._playlistVolume) / (fadeTime / AudioUtil.FrameTime());
			this._fadeCompleteCallback = callback;
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x00043374 File Offset: 0x00041574
		public void PlayRandomSong()
		{
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			this.PlayARandomSong(PlaylistController.AudioPlayType.PlayNow, false);
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x00043394 File Offset: 0x00041594
		public void PlayARandomSong(PlaylistController.AudioPlayType playType, bool isMidsong)
		{
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			if (this._clipsRemaining.Count == 0)
			{
				Debug.LogWarning("There are no clips left in this Playlist. Turn on Loop Playlist if you want to loop the entire song selection.");
				return;
			}
			if (this.IsCrossFading && playType == PlaylistController.AudioPlayType.Schedule)
			{
				return;
			}
			if (isMidsong)
			{
				this._nextSongScheduled = false;
			}
			int num = UnityEngine.Random.Range(0, this._clipsRemaining.Count);
			int index = this._clipsRemaining[num];
			switch (playType)
			{
			case PlaylistController.AudioPlayType.PlayNow:
				this.RemoveRandomClip(num);
				break;
			case PlaylistController.AudioPlayType.Schedule:
				this._lastRandomClipIndex = num;
				break;
			case PlaylistController.AudioPlayType.AlreadyScheduled:
				if (this._lastRandomClipIndex >= 0)
				{
					this.RemoveRandomClip(this._lastRandomClipIndex);
				}
				break;
			}
			this.PlaySong(this._currentPlaylist.MusicSettings[index], playType);
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x00043478 File Offset: 0x00041678
		private void RemoveRandomClip(int randIndex)
		{
			this._clipsRemaining.RemoveAt(randIndex);
			if (this.loopPlaylist && this._clipsRemaining.Count == 0)
			{
				this.FillClips();
			}
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x000434A8 File Offset: 0x000416A8
		private void PlayFirstQueuedSong(PlaylistController.AudioPlayType playType)
		{
			if (this._queuedSongs.Count == 0)
			{
				Debug.LogWarning("There are zero queued songs in PlaylistController '" + this.ControllerName + "'. Cannot play first queued song.");
				return;
			}
			MusicSetting musicSetting = this._queuedSongs[0];
			this._queuedSongs.RemoveAt(0);
			this._currentSequentialClipIndex = musicSetting.songIndex;
			this.PlaySong(musicSetting, playType);
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x00043510 File Offset: 0x00041710
		public void PlayNextSong()
		{
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			this.PlayTheNextSong(PlaylistController.AudioPlayType.PlayNow, false);
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x00043530 File Offset: 0x00041730
		public void PlayTheNextSong(PlaylistController.AudioPlayType playType, bool isMidsong)
		{
			if (this._currentPlaylist == null)
			{
				return;
			}
			if (this.IsCrossFading && playType == PlaylistController.AudioPlayType.Schedule)
			{
				return;
			}
			if (playType != PlaylistController.AudioPlayType.AlreadyScheduled && PlaylistController._songsPlayedFromPlaylist > 0 && !this._nextSongScheduled)
			{
				this.AdvanceSongCounter();
			}
			if (this._currentSequentialClipIndex >= this._currentPlaylist.MusicSettings.Count)
			{
				Debug.LogWarning("There are no clips left in this Playlist. Turn on Loop Playlist if you want to loop the entire song selection.");
				return;
			}
			if (isMidsong)
			{
				this._nextSongScheduled = false;
			}
			this.PlaySong(this._currentPlaylist.MusicSettings[this._currentSequentialClipIndex], playType);
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x000435D0 File Offset: 0x000417D0
		private void AdvanceSongCounter()
		{
			this._currentSequentialClipIndex++;
			if (this._currentSequentialClipIndex < this._currentPlaylist.MusicSettings.Count)
			{
				return;
			}
			if (this.loopPlaylist)
			{
				this._currentSequentialClipIndex = 0;
			}
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x0004361C File Offset: 0x0004181C
		public void StopLoopingCurrentSong()
		{
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			if (this._currentPlaylist == null)
			{
				MasterAudio.LogNoPlaylist(this.ControllerName, "StopLoopingCurrentSong");
				return;
			}
			if (!this._activeAudio.isPlaying)
			{
				Debug.Log("No song is currently playing.");
				return;
			}
			this._activeAudio.loop = false;
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x00043684 File Offset: 0x00041884
		public void QueuePlaylistClip(string clipName)
		{
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			if (this._currentPlaylist == null)
			{
				MasterAudio.LogNoPlaylist(this.ControllerName, "QueuePlaylistClip");
				return;
			}
			if (!this._activeAudio.isPlaying)
			{
				this.TriggerPlaylistClip(clipName);
				return;
			}
			MusicSetting musicSetting = this._currentPlaylist.MusicSettings.Find(delegate(MusicSetting obj)
			{
				if (obj.audLocation == MasterAudio.AudioLocation.Clip)
				{
					return obj.clip != null && obj.clip.name == clipName;
				}
				return obj.resourceFileName == clipName;
			});
			if (musicSetting == null)
			{
				Debug.LogWarning(string.Concat(new string[]
				{
					"Could not find clip '",
					clipName,
					"' in current Playlist in '",
					this.ControllerName,
					"'."
				}));
				return;
			}
			this._activeAudio.loop = false;
			this._queuedSongs.Add(musicSetting);
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x00043764 File Offset: 0x00041964
		public bool TriggerPlaylistClip(string clipName)
		{
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return false;
			}
			if (this._currentPlaylist == null)
			{
				MasterAudio.LogNoPlaylist(this.ControllerName, "TriggerPlaylistClip");
				return false;
			}
			MusicSetting musicSetting = this._currentPlaylist.MusicSettings.Find((MusicSetting obj) => obj.alias == clipName);
			if (musicSetting == null)
			{
				musicSetting = this._currentPlaylist.MusicSettings.Find(delegate(MusicSetting obj)
				{
					if (obj.audLocation == MasterAudio.AudioLocation.Clip)
					{
						return obj.clip != null && obj.clip.name == clipName;
					}
					return obj.resourceFileName == clipName || obj.songName == clipName;
				});
			}
			if (musicSetting == null)
			{
				Debug.LogWarning(string.Concat(new string[]
				{
					"Could not find clip '",
					clipName,
					"' in current Playlist in '",
					this.ControllerName,
					"'."
				}));
				return false;
			}
			this._currentSequentialClipIndex = musicSetting.songIndex;
			this.PlaySong(musicSetting, PlaylistController.AudioPlayType.PlayNow);
			return true;
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x0004384C File Offset: 0x00041A4C
		public void DuckMusicForTime(float duckLength, float pitch, float duckedTimePercentage)
		{
			if (MasterAudio.IsWarming)
			{
				return;
			}
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			if (this.IsCrossFading)
			{
				return;
			}
			float num = duckLength / pitch;
			this._duckingMode = PlaylistController.AudioDuckingMode.SetToDuck;
			this._timeToStartUnducking = Time.realtimeSinceStartup + num * duckedTimePercentage;
			this._timeToFinishUnducking = Math.Max(Time.realtimeSinceStartup + num, this._timeToStartUnducking);
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x000438B8 File Offset: 0x00041AB8
		private void InitControllerIfNot()
		{
			if (this.ControllerIsReady)
			{
				return;
			}
			this.Awake();
			this.Start();
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x000438D4 File Offset: 0x00041AD4
		public void UpdateMasterVolume()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			this.InitControllerIfNot();
			if (this._activeAudio != null && this._currentSong != null && !this.IsCrossFading)
			{
				this._activeAudio.volume = this._currentSong.volume * this.PlaylistVolume;
			}
			if (this._currentSong != null)
			{
				this._activeAudioEndVolume = this._currentSong.volume * this.PlaylistVolume;
			}
			this.SetDuckProperties();
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x00043960 File Offset: 0x00041B60
		public void StartPlaylist(string playlistName)
		{
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			if (this._currentPlaylist != null && this._currentPlaylist.playlistName == playlistName)
			{
				this.RestartPlaylist();
			}
			else
			{
				this.ChangePlaylist(playlistName, true);
			}
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x000439B8 File Offset: 0x00041BB8
		public void ChangePlaylist(string playlistName, bool playFirstClip = true)
		{
			this.InitControllerIfNot();
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			if (this._currentPlaylist != null && this._currentPlaylist.playlistName == playlistName)
			{
				Debug.LogWarning("The Playlist '" + playlistName + "' is already loaded. Ignoring Change Playlist request.");
				return;
			}
			this.startPlaylistName = playlistName;
			this.FinishPlaylistInit(playFirstClip);
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x00043A28 File Offset: 0x00041C28
		private void FinishPlaylistInit(bool playFirstClip = true)
		{
			if (this.IsCrossFading)
			{
				this.StopPlaylist(true);
			}
			this.InitializePlaylist();
			if (!Application.isPlaying)
			{
				return;
			}
			this._queuedSongs.Clear();
			if (playFirstClip)
			{
				this.PlayNextOrRandom(PlaylistController.AudioPlayType.PlayNow);
			}
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x00043A70 File Offset: 0x00041C70
		public void RestartPlaylist()
		{
			if (!this.ControllerIsReady)
			{
				Debug.LogError("Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).");
				return;
			}
			this.FinishPlaylistInit(true);
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x00043A90 File Offset: 0x00041C90
		private void FadeOutPlaylist()
		{
			if (this._curFadeMode == PlaylistController.FadeMode.GradualFade)
			{
				return;
			}
			float volumeBeforeFade = this._playlistVolume;
			this.FadeToVolume(0f, this.CrossFadeTime, delegate
			{
				this.StopPlaylist(false);
				this._playlistVolume = volumeBeforeFade;
			});
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x00043AE0 File Offset: 0x00041CE0
		private void InitializePlaylist()
		{
			this.FillClips();
			PlaylistController._songsPlayedFromPlaylist = 0;
			this._currentSequentialClipIndex = 0;
			this._nextSongScheduled = false;
			this._lastRandomClipIndex = -1;
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x00043B04 File Offset: 0x00041D04
		private void PlayNextOrRandom(PlaylistController.AudioPlayType playType)
		{
			this._nextSongRequested = true;
			if (this._queuedSongs.Count > 0)
			{
				this.PlayFirstQueuedSong(playType);
			}
			else if (!this.isShuffle)
			{
				this.PlayTheNextSong(playType, false);
			}
			else
			{
				this.PlayARandomSong(playType, false);
			}
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x00043B58 File Offset: 0x00041D58
		private void FillClips()
		{
			this._clipsRemaining.Clear();
			if (this.startPlaylistName == "[No Playlist]")
			{
				return;
			}
			this._currentPlaylist = MasterAudio.GrabPlaylist(this.startPlaylistName, true);
			if (this._currentPlaylist == null)
			{
				return;
			}
			int i = 0;
			while (i < this._currentPlaylist.MusicSettings.Count)
			{
				MusicSetting musicSetting = this._currentPlaylist.MusicSettings[i];
				musicSetting.songIndex = i;
				if (musicSetting.audLocation != MasterAudio.AudioLocation.ResourceFile)
				{
					if (!(musicSetting.clip == null))
					{
						goto IL_9B;
					}
				}
				else if (!string.IsNullOrEmpty(musicSetting.resourceFileName))
				{
					goto IL_9B;
				}
				IL_A7:
				i++;
				continue;
				IL_9B:
				this._clipsRemaining.Add(i);
				goto IL_A7;
			}
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x00043C28 File Offset: 0x00041E28
		private void PlaySong(MusicSetting setting, PlaylistController.AudioPlayType playType)
		{
			this._newSongSetting = setting;
			if (this._activeAudio == null)
			{
				Debug.LogError("PlaylistController prefab is not in your scene. Cannot play a song.");
				return;
			}
			AudioClip audioClip = null;
			bool flag = playType == PlaylistController.AudioPlayType.PlayNow || playType == PlaylistController.AudioPlayType.AlreadyScheduled;
			if (flag && this._currentSong != null && !this.CanSchedule && this._currentSong.songChangedCustomEvent != string.Empty && this._currentSong.songChangedCustomEvent != "[None]")
			{
				MasterAudio.FireCustomEvent(this._currentSong.songChangedCustomEvent, this.Trans.position, true);
			}
			if (playType != PlaylistController.AudioPlayType.AlreadyScheduled)
			{
				MasterAudio.AudioLocation audLocation;
				if (this._activeAudio.clip != null)
				{
					string value = string.Empty;
					audLocation = setting.audLocation;
					if (audLocation != MasterAudio.AudioLocation.Clip)
					{
						if (audLocation == MasterAudio.AudioLocation.ResourceFile)
						{
							value = setting.resourceFileName;
						}
					}
					else if (setting.clip != null)
					{
						value = setting.clip.name;
					}
					if (string.IsNullOrEmpty(value))
					{
						Debug.LogWarning("The next song has no clip or Resource file assigned. Please fix  Ignoring song change request.");
						return;
					}
				}
				if (this._activeAudio.clip == null)
				{
					this._audioClip = this._activeAudio;
					this._transClip = this._transitioningAudio;
				}
				else if (this._transitioningAudio.clip == null)
				{
					this._audioClip = this._transitioningAudio;
					this._transClip = this._activeAudio;
				}
				else
				{
					this._audioClip = this._transitioningAudio;
					this._transClip = this._activeAudio;
				}
				if (setting.clip != null)
				{
					this._audioClip.clip = setting.clip;
					this._audioClip.pitch = setting.pitch;
				}
				this._audioClip.loop = this.SongShouldLoop(setting);
				audLocation = setting.audLocation;
				if (audLocation != MasterAudio.AudioLocation.Clip)
				{
					if (audLocation == MasterAudio.AudioLocation.ResourceFile)
					{
						if (MasterAudio.HasAsyncResourceLoaderFeature() && this.ShouldLoadAsync)
						{
							if (setting.download)
							{
								base.StartCoroutine(AudioResourceOptimizer.PopulateResourceSongToPlaylistControllerDownloadAsync(setting.resourceFileName, this.CurrentPlaylist.playlistName, this, playType));
							}
							else
							{
								base.StartCoroutine(AudioResourceOptimizer.PopulateResourceSongToPlaylistControllerAsync(setting.resourceFileName, this.CurrentPlaylist.playlistName, this, playType));
							}
						}
						else
						{
							audioClip = AudioResourceOptimizer.PopulateResourceSongToPlaylistController(this.ControllerName, setting.resourceFileName, this.CurrentPlaylist.playlistName);
							if (audioClip == null)
							{
								return;
							}
						}
					}
				}
				else
				{
					if (setting.clip == null)
					{
						MasterAudio.LogWarning("MasterAudio will not play empty Playlist clip for PlaylistController '" + this.ControllerName + "'.");
						return;
					}
					audioClip = setting.clip;
				}
			}
			else
			{
				this.FinishLoadingNewSong(null, PlaylistController.AudioPlayType.AlreadyScheduled);
			}
			if (audioClip != null)
			{
				this.FinishLoadingNewSong(audioClip, playType);
			}
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x00043F20 File Offset: 0x00042120
		public void FinishLoadingNewSong(AudioClip clipToPlay, PlaylistController.AudioPlayType playType)
		{
			this._nextSongRequested = false;
			bool flag = playType == PlaylistController.AudioPlayType.PlayNow || playType == PlaylistController.AudioPlayType.Schedule;
			bool flag2 = playType == PlaylistController.AudioPlayType.PlayNow || playType == PlaylistController.AudioPlayType.AlreadyScheduled;
			if (flag)
			{
				this._audioClip.clip = clipToPlay;
				this._audioClip.pitch = this._newSongSetting.pitch;
			}
			if (this._currentSong != null)
			{
				this._currentSong.lastKnownTimePoint = this._activeAudio.timeSamples;
			}
			if (flag2)
			{
				if (this.CrossFadeTime == 0f || this._transClip.clip == null)
				{
					this.CeaseAudioSource(this._transClip);
					this._audioClip.volume = this._newSongSetting.volume * this.PlaylistVolume;
					if (!this.ActiveAudioSource.isPlaying && this._currentPlaylist != null && this._currentPlaylist.fadeInFirstSong && this.CrossFadeTime > 0f)
					{
						this.CrossFadeNow(this._audioClip);
					}
				}
				else
				{
					this.CrossFadeNow(this._audioClip);
				}
				this.SetDuckProperties();
			}
			switch (playType)
			{
			case PlaylistController.AudioPlayType.PlayNow:
				this._audioClip.Play();
				PlaylistController._songsPlayedFromPlaylist++;
				break;
			case PlaylistController.AudioPlayType.Schedule:
			{
				double scheduledPlayTime = this.CalculateNextTrackStartTime();
				this.ScheduleClipPlay(scheduledPlayTime);
				this._nextSongScheduled = true;
				PlaylistController._songsPlayedFromPlaylist++;
				break;
			}
			case PlaylistController.AudioPlayType.AlreadyScheduled:
				this._nextSongScheduled = false;
				this.RemoveScheduledClip();
				break;
			}
			bool flag3 = false;
			if (this.syncGroupNum > 0 && this._currentPlaylist.songTransitionType == MasterAudio.SongFadeInPosition.SynchronizeClips)
			{
				PlaylistController playlistController = PlaylistController.Instances.Find((PlaylistController obj) => obj != this && obj.syncGroupNum == this.syncGroupNum && obj.ActiveAudioSource != null && obj.ActiveAudioSource.isPlaying);
				if (playlistController != null)
				{
					int timeSamples = playlistController._activeAudio.timeSamples;
					if (this._audioClip.clip != null && timeSamples < this._audioClip.clip.samples)
					{
						this._audioClip.timeSamples = timeSamples;
					}
					flag3 = true;
				}
			}
			if (this._currentPlaylist != null)
			{
				if (PlaylistController._songsPlayedFromPlaylist <= 1 && !flag3)
				{
					this._audioClip.timeSamples = 0;
				}
				else
				{
					switch (this._currentPlaylist.songTransitionType)
					{
					case MasterAudio.SongFadeInPosition.NewClipFromBeginning:
						this._audioClip.timeSamples = 0;
						break;
					case MasterAudio.SongFadeInPosition.NewClipFromLastKnownPosition:
					{
						MusicSetting musicSetting = this._currentPlaylist.MusicSettings.Find((MusicSetting obj) => obj == this._newSongSetting);
						if (musicSetting != null)
						{
							this._transitioningAudio.timeSamples = musicSetting.lastKnownTimePoint;
						}
						break;
					}
					case MasterAudio.SongFadeInPosition.SynchronizeClips:
						if (!flag3)
						{
							this._transitioningAudio.timeSamples = this._activeAudio.timeSamples;
						}
						break;
					}
				}
				if (this._currentPlaylist.songTransitionType == MasterAudio.SongFadeInPosition.NewClipFromBeginning && this._newSongSetting.customStartTime > 0f)
				{
					this._audioClip.timeSamples = (int)(this._newSongSetting.customStartTime * (float)this._audioClip.clip.frequency);
				}
			}
			if (flag2)
			{
				this._activeAudio = this._audioClip;
				this._transitioningAudio = this._transClip;
				if (this.songChangedCustomEvent != string.Empty && this.songChangedEventExpanded && this.songChangedCustomEvent != "[None]")
				{
					MasterAudio.FireCustomEvent(this.songChangedCustomEvent, this.Trans.position, true);
				}
				if (this.SongChanged != null)
				{
					string newSongName = string.Empty;
					if (this._audioClip != null)
					{
						newSongName = this._audioClip.clip.name;
					}
					this.SongChanged(newSongName);
				}
			}
			this._activeAudioEndVolume = this._newSongSetting.volume * this.PlaylistVolume;
			float volume = this._transitioningAudio.volume;
			if (this._currentSong != null)
			{
				volume = this._currentSong.volume;
			}
			this._transitioningAudioStartVolume = volume * this.PlaylistVolume;
			this._currentSong = this._newSongSetting;
			if (flag2 && this._currentSong.songStartedCustomEvent != string.Empty && this._currentSong.songStartedCustomEvent != "[None]")
			{
				MasterAudio.FireCustomEvent(this._currentSong.songStartedCustomEvent, this.Trans.position, true);
			}
			if (this.CanSchedule && playType != PlaylistController.AudioPlayType.Schedule)
			{
				this.ScheduleNextSong();
			}
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x000443D4 File Offset: 0x000425D4
		private void RemoveScheduledClip()
		{
			if (this._audioClip != null)
			{
				this._scheduledSongsByAudioSource.Remove(this._audioClip);
			}
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x000443FC File Offset: 0x000425FC
		private void ScheduleNextSong()
		{
			this.PlayNextOrRandom(PlaylistController.AudioPlayType.Schedule);
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x00044408 File Offset: 0x00042608
		private void FadeInScheduledSong()
		{
			this.PlayNextOrRandom(PlaylistController.AudioPlayType.AlreadyScheduled);
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x00044414 File Offset: 0x00042614
		private double CalculateNextTrackStartTime()
		{
			float num = (this._activeAudio.clip.length - this._activeAudio.time) / this._activeAudio.pitch - this.CrossFadeTime;
			return AudioSettings.dspTime + (double)num;
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x0004445C File Offset: 0x0004265C
		private void ScheduleClipPlay(double scheduledPlayTime)
		{
			this._audioClip.PlayScheduled(scheduledPlayTime);
			this.RemoveScheduledClip();
			this._scheduledSongsByAudioSource.Add(this._audioClip, scheduledPlayTime);
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x00044490 File Offset: 0x00042690
		private void CrossFadeNow(AudioSource audioClip)
		{
			audioClip.volume = 0f;
			this.IsCrossFading = true;
			this._duckingMode = PlaylistController.AudioDuckingMode.NotDucking;
			this._crossFadeStartTime = Time.realtimeSinceStartup;
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x000444C4 File Offset: 0x000426C4
		private void CeaseAudioSource(AudioSource source)
		{
			if (source == null)
			{
				return;
			}
			string text = (!(source.clip == null)) ? source.clip.name : string.Empty;
			source.Stop();
			AudioUtil.UnloadNonPreloadedAudioData(source.clip);
			AudioResourceOptimizer.UnloadPlaylistSongIfUnused(this.ControllerName, source.clip);
			source.clip = null;
			this.RemoveScheduledClip();
			if (!string.IsNullOrEmpty(text) && this.songEndedEventExpanded && this.songEndedCustomEvent != string.Empty && this.songEndedCustomEvent != "[None]")
			{
				MasterAudio.FireCustomEvent(this.songEndedCustomEvent, this.Trans.position, false);
			}
			if (this.SongEnded != null && !string.IsNullOrEmpty(text))
			{
				this.SongEnded(text);
			}
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x000445B0 File Offset: 0x000427B0
		private void SetDuckProperties()
		{
			this._originalMusicVolume = ((!(this._activeAudio == null)) ? this._activeAudio.volume : 1f);
			if (this._currentSong != null)
			{
				this._originalMusicVolume = this._currentSong.volume * this.PlaylistVolume;
			}
			this._initialDuckVolume = MasterAudio.Instance.DuckedVolumeMultiplier * this._originalMusicVolume;
			this._duckRange = this._originalMusicVolume - MasterAudio.Instance.DuckedVolumeMultiplier;
			this._duckingMode = PlaylistController.AudioDuckingMode.NotDucking;
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x00044644 File Offset: 0x00042844
		private void AudioDucking()
		{
			switch (this._duckingMode)
			{
			case PlaylistController.AudioDuckingMode.SetToDuck:
				this._activeAudio.volume = this._initialDuckVolume;
				this._duckingMode = PlaylistController.AudioDuckingMode.Ducked;
				break;
			case PlaylistController.AudioDuckingMode.Ducked:
				if (Time.realtimeSinceStartup >= this._timeToFinishUnducking)
				{
					this._activeAudio.volume = this._originalMusicVolume;
					this._duckingMode = PlaylistController.AudioDuckingMode.NotDucking;
				}
				else if (Time.realtimeSinceStartup >= this._timeToStartUnducking)
				{
					this._activeAudio.volume = this._initialDuckVolume + (Time.realtimeSinceStartup - this._timeToStartUnducking) / (this._timeToFinishUnducking - this._timeToStartUnducking) * this._duckRange;
				}
				break;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x00044708 File Offset: 0x00042908
		private bool SongIsNonAdvancible
		{
			get
			{
				return this.CurrentPlaylist != null && this.CurrentPlaylist.songTransitionType == MasterAudio.SongFadeInPosition.SynchronizeClips && this.CrossFadeTime > 0f;
			}
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x00044744 File Offset: 0x00042944
		private bool SongShouldLoop(MusicSetting setting)
		{
			return this._queuedSongs.Count <= 0 && (this.SongIsNonAdvancible || setting.isLoop);
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x00044778 File Offset: 0x00042978
		private bool ShouldLoadAsync
		{
			get
			{
				return MasterAudio.Instance.resourceClipsAllLoadAsync || this.CurrentPlaylist.resourceClipsAllLoadAsync;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06001324 RID: 4900 RVA: 0x00044798 File Offset: 0x00042998
		// (set) Token: 0x06001325 RID: 4901 RVA: 0x000447A0 File Offset: 0x000429A0
		public bool ControllerIsReady { get; private set; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06001326 RID: 4902 RVA: 0x000447AC File Offset: 0x000429AC
		public PlaylistController.PlaylistStates PlaylistState
		{
			get
			{
				if (this._activeAudio == null || this._transitioningAudio == null)
				{
					return PlaylistController.PlaylistStates.NotInScene;
				}
				if (!this.ActiveAudioSource.isPlaying)
				{
					if (this.ActiveAudioSource.time != 0f)
					{
						return PlaylistController.PlaylistStates.Paused;
					}
					return PlaylistController.PlaylistStates.Stopped;
				}
				else
				{
					if (this.IsCrossFading)
					{
						return PlaylistController.PlaylistStates.Crossfading;
					}
					return PlaylistController.PlaylistStates.Playing;
				}
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x00044814 File Offset: 0x00042A14
		public AudioSource ActiveAudioSource
		{
			get
			{
				if (this._activeAudio != null && this._activeAudio.clip == null)
				{
					return this._transitioningAudio;
				}
				return this._activeAudio;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06001328 RID: 4904 RVA: 0x00044858 File Offset: 0x00042A58
		// (set) Token: 0x06001329 RID: 4905 RVA: 0x000448BC File Offset: 0x00042ABC
		public static List<PlaylistController> Instances
		{
			get
			{
				if (PlaylistController._instances != null)
				{
					return PlaylistController._instances;
				}
				PlaylistController._instances = new List<PlaylistController>();
				UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(typeof(PlaylistController));
				for (int i = 0; i < array.Length; i++)
				{
					PlaylistController._instances.Add(array[i] as PlaylistController);
				}
				return PlaylistController._instances;
			}
			set
			{
				PlaylistController._instances = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600132A RID: 4906 RVA: 0x000448C4 File Offset: 0x00042AC4
		public GameObject PlaylistControllerGameObject
		{
			get
			{
				return this._go;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600132B RID: 4907 RVA: 0x000448CC File Offset: 0x00042ACC
		public AudioSource CurrentPlaylistSource
		{
			get
			{
				return this._activeAudio;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600132C RID: 4908 RVA: 0x000448D4 File Offset: 0x00042AD4
		public AudioClip CurrentPlaylistClip
		{
			get
			{
				if (this._activeAudio == null)
				{
					return null;
				}
				return this._activeAudio.clip;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600132D RID: 4909 RVA: 0x000448F4 File Offset: 0x00042AF4
		public AudioClip FadingPlaylistClip
		{
			get
			{
				if (!this.IsCrossFading)
				{
					return null;
				}
				if (this._transitioningAudio == null)
				{
					return null;
				}
				return this._transitioningAudio.clip;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600132E RID: 4910 RVA: 0x00044924 File Offset: 0x00042B24
		public AudioSource FadingSource
		{
			get
			{
				if (!this.IsCrossFading)
				{
					return null;
				}
				return this._transitioningAudio;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x0004493C File Offset: 0x00042B3C
		// (set) Token: 0x06001330 RID: 4912 RVA: 0x00044944 File Offset: 0x00042B44
		public bool IsCrossFading { get; private set; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06001331 RID: 4913 RVA: 0x00044950 File Offset: 0x00042B50
		public bool IsFading
		{
			get
			{
				return this.IsCrossFading || this._curFadeMode != PlaylistController.FadeMode.None;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06001332 RID: 4914 RVA: 0x0004496C File Offset: 0x00042B6C
		// (set) Token: 0x06001333 RID: 4915 RVA: 0x0004497C File Offset: 0x00042B7C
		public float PlaylistVolume
		{
			get
			{
				return MasterAudio.PlaylistMasterVolume * this._playlistVolume;
			}
			set
			{
				this._playlistVolume = value;
				this.UpdateMasterVolume();
			}
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x0004498C File Offset: 0x00042B8C
		public void RouteToMixerChannel(AudioMixerGroup group)
		{
			this._activeAudio.outputAudioMixerGroup = group;
			this._transitioningAudio.outputAudioMixerGroup = group;
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06001335 RID: 4917 RVA: 0x000449A8 File Offset: 0x00042BA8
		public MasterAudio.Playlist CurrentPlaylist
		{
			get
			{
				if (this._currentPlaylist != null || Time.realtimeSinceStartup - this._lastTimeMissingPlaylistLogged <= 2f)
				{
					return this._currentPlaylist;
				}
				Debug.LogWarning("Current Playlist is NULL. Subsequent calls will fail.");
				this._lastTimeMissingPlaylistLogged = Time.realtimeSinceStartup;
				return this._currentPlaylist;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x000449F8 File Offset: 0x00042BF8
		public bool HasPlaylist
		{
			get
			{
				return this._currentPlaylist != null;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06001337 RID: 4919 RVA: 0x00044A08 File Offset: 0x00042C08
		public string PlaylistName
		{
			get
			{
				if (this.CurrentPlaylist == null)
				{
					return string.Empty;
				}
				return this.CurrentPlaylist.playlistName;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06001338 RID: 4920 RVA: 0x00044A28 File Offset: 0x00042C28
		private bool IsMuted
		{
			get
			{
				return this.isMuted;
			}
		}

		// Token: 0x17000226 RID: 550
		// (set) Token: 0x06001339 RID: 4921 RVA: 0x00044A30 File Offset: 0x00042C30
		private bool PlaylistIsMuted
		{
			set
			{
				this.isMuted = value;
				if (Application.isPlaying)
				{
					if (this._activeAudio != null)
					{
						this._activeAudio.mute = value;
					}
					if (this._transitioningAudio != null)
					{
						this._transitioningAudio.mute = value;
					}
				}
				else
				{
					AudioSource[] components = base.GetComponents<AudioSource>();
					for (int i = 0; i < components.Length; i++)
					{
						components[i].mute = value;
					}
				}
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600133A RID: 4922 RVA: 0x00044AB4 File Offset: 0x00042CB4
		private float CrossFadeTime
		{
			get
			{
				if (this._currentPlaylist != null)
				{
					return (this._currentPlaylist.crossfadeMode != MasterAudio.Playlist.CrossfadeTimeMode.UseMasterSetting) ? this._currentPlaylist.crossFadeTime : MasterAudio.Instance.MasterCrossFadeTime;
				}
				return MasterAudio.Instance.MasterCrossFadeTime;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600133B RID: 4923 RVA: 0x00044B04 File Offset: 0x00042D04
		private bool IsAutoAdvance
		{
			get
			{
				return !this.SongIsNonAdvancible && this.isAutoAdvance;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x00044B1C File Offset: 0x00042D1C
		public GameObject GameObj
		{
			get
			{
				if (this._go != null)
				{
					return this._go;
				}
				this._go = base.gameObject;
				return this._go;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x00044B54 File Offset: 0x00042D54
		public string ControllerName
		{
			get
			{
				if (this._name != null)
				{
					return this._name;
				}
				this._name = this.GameObj.name;
				return this._name;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600133E RID: 4926 RVA: 0x00044B80 File Offset: 0x00042D80
		public bool CanSchedule
		{
			get
			{
				return MasterAudio.Instance.useGaplessPlaylists && this.IsAutoAdvance;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x00044B9C File Offset: 0x00042D9C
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

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06001340 RID: 4928 RVA: 0x00044BD4 File Offset: 0x00042DD4
		public int ClipsRemainingInCurrentPlaylist
		{
			get
			{
				return this._clipsRemaining.Count;
			}
		}

		// Token: 0x04000D78 RID: 3448
		private const string NotReadyMessage = "Playlist Controller is not initialized yet. It must call its own Awake & Start method before any other methods are called. If you have a script with an Awake or Start event that needs to call it, make sure PlaylistController.cs is set to execute first (Script Execution Order window in Unity).";

		// Token: 0x04000D79 RID: 3449
		public bool startPlaylistOnAwake = true;

		// Token: 0x04000D7A RID: 3450
		public bool isShuffle;

		// Token: 0x04000D7B RID: 3451
		public bool isAutoAdvance = true;

		// Token: 0x04000D7C RID: 3452
		public bool loopPlaylist = true;

		// Token: 0x04000D7D RID: 3453
		public float _playlistVolume = 1f;

		// Token: 0x04000D7E RID: 3454
		public bool isMuted;

		// Token: 0x04000D7F RID: 3455
		public string startPlaylistName = string.Empty;

		// Token: 0x04000D80 RID: 3456
		public int syncGroupNum = -1;

		// Token: 0x04000D81 RID: 3457
		public AudioMixerGroup mixerChannel;

		// Token: 0x04000D82 RID: 3458
		public MasterAudio.ItemSpatialBlendType spatialBlendType;

		// Token: 0x04000D83 RID: 3459
		public float spatialBlend;

		// Token: 0x04000D84 RID: 3460
		public bool songChangedEventExpanded;

		// Token: 0x04000D85 RID: 3461
		public string songChangedCustomEvent = string.Empty;

		// Token: 0x04000D86 RID: 3462
		public bool songEndedEventExpanded;

		// Token: 0x04000D87 RID: 3463
		public string songEndedCustomEvent = string.Empty;

		// Token: 0x04000D88 RID: 3464
		private AudioSource _activeAudio;

		// Token: 0x04000D89 RID: 3465
		private AudioSource _transitioningAudio;

		// Token: 0x04000D8A RID: 3466
		private float _activeAudioEndVolume;

		// Token: 0x04000D8B RID: 3467
		private float _transitioningAudioStartVolume;

		// Token: 0x04000D8C RID: 3468
		private float _crossFadeStartTime;

		// Token: 0x04000D8D RID: 3469
		private readonly List<int> _clipsRemaining = new List<int>(10);

		// Token: 0x04000D8E RID: 3470
		private int _currentSequentialClipIndex;

		// Token: 0x04000D8F RID: 3471
		private PlaylistController.AudioDuckingMode _duckingMode;

		// Token: 0x04000D90 RID: 3472
		private float _timeToStartUnducking;

		// Token: 0x04000D91 RID: 3473
		private float _timeToFinishUnducking;

		// Token: 0x04000D92 RID: 3474
		private float _originalMusicVolume;

		// Token: 0x04000D93 RID: 3475
		private float _initialDuckVolume;

		// Token: 0x04000D94 RID: 3476
		private float _duckRange;

		// Token: 0x04000D95 RID: 3477
		private MusicSetting _currentSong;

		// Token: 0x04000D96 RID: 3478
		private GameObject _go;

		// Token: 0x04000D97 RID: 3479
		private string _name;

		// Token: 0x04000D98 RID: 3480
		private PlaylistController.FadeMode _curFadeMode;

		// Token: 0x04000D99 RID: 3481
		private float _slowFadeTargetVolume;

		// Token: 0x04000D9A RID: 3482
		private float _slowFadeVolStep;

		// Token: 0x04000D9B RID: 3483
		private MasterAudio.Playlist _currentPlaylist;

		// Token: 0x04000D9C RID: 3484
		private float _lastTimeMissingPlaylistLogged = -5f;

		// Token: 0x04000D9D RID: 3485
		private Action _fadeCompleteCallback;

		// Token: 0x04000D9E RID: 3486
		private readonly List<MusicSetting> _queuedSongs = new List<MusicSetting>(5);

		// Token: 0x04000D9F RID: 3487
		private bool _lostFocus;

		// Token: 0x04000DA0 RID: 3488
		private AudioSource _audioClip;

		// Token: 0x04000DA1 RID: 3489
		private AudioSource _transClip;

		// Token: 0x04000DA2 RID: 3490
		private MusicSetting _newSongSetting;

		// Token: 0x04000DA3 RID: 3491
		private bool _nextSongRequested;

		// Token: 0x04000DA4 RID: 3492
		private bool _nextSongScheduled;

		// Token: 0x04000DA5 RID: 3493
		private int _lastRandomClipIndex = -1;

		// Token: 0x04000DA6 RID: 3494
		private readonly Dictionary<AudioSource, double> _scheduledSongsByAudioSource = new Dictionary<AudioSource, double>(2);

		// Token: 0x04000DA7 RID: 3495
		private static List<PlaylistController> _instances;

		// Token: 0x04000DA8 RID: 3496
		private static int _songsPlayedFromPlaylist;

		// Token: 0x04000DA9 RID: 3497
		private AudioSource _audio1;

		// Token: 0x04000DAA RID: 3498
		private AudioSource _audio2;

		// Token: 0x04000DAB RID: 3499
		private Transform _trans;

		// Token: 0x04000DAC RID: 3500
		private bool _willPersist;

		// Token: 0x02000261 RID: 609
		public enum AudioPlayType
		{
			// Token: 0x04000DB2 RID: 3506
			PlayNow,
			// Token: 0x04000DB3 RID: 3507
			Schedule,
			// Token: 0x04000DB4 RID: 3508
			AlreadyScheduled
		}

		// Token: 0x02000262 RID: 610
		public enum PlaylistStates
		{
			// Token: 0x04000DB6 RID: 3510
			NotInScene,
			// Token: 0x04000DB7 RID: 3511
			Stopped,
			// Token: 0x04000DB8 RID: 3512
			Playing,
			// Token: 0x04000DB9 RID: 3513
			Paused,
			// Token: 0x04000DBA RID: 3514
			Crossfading
		}

		// Token: 0x02000263 RID: 611
		public enum FadeMode
		{
			// Token: 0x04000DBC RID: 3516
			None,
			// Token: 0x04000DBD RID: 3517
			GradualFade
		}

		// Token: 0x02000264 RID: 612
		public enum AudioDuckingMode
		{
			// Token: 0x04000DBF RID: 3519
			NotDucking,
			// Token: 0x04000DC0 RID: 3520
			SetToDuck,
			// Token: 0x04000DC1 RID: 3521
			Ducked
		}

		// Token: 0x02000E22 RID: 3618
		// (Invoke) Token: 0x06006E46 RID: 28230
		public delegate void SongChangedEventHandler(string newSongName);

		// Token: 0x02000E23 RID: 3619
		// (Invoke) Token: 0x06006E4A RID: 28234
		public delegate void SongEndedEventHandler(string songName);
	}
}
