using System;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x0200025A RID: 602
	public static class AudioUtil
	{
		// Token: 0x060012CA RID: 4810 RVA: 0x00041EB0 File Offset: 0x000400B0
		public static float FrameTime()
		{
			float deltaTime = Time.deltaTime;
			if (deltaTime == 0f)
			{
				return Time.fixedDeltaTime;
			}
			return deltaTime;
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x00041ED8 File Offset: 0x000400D8
		public static float GetSemitonesFromPitch(float pitch)
		{
			float result;
			if (pitch < 1f && pitch > 0f)
			{
				float f = 1f / pitch;
				result = Mathf.Log(f, 1.0594635f) * -1f;
			}
			else
			{
				result = Mathf.Log(pitch, 1.0594635f);
			}
			return result;
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x00041F28 File Offset: 0x00040128
		public static float GetPitchFromSemitones(float semitones)
		{
			if (semitones >= 0f)
			{
				return Mathf.Pow(1.0594635f, semitones);
			}
			return 1f / Mathf.Pow(1.0594635f, Mathf.Abs(semitones));
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x00041F64 File Offset: 0x00040164
		public static float GetDbFromFloatVolume(float vol)
		{
			return Mathf.Log10(vol) * 20f;
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x00041F74 File Offset: 0x00040174
		public static float GetFloatVolumeFromDb(float db)
		{
			return Mathf.Pow(10f, db / 20f);
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x00041F88 File Offset: 0x00040188
		public static float GetAudioPlayedPercentage(AudioSource source)
		{
			if (source.clip == null || source.time == 0f)
			{
				return 0f;
			}
			return source.time / source.clip.length * 100f;
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x00041FD8 File Offset: 0x000401D8
		public static bool IsAudioPaused(AudioSource source)
		{
			return !source.isPlaying && AudioUtil.GetAudioPlayedPercentage(source) > 0f;
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x00041FF8 File Offset: 0x000401F8
		public static void UnloadNonPreloadedAudioData(AudioClip clip)
		{
			if (clip != null && !clip.preloadAudioData)
			{
				clip.UnloadAudioData();
			}
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x00042018 File Offset: 0x00040218
		public static bool AudioClipWillPreload(AudioClip clip)
		{
			return clip.preloadAudioData;
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x00042020 File Offset: 0x00040220
		public static bool IsClipReadyToPlay(AudioClip clip)
		{
			return clip.loadType != AudioClipLoadType.Streaming;
		}

		// Token: 0x04000D53 RID: 3411
		private const float SemitonePitchChangeAmt = 1.0594635f;
	}
}
