using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005D2 RID: 1490
	[Tooltip("Create a dynamic transition between the current state and the destination state.Both state as to be on the same layer. note: You cannot change the current state on a synchronized layer, you need to change it on the referenced layer.")]
	[ActionCategory(ActionCategory.Animator)]
	public class AnimatorCrossFade : FsmStateAction
	{
		// Token: 0x060032ED RID: 13037 RVA: 0x000DF8C0 File Offset: 0x000DDAC0
		public override void Reset()
		{
			this.gameObject = null;
			this.stateName = null;
			this.transitionDuration = 1f;
			this.layer = new FsmInt
			{
				UseVariable = true
			};
			this.normalizedTime = new FsmFloat
			{
				UseVariable = true
			};
		}

		// Token: 0x060032EE RID: 13038 RVA: 0x000DF914 File Offset: 0x000DDB14
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				base.Finish();
				return;
			}
			this._animator = ownerDefaultTarget.GetComponent<Animator>();
			if (this._animator != null)
			{
				int num = (!this.layer.IsNone) ? this.layer.Value : -1;
				float num2 = (!this.normalizedTime.IsNone) ? this.normalizedTime.Value : float.NegativeInfinity;
				this._animator.CrossFade(this.stateName.Value, this.transitionDuration.Value, num, num2);
			}
			base.Finish();
		}

		// Token: 0x040023C3 RID: 9155
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The target. An Animator component is required")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023C4 RID: 9156
		[Tooltip("The name of the state that will be played.")]
		public FsmString stateName;

		// Token: 0x040023C5 RID: 9157
		[Tooltip("The duration of the transition. Value is in source state normalized time.")]
		public FsmFloat transitionDuration;

		// Token: 0x040023C6 RID: 9158
		[Tooltip("Layer index containing the destination state. Leave to none to ignore")]
		public FsmInt layer;

		// Token: 0x040023C7 RID: 9159
		[Tooltip("Start time of the current destination state. Value is in source state normalized time, should be between 0 and 1.")]
		public FsmFloat normalizedTime;

		// Token: 0x040023C8 RID: 9160
		private Animator _animator;

		// Token: 0x040023C9 RID: 9161
		private int _paramID;
	}
}
