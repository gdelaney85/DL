using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000833 RID: 2099
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Sets the XYZ channels of a Vector3 Variable. To leave any channel unchanged, set variable to 'None'.")]
	public class SetVector3XYZ : FsmStateAction
	{
		// Token: 0x06003D1A RID: 15642 RVA: 0x00103544 File Offset: 0x00101744
		public override void Reset()
		{
			this.vector3Variable = null;
			this.vector3Value = null;
			this.x = new FsmFloat
			{
				UseVariable = true
			};
			this.y = new FsmFloat
			{
				UseVariable = true
			};
			this.z = new FsmFloat
			{
				UseVariable = true
			};
			this.everyFrame = false;
		}

		// Token: 0x06003D1B RID: 15643 RVA: 0x001035A4 File Offset: 0x001017A4
		public override void OnEnter()
		{
			this.DoSetVector3XYZ();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D1C RID: 15644 RVA: 0x001035C0 File Offset: 0x001017C0
		public override void OnUpdate()
		{
			this.DoSetVector3XYZ();
		}

		// Token: 0x06003D1D RID: 15645 RVA: 0x001035C8 File Offset: 0x001017C8
		private void DoSetVector3XYZ()
		{
			if (this.vector3Variable == null)
			{
				return;
			}
			Vector3 value = this.vector3Variable.Value;
			if (!this.vector3Value.IsNone)
			{
				value = this.vector3Value.Value;
			}
			if (!this.x.IsNone)
			{
				value.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				value.y = this.y.Value;
			}
			if (!this.z.IsNone)
			{
				value.z = this.z.Value;
			}
			this.vector3Variable.Value = value;
		}

		// Token: 0x04002EA8 RID: 11944
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;

		// Token: 0x04002EA9 RID: 11945
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Value;

		// Token: 0x04002EAA RID: 11946
		public FsmFloat x;

		// Token: 0x04002EAB RID: 11947
		public FsmFloat y;

		// Token: 0x04002EAC RID: 11948
		public FsmFloat z;

		// Token: 0x04002EAD RID: 11949
		public bool everyFrame;
	}
}
