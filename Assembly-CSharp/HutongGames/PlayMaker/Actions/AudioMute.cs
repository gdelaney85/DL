using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200062C RID: 1580
	[Tooltip("Mute/unmute the Audio Clip played by an Audio Source component on a Game Object.")]
	[ActionCategory(ActionCategory.Audio)]
	public class AudioMute : FsmStateAction
	{
		// Token: 0x06003472 RID: 13426 RVA: 0x000E5238 File Offset: 0x000E3438
		public override void Reset()
		{
			this.gameObject = null;
			this.mute = false;
		}

		// Token: 0x06003473 RID: 13427 RVA: 0x000E5250 File Offset: 0x000E3450
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				AudioSource component = ownerDefaultTarget.GetComponent<AudioSource>();
				if (component != null)
				{
					component.mute = this.mute.Value;
				}
			}
			base.Finish();
		}

		// Token: 0x0400256E RID: 9582
		[CheckForComponent(typeof(AudioSource))]
		[Tooltip("The GameObject with an Audio Source component.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400256F RID: 9583
		[RequiredField]
		[Tooltip("Check to mute, uncheck to unmute.")]
		public FsmBool mute;
	}
}
