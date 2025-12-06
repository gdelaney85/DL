using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005D8 RID: 1496
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Stops the animator playback mode. When playback stops, the avatar resumes getting control from game logic")]
	public class AnimatorStopPlayback : FsmStateAction
	{
		// Token: 0x06003303 RID: 13059 RVA: 0x000DFE74 File Offset: 0x000DE074
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x000DFE80 File Offset: 0x000DE080
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				base.Finish();
				return;
			}
			Animator component = ownerDefaultTarget.GetComponent<Animator>();
			if (component != null)
			{
				component.StopPlayback();
			}
			base.Finish();
		}

		// Token: 0x040023E1 RID: 9185
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		[Tooltip("The target. An Animator component is required")]
		public FsmOwnerDefault gameObject;
	}
}
