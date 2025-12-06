using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005D5 RID: 1493
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Plays a state. This could be used to synchronize your animation with audio or synchronize an Animator over the network.")]
	public class AnimatorPlay : FsmStateAction
	{
		// Token: 0x060032F8 RID: 13048 RVA: 0x000DFC5C File Offset: 0x000DDE5C
		public override void Reset()
		{
			this.gameObject = null;
			this.stateName = null;
			this.layer = new FsmInt
			{
				UseVariable = true
			};
			this.normalizedTime = new FsmFloat
			{
				UseVariable = true
			};
			this.everyFrame = false;
		}

		// Token: 0x060032F9 RID: 13049 RVA: 0x000DFCA8 File Offset: 0x000DDEA8
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				base.Finish();
				return;
			}
			this._animator = ownerDefaultTarget.GetComponent<Animator>();
			this.DoAnimatorPlay();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060032FA RID: 13050 RVA: 0x000DFD00 File Offset: 0x000DDF00
		public override void OnUpdate()
		{
			this.DoAnimatorPlay();
		}

		// Token: 0x060032FB RID: 13051 RVA: 0x000DFD08 File Offset: 0x000DDF08
		private void DoAnimatorPlay()
		{
			if (this._animator != null)
			{
				int num = (!this.layer.IsNone) ? this.layer.Value : -1;
				float num2 = (!this.normalizedTime.IsNone) ? this.normalizedTime.Value : float.NegativeInfinity;
				this._animator.Play(this.stateName.Value, num, num2);
			}
		}

		// Token: 0x040023D8 RID: 9176
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023D9 RID: 9177
		[Tooltip("The name of the state that will be played.")]
		public FsmString stateName;

		// Token: 0x040023DA RID: 9178
		[Tooltip("The layer where the state is.")]
		public FsmInt layer;

		// Token: 0x040023DB RID: 9179
		[Tooltip("The normalized time at which the state will play")]
		public FsmFloat normalizedTime;

		// Token: 0x040023DC RID: 9180
		[Tooltip("Repeat every frame. Useful when using normalizedTime to manually control the animation.")]
		public bool everyFrame;

		// Token: 0x040023DD RID: 9181
		private Animator _animator;
	}
}
