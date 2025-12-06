using System;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000217 RID: 535
	[SerializeField]
	public class PlaySoundResult
	{
		// Token: 0x06001125 RID: 4389 RVA: 0x00037944 File Offset: 0x00035B44
		public PlaySoundResult()
		{
			this.SoundPlayed = false;
			this.SoundScheduled = false;
			this.ActingVariation = null;
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06001126 RID: 4390 RVA: 0x0003796C File Offset: 0x00035B6C
		// (set) Token: 0x06001127 RID: 4391 RVA: 0x00037974 File Offset: 0x00035B74
		public bool SoundPlayed { get; set; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06001128 RID: 4392 RVA: 0x00037980 File Offset: 0x00035B80
		// (set) Token: 0x06001129 RID: 4393 RVA: 0x00037988 File Offset: 0x00035B88
		public bool SoundScheduled { get; set; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600112A RID: 4394 RVA: 0x00037994 File Offset: 0x00035B94
		// (set) Token: 0x0600112B RID: 4395 RVA: 0x0003799C File Offset: 0x00035B9C
		public SoundGroupVariation ActingVariation { get; set; }
	}
}
