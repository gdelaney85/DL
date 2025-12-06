using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C0 RID: 1984
	[ActionCategory(ActionCategory.Animation)]
	[Tooltip("Removes a mixing transform previously added with Add Mixing Transform. If transform has been added as recursive, then it will be removed as recursive. Once you remove all mixing transforms added to animation state all curves become animated again.")]
	public class RemoveMixingTransform : BaseAnimationAction
	{
		// Token: 0x06003B1A RID: 15130 RVA: 0x000FCF84 File Offset: 0x000FB184
		public override void Reset()
		{
			this.gameObject = null;
			this.animationName = string.Empty;
		}

		// Token: 0x06003B1B RID: 15131 RVA: 0x000FCFA0 File Offset: 0x000FB1A0
		public override void OnEnter()
		{
			this.DoRemoveMixingTransform();
			base.Finish();
		}

		// Token: 0x06003B1C RID: 15132 RVA: 0x000FCFB0 File Offset: 0x000FB1B0
		private void DoRemoveMixingTransform()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			AnimationState animationState = base.animation[this.animationName.Value];
			if (animationState == null)
			{
				return;
			}
			Transform mix = ownerDefaultTarget.transform.Find(this.transfrom.Value);
			animationState.AddMixingTransform(mix);
		}

		// Token: 0x04002CCA RID: 11466
		[Tooltip("The GameObject playing the animation.")]
		[RequiredField]
		[CheckForComponent(typeof(Animation))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002CCB RID: 11467
		[RequiredField]
		[Tooltip("The name of the animation.")]
		public FsmString animationName;

		// Token: 0x04002CCC RID: 11468
		[Tooltip("The mixing transform to remove. E.g., root/upper_body/left_shoulder")]
		[RequiredField]
		public FsmString transfrom;
	}
}
