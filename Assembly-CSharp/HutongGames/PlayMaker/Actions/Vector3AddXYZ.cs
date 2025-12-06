using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000875 RID: 2165
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Adds a XYZ values to Vector3 Variable.")]
	public class Vector3AddXYZ : FsmStateAction
	{
		// Token: 0x06003E33 RID: 15923 RVA: 0x001076A0 File Offset: 0x001058A0
		public override void Reset()
		{
			this.vector3Variable = null;
			this.addX = 0f;
			this.addY = 0f;
			this.addZ = 0f;
			this.everyFrame = false;
			this.perSecond = false;
		}

		// Token: 0x06003E34 RID: 15924 RVA: 0x001076F4 File Offset: 0x001058F4
		public override void OnEnter()
		{
			this.DoVector3AddXYZ();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E35 RID: 15925 RVA: 0x00107710 File Offset: 0x00105910
		public override void OnUpdate()
		{
			this.DoVector3AddXYZ();
		}

		// Token: 0x06003E36 RID: 15926 RVA: 0x00107718 File Offset: 0x00105918
		private void DoVector3AddXYZ()
		{
			Vector3 vector = new Vector3(this.addX.Value, this.addY.Value, this.addZ.Value);
			if (this.perSecond)
			{
				this.vector3Variable.Value += vector * Time.deltaTime;
			}
			else
			{
				this.vector3Variable.Value += vector;
			}
		}

		// Token: 0x04002FE8 RID: 12264
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;

		// Token: 0x04002FE9 RID: 12265
		public FsmFloat addX;

		// Token: 0x04002FEA RID: 12266
		public FsmFloat addY;

		// Token: 0x04002FEB RID: 12267
		public FsmFloat addZ;

		// Token: 0x04002FEC RID: 12268
		public bool everyFrame;

		// Token: 0x04002FED RID: 12269
		public bool perSecond;
	}
}
