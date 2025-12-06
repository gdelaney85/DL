using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200083C RID: 2108
	[ActionCategory(ActionCategory.Animation)]
	[Tooltip("Stops all playing Animations on a Game Object. Optionally, specify a single Animation to Stop.")]
	public class StopAnimation : BaseAnimationAction
	{
		// Token: 0x06003D46 RID: 15686 RVA: 0x0010455C File Offset: 0x0010275C
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
		}

		// Token: 0x06003D47 RID: 15687 RVA: 0x0010456C File Offset: 0x0010276C
		public override void OnEnter()
		{
			this.DoStopAnimation();
			base.Finish();
		}

		// Token: 0x06003D48 RID: 15688 RVA: 0x0010457C File Offset: 0x0010277C
		private void DoStopAnimation()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			if (FsmString.IsNullOrEmpty(this.animName))
			{
				base.animation.Stop();
			}
			else
			{
				base.animation.Stop(this.animName.Value);
			}
		}

		// Token: 0x04002EE8 RID: 12008
		[CheckForComponent(typeof(Animation))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002EE9 RID: 12009
		[Tooltip("Leave empty to stop all playing animations.")]
		[UIHint(UIHint.Animation)]
		public FsmString animName;
	}
}
