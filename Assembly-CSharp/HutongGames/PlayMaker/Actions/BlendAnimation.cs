using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000635 RID: 1589
	[Tooltip("Blends an Animation towards a Target Weight over a specified Time.\nOptionally sends an Event when finished.")]
	[ActionCategory(ActionCategory.Animation)]
	public class BlendAnimation : BaseAnimationAction
	{
		// Token: 0x0600348E RID: 13454 RVA: 0x000E5944 File Offset: 0x000E3B44
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
			this.targetWeight = 1f;
			this.time = 0.3f;
			this.finishEvent = null;
		}

		// Token: 0x0600348F RID: 13455 RVA: 0x000E597C File Offset: 0x000E3B7C
		public override void OnEnter()
		{
			this.DoBlendAnimation((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
		}

		// Token: 0x06003490 RID: 13456 RVA: 0x000E59BC File Offset: 0x000E3BBC
		public override void OnUpdate()
		{
			if (DelayedEvent.WasSent(this.delayedFinishEvent))
			{
				base.Finish();
			}
		}

		// Token: 0x06003491 RID: 13457 RVA: 0x000E59D4 File Offset: 0x000E3BD4
		private void DoBlendAnimation(GameObject go)
		{
			if (go == null)
			{
				return;
			}
			Animation component = go.GetComponent<Animation>();
			if (component == null)
			{
				this.LogWarning("Missing Animation component on GameObject: " + go.name);
				base.Finish();
				return;
			}
			AnimationState animationState = component[this.animName.Value];
			if (animationState == null)
			{
				this.LogWarning("Missing animation: " + this.animName.Value);
				base.Finish();
				return;
			}
			float value = this.time.Value;
			component.Blend(this.animName.Value, this.targetWeight.Value, value);
			if (this.finishEvent != null)
			{
				this.delayedFinishEvent = base.Fsm.DelayedEvent(this.finishEvent, animationState.length);
			}
			else
			{
				base.Finish();
			}
		}

		// Token: 0x0400258B RID: 9611
		[Tooltip("The GameObject to animate.")]
		[CheckForComponent(typeof(Animation))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400258C RID: 9612
		[Tooltip("The name of the animation to blend.")]
		[UIHint(UIHint.Animation)]
		[RequiredField]
		public FsmString animName;

		// Token: 0x0400258D RID: 9613
		[Tooltip("Target weight to blend to.")]
		[HasFloatSlider(0f, 1f)]
		[RequiredField]
		public FsmFloat targetWeight;

		// Token: 0x0400258E RID: 9614
		[HasFloatSlider(0f, 5f)]
		[Tooltip("How long should the blend take.")]
		[RequiredField]
		public FsmFloat time;

		// Token: 0x0400258F RID: 9615
		[Tooltip("Event to send when the blend has finished.")]
		public FsmEvent finishEvent;

		// Token: 0x04002590 RID: 9616
		private DelayedEvent delayedFinishEvent;
	}
}
