using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200067A RID: 1658
	[Tooltip("Enables/Disables an Animation on a GameObject.\nAnimation time is paused while disabled. Animation must also have a non zero weight to play.")]
	[ActionCategory(ActionCategory.Animation)]
	public class EnableAnimation : BaseAnimationAction
	{
		// Token: 0x060035AD RID: 13741 RVA: 0x000E9A1C File Offset: 0x000E7C1C
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
			this.enable = true;
			this.resetOnExit = false;
		}

		// Token: 0x060035AE RID: 13742 RVA: 0x000E9A50 File Offset: 0x000E7C50
		public override void OnEnter()
		{
			this.DoEnableAnimation(base.Fsm.GetOwnerDefaultTarget(this.gameObject));
			base.Finish();
		}

		// Token: 0x060035AF RID: 13743 RVA: 0x000E9A70 File Offset: 0x000E7C70
		private void DoEnableAnimation(GameObject go)
		{
			if (base.UpdateCache(go))
			{
				this.anim = base.animation[this.animName.Value];
				if (this.anim != null)
				{
					this.anim.enabled = this.enable.Value;
				}
			}
		}

		// Token: 0x060035B0 RID: 13744 RVA: 0x000E9ACC File Offset: 0x000E7CCC
		public override void OnExit()
		{
			if (this.resetOnExit.Value && this.anim != null)
			{
				this.anim.enabled = !this.enable.Value;
			}
		}

		// Token: 0x040026AB RID: 9899
		[CheckForComponent(typeof(Animation))]
		[RequiredField]
		[Tooltip("The GameObject playing the animation.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026AC RID: 9900
		[Tooltip("The name of the animation to enable/disable.")]
		[UIHint(UIHint.Animation)]
		[RequiredField]
		public FsmString animName;

		// Token: 0x040026AD RID: 9901
		[Tooltip("Set to True to enable, False to disable.")]
		[RequiredField]
		public FsmBool enable;

		// Token: 0x040026AE RID: 9902
		[Tooltip("Reset the initial enabled state when exiting the state.")]
		public FsmBool resetOnExit;

		// Token: 0x040026AF RID: 9903
		private AnimationState anim;
	}
}
