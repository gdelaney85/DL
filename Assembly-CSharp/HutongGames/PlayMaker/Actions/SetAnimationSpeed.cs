using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007DB RID: 2011
	[Tooltip("Sets the Speed of an Animation. Check Every Frame to update the animation time continuosly, e.g., if you're manipulating a variable that controls animation speed.")]
	[ActionCategory(ActionCategory.Animation)]
	public class SetAnimationSpeed : BaseAnimationAction
	{
		// Token: 0x06003B94 RID: 15252 RVA: 0x000FEB70 File Offset: 0x000FCD70
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
			this.speed = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003B95 RID: 15253 RVA: 0x000FEB98 File Offset: 0x000FCD98
		public override void OnEnter()
		{
			this.DoSetAnimationSpeed((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003B96 RID: 15254 RVA: 0x000FEBE8 File Offset: 0x000FCDE8
		public override void OnUpdate()
		{
			this.DoSetAnimationSpeed((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
		}

		// Token: 0x06003B97 RID: 15255 RVA: 0x000FEC28 File Offset: 0x000FCE28
		private void DoSetAnimationSpeed(GameObject go)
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
			animationState.speed = this.speed.Value;
		}

		// Token: 0x04002D39 RID: 11577
		[RequiredField]
		[CheckForComponent(typeof(Animation))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D3A RID: 11578
		[UIHint(UIHint.Animation)]
		[RequiredField]
		public FsmString animName;

		// Token: 0x04002D3B RID: 11579
		public FsmFloat speed = 1f;

		// Token: 0x04002D3C RID: 11580
		public bool everyFrame;
	}
}
