using System;
using DarkTonic.MasterAudio;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000798 RID: 1944
	[Tooltip("Play Sound with Master Audio")]
	[ActionCategory(ActionCategory.Audio)]
	public class PlaySoundMasterAudio : FsmStateAction
	{
		// Token: 0x06003A5B RID: 14939 RVA: 0x000FAAC8 File Offset: 0x000F8CC8
		public override void Reset()
		{
			this.nameAudio = new FsmString();
		}

		// Token: 0x06003A5C RID: 14940 RVA: 0x000FAAD8 File Offset: 0x000F8CD8
		public override void OnEnter()
		{
			MasterAudio.PlaySoundAndForget(this.nameAudio.Value, 1f, null, 0f, null);
			base.Finish();
		}

		// Token: 0x04002C22 RID: 11298
		[RequiredField]
		public FsmString nameAudio;
	}
}
