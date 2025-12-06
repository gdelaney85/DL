using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000832 RID: 2098
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Sets the value of a Vector3 Variable.")]
	public class SetVector3Value : FsmStateAction
	{
		// Token: 0x06003D16 RID: 15638 RVA: 0x001034E0 File Offset: 0x001016E0
		public override void Reset()
		{
			this.vector3Variable = null;
			this.vector3Value = null;
			this.everyFrame = false;
		}

		// Token: 0x06003D17 RID: 15639 RVA: 0x001034F8 File Offset: 0x001016F8
		public override void OnEnter()
		{
			this.vector3Variable.Value = this.vector3Value.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D18 RID: 15640 RVA: 0x00103524 File Offset: 0x00101724
		public override void OnUpdate()
		{
			this.vector3Variable.Value = this.vector3Value.Value;
		}

		// Token: 0x04002EA5 RID: 11941
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;

		// Token: 0x04002EA6 RID: 11942
		[RequiredField]
		public FsmVector3 vector3Value;

		// Token: 0x04002EA7 RID: 11943
		public bool everyFrame;
	}
}
