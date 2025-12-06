using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000238 RID: 568
	public static class AudioResourceOptimizer
	{
		// Token: 0x060011B3 RID: 4531 RVA: 0x0003A4B4 File Offset: 0x000386B4
		public static void ClearAudioClips()
		{
			AudioResourceOptimizer.AudioClipsByName.Clear();
			AudioResourceOptimizer.AudioResourceTargetsByName.Clear();
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x0003A4CC File Offset: 0x000386CC
		public static string GetLocalizedDynamicSoundGroupFileName(SystemLanguage localLanguage, bool useLocalization, string resourceFileName)
		{
			if (!useLocalization)
			{
				return resourceFileName;
			}
			if (MasterAudio.Instance != null)
			{
				return AudioResourceOptimizer.GetLocalizedFileName(useLocalization, resourceFileName);
			}
			return localLanguage.ToString() + "/" + resourceFileName;
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x0003A510 File Offset: 0x00038710
		public static string GetLocalizedFileName(bool useLocalization, string resourceFileName)
		{
			return (!useLocalization) ? resourceFileName : (AudioResourceOptimizer.SupportedLanguageFolder() + "/" + resourceFileName);
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x0003A530 File Offset: 0x00038730
		public static void AddTargetForClip(string clipName, AudioSource source)
		{
			if (!AudioResourceOptimizer.AudioResourceTargetsByName.ContainsKey(clipName))
			{
				AudioResourceOptimizer.AudioResourceTargetsByName.Add(clipName, new List<AudioSource>
				{
					source
				});
			}
			else
			{
				List<AudioSource> list = AudioResourceOptimizer.AudioResourceTargetsByName[clipName];
				AudioClip audioClip = null;
				for (int i = 0; i < list.Count; i++)
				{
					AudioClip clip = list[i].clip;
					if (!(clip == null))
					{
						audioClip = clip;
						break;
					}
				}
				if (audioClip != null)
				{
					source.clip = audioClip;
					SoundGroupVariation component = source.GetComponent<SoundGroupVariation>();
					if (component != null)
					{
						component.internetFileLoadStatus = MasterAudio.InternetFileLoadStatus.Loaded;
					}
				}
				list.Add(source);
			}
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x0003A5F0 File Offset: 0x000387F0
		private static string SupportedLanguageFolder()
		{
			if (!string.IsNullOrEmpty(AudioResourceOptimizer._supportedLanguageFolder))
			{
				return AudioResourceOptimizer._supportedLanguageFolder;
			}
			SystemLanguage systemLanguage = Application.systemLanguage;
			if (MasterAudio.Instance != null)
			{
				MasterAudio.LanguageMode langMode = MasterAudio.Instance.langMode;
				if (langMode != MasterAudio.LanguageMode.SpecificLanguage)
				{
					if (langMode == MasterAudio.LanguageMode.DynamicallySet)
					{
						systemLanguage = MasterAudio.DynamicLanguage;
					}
				}
				else
				{
					systemLanguage = MasterAudio.Instance.testLanguage;
				}
			}
			if (MasterAudio.Instance.supportedLanguages.Contains(systemLanguage))
			{
				AudioResourceOptimizer._supportedLanguageFolder = systemLanguage.ToString();
			}
			else
			{
				AudioResourceOptimizer._supportedLanguageFolder = MasterAudio.Instance.defaultLanguage.ToString();
			}
			return AudioResourceOptimizer._supportedLanguageFolder;
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x0003A6AC File Offset: 0x000388AC
		public static void ClearSupportLanguageFolder()
		{
			AudioResourceOptimizer._supportedLanguageFolder = string.Empty;
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x0003A6B8 File Offset: 0x000388B8
		public static AudioClip PopulateResourceSongToPlaylistController(string controllerName, string songResourceName, string playlistName)
		{
			AudioClip audioClip = Resources.Load(songResourceName) as AudioClip;
			if (audioClip == null)
			{
				MasterAudio.LogWarning(string.Concat(new string[]
				{
					"Resource file '",
					songResourceName,
					"' could not be located from Playlist '",
					playlistName,
					"'."
				}));
				return null;
			}
			if (!AudioUtil.AudioClipWillPreload(audioClip))
			{
				MasterAudio.LogWarning(string.Concat(new string[]
				{
					"Audio Clip for Resource file '",
					songResourceName,
					"' from Playlist '",
					playlistName,
					"' has 'Preload Audio Data' turned off, which can cause audio glitches. Resource files should always Preload Audio Data. Please turn it on."
				}));
			}
			AudioResourceOptimizer.FinishRecordingPlaylistClip(controllerName, audioClip);
			return audioClip;
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0003A754 File Offset: 0x00038954
		private static void FinishRecordingPlaylistClip(string controllerName, AudioClip resAudioClip)
		{
			List<AudioClip> list;
			if (!AudioResourceOptimizer.PlaylistClipsByPlaylistName.ContainsKey(controllerName))
			{
				list = new List<AudioClip>(5);
				AudioResourceOptimizer.PlaylistClipsByPlaylistName.Add(controllerName, list);
			}
			else
			{
				list = AudioResourceOptimizer.PlaylistClipsByPlaylistName[controllerName];
			}
			list.Add(resAudioClip);
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x0003A79C File Offset: 0x0003899C
		public static IEnumerator PopulateResourceSongToPlaylistControllerAsync(string songResourceName, string playlistName, PlaylistController controller, PlaylistController.AudioPlayType playType)
		{
			ResourceRequest asyncRes = Resources.LoadAsync(songResourceName, typeof(AudioClip));
			while (!asyncRes.isDone)
			{
				yield return MasterAudio.EndOfFrameDelay;
			}
			AudioClip resAudioClip = asyncRes.asset as AudioClip;
			if (resAudioClip == null)
			{
				MasterAudio.LogWarning(string.Concat(new string[]
				{
					"Resource file '",
					songResourceName,
					"' could not be located from Playlist '",
					playlistName,
					"'."
				}));
				yield break;
			}
			if (!AudioUtil.AudioClipWillPreload(resAudioClip))
			{
				MasterAudio.LogWarning(string.Concat(new string[]
				{
					"Audio Clip for Resource file '",
					songResourceName,
					"' from Playlist '",
					playlistName,
					"' has 'Preload Audio Data' turned off, which can cause audio glitches. Resource files should always Preload Audio Data. Please turn it on."
				}));
			}
			AudioResourceOptimizer.FinishRecordingPlaylistClip(controller.ControllerName, resAudioClip);
			controller.FinishLoadingNewSong(resAudioClip, playType);
			yield break;
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x0003A7E8 File Offset: 0x000389E8
		public static IEnumerator PopulateResourceSongToPlaylistControllerDownloadAsync(string songResourceName, string playlistName, PlaylistController controller, PlaylistController.AudioPlayType playType)
		{
			string assetBundleName = DownloadManager.Instance.AddBundleSuffix(songResourceName);
			yield return controller.StartCoroutine(DownloadManager.Instance.WaitDownload(assetBundleName));
			string error = DownloadManager.Instance.GetError(assetBundleName);
			if (error != null)
			{
				MasterAudio.LogWarning(string.Concat(new string[]
				{
					"Resource file '",
					songResourceName,
					"' could not be downloaded from Playlist '",
					playlistName,
					"'."
				}));
			}
			else
			{
				WWW www = DownloadManager.Instance.GetWWW(assetBundleName);
				if (www != null)
				{
					AssetBundle assetBundle = www.assetBundle;
					if (assetBundle != null)
					{
						AssetBundleRequest asyncRes = assetBundle.LoadAssetAsync(songResourceName, typeof(AudioClip));
						while (!asyncRes.isDone)
						{
							yield return MasterAudio.EndOfFrameDelay;
						}
						AudioClip resAudioClip = (!(assetBundle != null)) ? null : (asyncRes.asset as AudioClip);
						if (resAudioClip == null)
						{
							MasterAudio.LogWarning(string.Concat(new string[]
							{
								"Resource file '",
								songResourceName,
								"' could not be downloaded from Playlist '",
								playlistName,
								"'."
							}));
							DownloadManager.Instance.DisposeWWW(assetBundleName);
							yield break;
						}
						if (!AudioUtil.AudioClipWillPreload(resAudioClip))
						{
							MasterAudio.LogWarning(string.Concat(new string[]
							{
								"Audio Clip for Resource file '",
								songResourceName,
								"' from Playlist '",
								playlistName,
								"' has 'Preload Audio Data' turned off, which can cause audio glitches. Resource files should always Preload Audio Data. Please turn it on."
							}));
						}
						AudioResourceOptimizer.FinishRecordingPlaylistClip(controller.ControllerName, resAudioClip);
						controller.FinishLoadingNewSong(resAudioClip, playType);
						assetBundle.Unload(false);
					}
					else
					{
						MasterAudio.LogWarning(string.Concat(new string[]
						{
							"Resource file '",
							songResourceName,
							"' could not be downloaded from Playlist '",
							playlistName,
							"'."
						}));
					}
				}
				else
				{
					MasterAudio.LogWarning(string.Concat(new string[]
					{
						"Resource file '",
						songResourceName,
						"' could not be downloaded from Playlist '",
						playlistName,
						"'."
					}));
				}
			}
			DownloadManager.Instance.DisposeWWW(assetBundleName);
			yield break;
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x0003A834 File Offset: 0x00038A34
		public static IEnumerator PopulateSourceWithInternetFile(string fileUrl, SoundGroupVariation variation, Action successAction, Action failureAction)
		{
			if (AudioResourceOptimizer.AudioClipsByName.ContainsKey(fileUrl))
			{
				if (successAction != null)
				{
					successAction();
				}
				yield break;
			}
			if (AudioResourceOptimizer.InternetFilesStartedLoading.Contains(fileUrl))
			{
				yield break;
			}
			AudioResourceOptimizer.InternetFilesStartedLoading.Add(fileUrl);
			AudioClip internetClip;
			using (WWW fileRequest = new WWW(fileUrl))
			{
				yield return fileRequest;
				if (fileRequest.error != null)
				{
					if (string.IsNullOrEmpty(fileUrl))
					{
						MasterAudio.LogWarning("Internet file is EMPTY for a Variation of Sound Group '" + variation.ParentGroup.name + "' could not be loaded.");
					}
					else
					{
						MasterAudio.LogWarning(string.Concat(new string[]
						{
							"Internet file '",
							fileUrl,
							"' in a Variation of Sound Group '",
							variation.ParentGroup.name,
							"' could not be loaded. This can happen if the URL is incorrect or you are not online."
						}));
					}
					if (failureAction != null)
					{
						failureAction();
					}
					yield break;
				}
				internetClip = fileRequest.audioClip;
			}
			if (!AudioResourceOptimizer.AudioResourceTargetsByName.ContainsKey(fileUrl))
			{
				MasterAudio.LogError("No Audio Sources found to add Internet File '" + fileUrl + "' to.");
				if (failureAction != null)
				{
					failureAction();
				}
				yield break;
			}
			List<AudioSource> sources = AudioResourceOptimizer.AudioResourceTargetsByName[fileUrl];
			for (int i = 0; i < sources.Count; i++)
			{
				sources[i].clip = internetClip;
				SoundGroupVariation aVar = sources[i].GetComponent<SoundGroupVariation>();
				if (!(aVar == null))
				{
					aVar.internetFileLoadStatus = MasterAudio.InternetFileLoadStatus.Loaded;
				}
			}
			if (!AudioResourceOptimizer.AudioClipsByName.ContainsKey(fileUrl))
			{
				AudioResourceOptimizer.AudioClipsByName.Add(fileUrl, internetClip);
			}
			if (successAction != null)
			{
				successAction();
			}
			yield break;
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x0003A880 File Offset: 0x00038A80
		public static void RemoveLoadedInternetClip(string fileUrl)
		{
			if (!AudioResourceOptimizer.InternetFilesStartedLoading.Contains(fileUrl))
			{
				return;
			}
			AudioResourceOptimizer.InternetFilesStartedLoading.Remove(fileUrl);
			if (AudioResourceOptimizer.AudioResourceTargetsByName.ContainsKey(fileUrl))
			{
				List<AudioSource> list = AudioResourceOptimizer.AudioResourceTargetsByName[fileUrl];
				for (int i = 0; i < list.Count; i++)
				{
					UnityEngine.Object.Destroy(list[i].clip);
					list[i].clip = null;
				}
				AudioResourceOptimizer.AudioResourceTargetsByName.Remove(fileUrl);
			}
			if (AudioResourceOptimizer.AudioClipsByName.ContainsKey(fileUrl))
			{
				AudioResourceOptimizer.AudioClipsByName.Remove(fileUrl);
			}
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x0003A924 File Offset: 0x00038B24
		public static IEnumerator PopulateSourcesWithResourceClipAsync(string clipName, SoundGroupVariation variation, Action successAction, Action failureAction)
		{
			if (AudioResourceOptimizer.AudioClipsByName.ContainsKey(clipName))
			{
				if (successAction != null)
				{
					successAction();
				}
				yield break;
			}
			ResourceRequest asyncRes = Resources.LoadAsync(clipName, typeof(AudioClip));
			while (!asyncRes.isDone)
			{
				yield return MasterAudio.EndOfFrameDelay;
			}
			AudioClip resAudioClip = asyncRes.asset as AudioClip;
			if (resAudioClip == null)
			{
				MasterAudio.LogError("Resource file '" + clipName + "' could not be located.");
				if (failureAction != null)
				{
					failureAction();
				}
				yield break;
			}
			if (!AudioResourceOptimizer.AudioResourceTargetsByName.ContainsKey(clipName))
			{
				MasterAudio.LogError("No Audio Sources found to add Resource file '" + clipName + "'.");
				if (failureAction != null)
				{
					failureAction();
				}
				yield break;
			}
			if (!AudioUtil.AudioClipWillPreload(resAudioClip))
			{
				MasterAudio.LogWarning(string.Concat(new string[]
				{
					"Audio Clip for Resource file '",
					clipName,
					"' of Sound Group '",
					variation.ParentGroup.name,
					"' has 'Preload Audio Data' turned off, which can cause audio glitches. Resource files should always Preload Audio Data. Please turn it on."
				}));
			}
			List<AudioSource> sources = AudioResourceOptimizer.AudioResourceTargetsByName[clipName];
			for (int i = 0; i < sources.Count; i++)
			{
				sources[i].clip = resAudioClip;
			}
			if (!AudioResourceOptimizer.AudioClipsByName.ContainsKey(clipName))
			{
				AudioResourceOptimizer.AudioClipsByName.Add(clipName, resAudioClip);
			}
			if (successAction != null)
			{
				successAction();
			}
			yield break;
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x0003A970 File Offset: 0x00038B70
		public static void UnloadPlaylistSongIfUnused(string controllerName, AudioClip clipToRemove)
		{
			if (clipToRemove == null)
			{
				return;
			}
			if (!AudioResourceOptimizer.PlaylistClipsByPlaylistName.ContainsKey(controllerName))
			{
				return;
			}
			List<AudioClip> list = AudioResourceOptimizer.PlaylistClipsByPlaylistName[controllerName];
			if (!list.Contains(clipToRemove))
			{
				return;
			}
			list.Remove(clipToRemove);
			if (!list.Contains(clipToRemove))
			{
				Resources.UnloadAsset(clipToRemove);
			}
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x0003A9D0 File Offset: 0x00038BD0
		public static bool PopulateSourcesWithResourceClip(string clipName, SoundGroupVariation variation)
		{
			if (AudioResourceOptimizer.AudioClipsByName.ContainsKey(clipName))
			{
				return true;
			}
			AudioClip audioClip = Resources.Load(clipName) as AudioClip;
			if (audioClip == null)
			{
				MasterAudio.LogError("Resource file '" + clipName + "' could not be located.");
				return false;
			}
			if (!AudioResourceOptimizer.AudioResourceTargetsByName.ContainsKey(clipName))
			{
				MasterAudio.LogError("No Audio Sources found to add Resource file '" + clipName + "'.");
				return false;
			}
			List<AudioSource> list = AudioResourceOptimizer.AudioResourceTargetsByName[clipName];
			for (int i = 0; i < list.Count; i++)
			{
				list[i].clip = audioClip;
			}
			if (!AudioUtil.AudioClipWillPreload(audioClip))
			{
				MasterAudio.LogWarning(string.Concat(new string[]
				{
					"Audio Clip for Resource file '",
					clipName,
					"' of Sound Group '",
					variation.ParentGroup.name,
					"' has 'Preload Audio Data' turned off, which can cause audio glitches. Resource files should always Preload Audio Data. Please turn it on."
				}));
			}
			AudioResourceOptimizer.AudioClipsByName.Add(clipName, audioClip);
			return true;
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x0003AAC8 File Offset: 0x00038CC8
		public static void DeleteAudioSourceFromList(string clipName, AudioSource source)
		{
			if (!AudioResourceOptimizer.AudioResourceTargetsByName.ContainsKey(clipName))
			{
				MasterAudio.LogError("No Audio Sources found for Resource file '" + clipName + "'.");
				return;
			}
			List<AudioSource> list = AudioResourceOptimizer.AudioResourceTargetsByName[clipName];
			list.Remove(source);
			if (list.Count == 0)
			{
				AudioResourceOptimizer.AudioResourceTargetsByName.Remove(clipName);
			}
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x0003AB28 File Offset: 0x00038D28
		public static void UnloadClipIfUnused(string clipName)
		{
			if (!AudioResourceOptimizer.AudioClipsByName.ContainsKey(clipName))
			{
				return;
			}
			List<AudioSource> list = new List<AudioSource>();
			if (AudioResourceOptimizer.AudioResourceTargetsByName.ContainsKey(clipName))
			{
				list = AudioResourceOptimizer.AudioResourceTargetsByName[clipName];
				for (int i = 0; i < list.Count; i++)
				{
					AudioSource audioSource = list[i];
					SoundGroupVariation component = audioSource.GetComponent<SoundGroupVariation>();
					if (component.IsPlaying)
					{
						return;
					}
				}
			}
			AudioClip assetToUnload = AudioResourceOptimizer.AudioClipsByName[clipName];
			for (int j = 0; j < list.Count; j++)
			{
				list[j].clip = null;
			}
			AudioResourceOptimizer.AudioClipsByName.Remove(clipName);
			Resources.UnloadAsset(assetToUnload);
		}

		// Token: 0x04000C0D RID: 3085
		private static readonly Dictionary<string, List<AudioSource>> AudioResourceTargetsByName = new Dictionary<string, List<AudioSource>>();

		// Token: 0x04000C0E RID: 3086
		private static readonly Dictionary<string, AudioClip> AudioClipsByName = new Dictionary<string, AudioClip>();

		// Token: 0x04000C0F RID: 3087
		private static readonly Dictionary<string, List<AudioClip>> PlaylistClipsByPlaylistName = new Dictionary<string, List<AudioClip>>(5);

		// Token: 0x04000C10 RID: 3088
		private static readonly List<string> InternetFilesStartedLoading = new List<string>();

		// Token: 0x04000C11 RID: 3089
		private static string _supportedLanguageFolder = string.Empty;
	}
}
