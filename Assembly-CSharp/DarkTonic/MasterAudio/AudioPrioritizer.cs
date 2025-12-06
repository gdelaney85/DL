using System;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000237 RID: 567
	public static class AudioPrioritizer
	{
		// Token: 0x060011AE RID: 4526 RVA: 0x0003A324 File Offset: 0x00038524
		public static void Set2DSoundPriority(AudioSource audio)
		{
			audio.priority = 16;
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x0003A330 File Offset: 0x00038530
		public static void SetSoundGroupInitialPriority(AudioSource audio)
		{
			audio.priority = 128;
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x0003A340 File Offset: 0x00038540
		public static void SetPreviewPriority(AudioSource audio)
		{
			audio.priority = 0;
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x0003A34C File Offset: 0x0003854C
		public static void Set3DPriority(AudioSource audio, bool useClipAgePriority)
		{
			if (MasterAudio.AudioListenerTransform == null)
			{
				return;
			}
			float num = Vector3.Distance(audio.transform.position, MasterAudio.AudioListenerTransform.position);
			AudioRolloffMode rolloffMode = audio.rolloffMode;
			float num2;
			if (rolloffMode != AudioRolloffMode.Logarithmic)
			{
				if (rolloffMode != AudioRolloffMode.Linear)
				{
					num2 = Mathf.Lerp(audio.volume, 0f, Mathf.Max(0f, num - audio.minDistance) / (audio.maxDistance - audio.minDistance));
				}
				else
				{
					num2 = Mathf.Lerp(audio.volume, 0f, Mathf.Max(0f, num - audio.minDistance) / (audio.maxDistance - audio.minDistance));
				}
			}
			else
			{
				num2 = audio.volume / Mathf.Max(audio.minDistance, num - audio.minDistance);
			}
			if (useClipAgePriority && !audio.loop)
			{
				num2 = Mathf.Lerp(num2, num2 * 0.1f, AudioUtil.GetAudioPlayedPercentage(audio) * 0.01f);
			}
			audio.priority = (int)Mathf.Lerp(16f, 128f, Mathf.InverseLerp(1f, 0f, num2));
		}

		// Token: 0x04000C0A RID: 3082
		private const int MaxPriority = 0;

		// Token: 0x04000C0B RID: 3083
		private const int HighestPriority = 16;

		// Token: 0x04000C0C RID: 3084
		private const int LowestPriority = 128;
	}
}
