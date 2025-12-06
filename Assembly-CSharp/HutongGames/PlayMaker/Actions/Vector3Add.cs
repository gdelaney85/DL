using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000874 RID: 2164
	[Tooltip("Adds a value to Vector3 Variable.")]
	[ActionCategory(ActionCategory.Vector3)]
	public class Vector3Add : FsmStateAction
	{
		// Token: 0x06003E2E RID: 15918 RVA: 0x001075C8 File Offset: 0x001057C8
		public override void Reset()
		{
			this.vector3Variable = null;
			this.addVector = new FsmVector3
			{
				UseVariable = true
			};
			this.everyFrame = false;
			this.perSecond = false;
		}

		// Token: 0x06003E2F RID: 15919 RVA: 0x00107600 File Offset: 0x00105800
		public override void OnEnter()
		{
			this.DoVector3Add();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E30 RID: 15920 RVA: 0x0010761C File Offset: 0x0010581C
		public override void OnUpdate()
		{
			this.DoVector3Add();
		}

		// Token: 0x06003E31 RID: 15921 RVA: 0x00107624 File Offset: 0x00105824
		private void DoVector3Add()
		{
			if (this.perSecond)
			{
				this.vector3Variable.Value = this.vector3Variable.Value + this.addVector.Value * Time.deltaTime;
			}
			else
			{
				this.vector3Variable.Value = this.vector3Variable.Value + this.addVector.Value;
			}
		}

		// Token: 0x04002FE4 RID: 12260
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;

		// Token: 0x04002FE5 RID: 12261
		[RequiredField]
		public FsmVector3 addVector;

		// Token: 0x04002FE6 RID: 12262
		public bool everyFrame;

		// Token: 0x04002FE7 RID: 12263
		public bool perSecond;
	}
}
