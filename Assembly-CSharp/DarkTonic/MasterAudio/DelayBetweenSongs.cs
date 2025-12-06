using System;
using System.Collections;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x0200025D RID: 605
	public class DelayBetweenSongs : MonoBehaviour
	{
		// Token: 0x060012D8 RID: 4824 RVA: 0x00042094 File Offset: 0x00040294
		private void Start()
		{
			this._controller = PlaylistController.InstanceByName(this.playlistControllerName, true);
			this._controller.SongEnded += this.SongEnded;
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x000420C0 File Offset: 0x000402C0
		private void OnDisable()
		{
			this._controller.SongEnded -= this.SongEnded;
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x000420DC File Offset: 0x000402DC
		private void SongEnded(string songName)
		{
			base.StopAllCoroutines();
			base.StartCoroutine(this.PlaySongWithDelay());
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x000420F4 File Offset: 0x000402F4
		private IEnumerator PlaySongWithDelay()
		{
			float randomTime = UnityEngine.Random.Range(this.minTimeToWait, this.maxTimeToWait);
			if (MasterAudio.IgnoreTimeScale)
			{
				yield return base.StartCoroutine(CoroutineHelper.WaitForActualSeconds(randomTime));
			}
			else
			{
				yield return new WaitForSeconds(randomTime);
			}
			this._controller.PlayNextSong();
			yield break;
		}

		// Token: 0x04000D54 RID: 3412
		public float minTimeToWait = 1f;

		// Token: 0x04000D55 RID: 3413
		public float maxTimeToWait = 2f;

		// Token: 0x04000D56 RID: 3414
		public string playlistControllerName = "PlaylistControllerBass";

		// Token: 0x04000D57 RID: 3415
		private PlaylistController _controller;
	}
}
