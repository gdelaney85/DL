using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007DF RID: 2015
	[ActionCategory(ActionCategory.Audio)]
	[Tooltip("Sets looping on the AudioSource component on a Game Object.")]
	public class SetAudioLoop : ComponentAction<AudioSource>
	{
		// Token: 0x06003BA6 RID: 15270 RVA: 0x000FEFB4 File Offset: 0x000FD1B4
		public override void Reset()
		{
			this.gameObject = null;
			this.loop = false;
		}

		// Token: 0x06003BA7 RID: 15271 RVA: 0x000FEFCC File Offset: 0x000FD1CC
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.audio.loop = this.loop.Value;
			}
			base.Finish();
		}

		// Token: 0x04002D48 RID: 11592
		[CheckForComponent(typeof(AudioSource))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D49 RID: 11593
		public FsmBool loop;
	}
}
