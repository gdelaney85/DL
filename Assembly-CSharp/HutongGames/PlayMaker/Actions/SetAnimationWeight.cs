using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007DD RID: 2013
	[Tooltip("Sets the Blend Weight of an Animation. Check Every Frame to update the weight continuosly, e.g., if you're manipulating a variable that controls the weight.")]
	[ActionCategory(ActionCategory.Animation)]
	public class SetAnimationWeight : BaseAnimationAction
	{
		// Token: 0x06003B9E RID: 15262 RVA: 0x000FEE24 File Offset: 0x000FD024
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
			this.weight = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003B9F RID: 15263 RVA: 0x000FEE4C File Offset: 0x000FD04C
		public override void OnEnter()
		{
			this.DoSetAnimationWeight((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BA0 RID: 15264 RVA: 0x000FEE9C File Offset: 0x000FD09C
		public override void OnUpdate()
		{
			this.DoSetAnimationWeight((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
		}

		// Token: 0x06003BA1 RID: 15265 RVA: 0x000FEEDC File Offset: 0x000FD0DC
		private void DoSetAnimationWeight(GameObject go)
		{
			if (!base.UpdateCache(go))
			{
				return;
			}
			AnimationState animationState = base.animation[this.animName.Value];
			if (animationState == null)
			{
				this.LogWarning("Missing animation: " + this.animName.Value);
				return;
			}
			animationState.weight = this.weight.Value;
		}

		// Token: 0x04002D42 RID: 11586
		[CheckForComponent(typeof(Animation))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D43 RID: 11587
		[UIHint(UIHint.Animation)]
		[RequiredField]
		public FsmString animName;

		// Token: 0x04002D44 RID: 11588
		public FsmFloat weight = 1f;

		// Token: 0x04002D45 RID: 11589
		public bool everyFrame;
	}
}
