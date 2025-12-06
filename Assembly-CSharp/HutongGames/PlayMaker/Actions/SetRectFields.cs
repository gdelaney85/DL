using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000827 RID: 2087
	[Tooltip("Sets the individual fields of a Rect Variable. To leave any field unchanged, set variable to 'None'.")]
	[ActionCategory(ActionCategory.Rect)]
	public class SetRectFields : FsmStateAction
	{
		// Token: 0x06003CE1 RID: 15585 RVA: 0x001028D4 File Offset: 0x00100AD4
		public override void Reset()
		{
			this.rectVariable = null;
			this.x = new FsmFloat
			{
				UseVariable = true
			};
			this.y = new FsmFloat
			{
				UseVariable = true
			};
			this.width = new FsmFloat
			{
				UseVariable = true
			};
			this.height = new FsmFloat
			{
				UseVariable = true
			};
			this.everyFrame = false;
		}

		// Token: 0x06003CE2 RID: 15586 RVA: 0x00102940 File Offset: 0x00100B40
		public override void OnEnter()
		{
			this.DoSetRectFields();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003CE3 RID: 15587 RVA: 0x0010295C File Offset: 0x00100B5C
		public override void OnUpdate()
		{
			this.DoSetRectFields();
		}

		// Token: 0x06003CE4 RID: 15588 RVA: 0x00102964 File Offset: 0x00100B64
		private void DoSetRectFields()
		{
			if (this.rectVariable.IsNone)
			{
				return;
			}
			Rect value = this.rectVariable.Value;
			if (!this.x.IsNone)
			{
				value.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				value.y = this.y.Value;
			}
			if (!this.width.IsNone)
			{
				value.width = this.width.Value;
			}
			if (!this.height.IsNone)
			{
				value.height = this.height.Value;
			}
			this.rectVariable.Value = value;
		}

		// Token: 0x04002E72 RID: 11890
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmRect rectVariable;

		// Token: 0x04002E73 RID: 11891
		public FsmFloat x;

		// Token: 0x04002E74 RID: 11892
		public FsmFloat y;

		// Token: 0x04002E75 RID: 11893
		public FsmFloat width;

		// Token: 0x04002E76 RID: 11894
		public FsmFloat height;

		// Token: 0x04002E77 RID: 11895
		public bool everyFrame;
	}
}
