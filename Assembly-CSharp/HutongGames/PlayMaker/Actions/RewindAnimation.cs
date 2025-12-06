using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C4 RID: 1988
	[Tooltip("Rewinds the named animation.")]
	[ActionCategory(ActionCategory.Animation)]
	public class RewindAnimation : BaseAnimationAction
	{
		// Token: 0x06003B25 RID: 15141 RVA: 0x000FD09C File Offset: 0x000FB29C
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
		}

		// Token: 0x06003B26 RID: 15142 RVA: 0x000FD0AC File Offset: 0x000FB2AC
		public override void OnEnter()
		{
			this.DoRewindAnimation();
			base.Finish();
		}

		// Token: 0x06003B27 RID: 15143 RVA: 0x000FD0BC File Offset: 0x000FB2BC
		private void DoRewindAnimation()
		{
			if (string.IsNullOrEmpty(this.animName.Value))
			{
				return;
			}
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.animation.Rewind(this.animName.Value);
			}
		}

		// Token: 0x04002CCD RID: 11469
		[CheckForComponent(typeof(Animation))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002CCE RID: 11470
		[UIHint(UIHint.Animation)]
		public FsmString animName;
	}
}
