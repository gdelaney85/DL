using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007DC RID: 2012
	[ActionCategory(ActionCategory.Animation)]
	[Tooltip("Sets the current Time of an Animation, Normalize time means 0 (start) to 1 (end); useful if you don't care about the exact time. Check Every Frame to update the time continuosly.")]
	public class SetAnimationTime : BaseAnimationAction
	{
		// Token: 0x06003B99 RID: 15257 RVA: 0x000FEC9C File Offset: 0x000FCE9C
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
			this.time = null;
			this.normalized = false;
			this.everyFrame = false;
		}

		// Token: 0x06003B9A RID: 15258 RVA: 0x000FECC4 File Offset: 0x000FCEC4
		public override void OnEnter()
		{
			this.DoSetAnimationTime((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003B9B RID: 15259 RVA: 0x000FED14 File Offset: 0x000FCF14
		public override void OnUpdate()
		{
			this.DoSetAnimationTime((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
		}

		// Token: 0x06003B9C RID: 15260 RVA: 0x000FED54 File Offset: 0x000FCF54
		private void DoSetAnimationTime(GameObject go)
		{
			if (!base.UpdateCache(go))
			{
				return;
			}
			base.animation.Play(this.animName.Value);
			AnimationState animationState = base.animation[this.animName.Value];
			if (animationState == null)
			{
				this.LogWarning("Missing animation: " + this.animName.Value);
				return;
			}
			if (this.normalized)
			{
				animationState.normalizedTime = this.time.Value;
			}
			else
			{
				animationState.time = this.time.Value;
			}
			if (this.everyFrame)
			{
				animationState.speed = 0f;
			}
		}

		// Token: 0x04002D3D RID: 11581
		[RequiredField]
		[CheckForComponent(typeof(Animation))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D3E RID: 11582
		[UIHint(UIHint.Animation)]
		[RequiredField]
		public FsmString animName;

		// Token: 0x04002D3F RID: 11583
		public FsmFloat time;

		// Token: 0x04002D40 RID: 11584
		public bool normalized;

		// Token: 0x04002D41 RID: 11585
		public bool everyFrame;
	}
}
