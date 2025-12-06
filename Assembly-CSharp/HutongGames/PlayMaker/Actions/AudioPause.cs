using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200062D RID: 1581
	[Tooltip("Pauses playing the Audio Clip played by an Audio Source component on a Game Object.")]
	[ActionCategory(ActionCategory.Audio)]
	public class AudioPause : FsmStateAction
	{
		// Token: 0x06003475 RID: 13429 RVA: 0x000E52B0 File Offset: 0x000E34B0
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x06003476 RID: 13430 RVA: 0x000E52BC File Offset: 0x000E34BC
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				AudioSource component = ownerDefaultTarget.GetComponent<AudioSource>();
				if (component != null)
				{
					component.Pause();
				}
			}
			base.Finish();
		}

		// Token: 0x04002570 RID: 9584
		[RequiredField]
		[Tooltip("The GameObject with an Audio Source component.")]
		[CheckForComponent(typeof(AudioSource))]
		public FsmOwnerDefault gameObject;
	}
}
