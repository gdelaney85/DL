using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000876 RID: 2166
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Clamps the Magnitude of Vector3 Variable.")]
	public class Vector3ClampMagnitude : FsmStateAction
	{
		// Token: 0x06003E38 RID: 15928 RVA: 0x001077A0 File Offset: 0x001059A0
		public override void Reset()
		{
			this.vector3Variable = null;
			this.maxLength = null;
			this.everyFrame = false;
		}

		// Token: 0x06003E39 RID: 15929 RVA: 0x001077B8 File Offset: 0x001059B8
		public override void OnEnter()
		{
			this.DoVector3ClampMagnitude();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E3A RID: 15930 RVA: 0x001077D4 File Offset: 0x001059D4
		public override void OnUpdate()
		{
			this.DoVector3ClampMagnitude();
		}

		// Token: 0x06003E3B RID: 15931 RVA: 0x001077DC File Offset: 0x001059DC
		private void DoVector3ClampMagnitude()
		{
			this.vector3Variable.Value = Vector3.ClampMagnitude(this.vector3Variable.Value, this.maxLength.Value);
		}

		// Token: 0x04002FEE RID: 12270
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector3 vector3Variable;

		// Token: 0x04002FEF RID: 12271
		[RequiredField]
		public FsmFloat maxLength;

		// Token: 0x04002FF0 RID: 12272
		public bool everyFrame;
	}
}
