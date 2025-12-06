using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005D6 RID: 1494
	[Tooltip("Sets the animator in playback mode.")]
	[ActionCategory(ActionCategory.Animator)]
	public class AnimatorStartPlayback : FsmStateAction
	{
		// Token: 0x060032FD RID: 13053 RVA: 0x000DFD90 File Offset: 0x000DDF90
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x060032FE RID: 13054 RVA: 0x000DFD9C File Offset: 0x000DDF9C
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
				component.StartPlayback();
			}
			base.Finish();
		}

		// Token: 0x040023DE RID: 9182
		[Tooltip("The target. An Animator component is required")]
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		public FsmOwnerDefault gameObject;
	}
}
