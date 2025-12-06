using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000B9A RID: 2970
public static class DLMasterAudioHelper
{
	// Token: 0x06005963 RID: 22883 RVA: 0x00196A3C File Offset: 0x00194C3C
	public static IEnumerator ChangePlaylistTo(string playList, float timeToFadeIn, float timeToFadeOut, float finalVolume)
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, timeToFadeIn);
		yield return new WaitForSeconds(timeToFadeIn);
		MasterAudio.StopAllPlaylists();
		MasterAudio.StartPlaylist(playList);
		MasterAudio.FadeAllPlaylistsToVolume(finalVolume, timeToFadeOut);
		yield break;
	}

	// Token: 0x04004AD8 RID: 19160
	public const string SoundUnlocKBoss = "UIUnlockBoss";
}
