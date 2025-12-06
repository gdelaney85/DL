using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B4 RID: 1972
	[ActionCategory(ActionCategory.Quaternion)]
	[Tooltip("Use a low pass filter to reduce the influence of sudden changes in a quaternion Variable.")]
	public class QuaternionLowPassFilter : QuaternionBaseAction
	{
		// Token: 0x06003ADD RID: 15069 RVA: 0x000FBE38 File Offset: 0x000FA038
		public override void Reset()
		{
			this.quaternionVariable = null;
			this.filteringFactor = 0.1f;
			this.everyFrame = true;
			this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
		}

		// Token: 0x06003ADE RID: 15070 RVA: 0x000FBE60 File Offset: 0x000FA060
		public override void OnEnter()
		{
			this.filteredQuaternion = new Quaternion(this.quaternionVariable.Value.x, this.quaternionVariable.Value.y, this.quaternionVariable.Value.z, this.quaternionVariable.Value.w);
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003ADF RID: 15071 RVA: 0x000FBED8 File Offset: 0x000FA0D8
		public override void OnUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.Update)
			{
				this.DoQuatLowPassFilter();
			}
		}

		// Token: 0x06003AE0 RID: 15072 RVA: 0x000FBEEC File Offset: 0x000FA0EC
		public override void OnLateUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.LateUpdate)
			{
				this.DoQuatLowPassFilter();
			}
		}

		// Token: 0x06003AE1 RID: 15073 RVA: 0x000FBF00 File Offset: 0x000FA100
		public override void OnFixedUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.FixedUpdate)
			{
				this.DoQuatLowPassFilter();
			}
		}

		// Token: 0x06003AE2 RID: 15074 RVA: 0x000FBF14 File Offset: 0x000FA114
		private void DoQuatLowPassFilter()
		{
			this.filteredQuaternion.x = this.quaternionVariable.Value.x * this.filteringFactor.Value + this.filteredQuaternion.x * (1f - this.filteringFactor.Value);
			this.filteredQuaternion.y = this.quaternionVariable.Value.y * this.filteringFactor.Value + this.filteredQuaternion.y * (1f - this.filteringFactor.Value);
			this.filteredQuaternion.z = this.quaternionVariable.Value.z * this.filteringFactor.Value + this.filteredQuaternion.z * (1f - this.filteringFactor.Value);
			this.filteredQuaternion.w = this.quaternionVariable.Value.w * this.filteringFactor.Value + this.filteredQuaternion.w * (1f - this.filteringFactor.Value);
			this.quaternionVariable.Value = new Quaternion(this.filteredQuaternion.x, this.filteredQuaternion.y, this.filteredQuaternion.z, this.filteredQuaternion.w);
		}

		// Token: 0x04002C7A RID: 11386
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("quaternion Variable to filter. Should generally come from some constantly updated input")]
		public FsmQuaternion quaternionVariable;

		// Token: 0x04002C7B RID: 11387
		[Tooltip("Determines how much influence new changes have. E.g., 0.1 keeps 10 percent of the unfiltered quaternion and 90 percent of the previously filtered value.")]
		public FsmFloat filteringFactor;

		// Token: 0x04002C7C RID: 11388
		private Quaternion filteredQuaternion;
	}
}
