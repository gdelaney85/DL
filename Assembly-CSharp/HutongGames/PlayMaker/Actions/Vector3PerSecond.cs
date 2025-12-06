using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000880 RID: 2176
	[Tooltip("Multiplies a Vector3 variable by Time.deltaTime. Useful for frame rate independent motion.")]
	[ActionCategory(ActionCategory.Vector3)]
	public class Vector3PerSecond : FsmStateAction
	{
		// Token: 0x06003E5F RID: 15967 RVA: 0x001081C8 File Offset: 0x001063C8
		public override void Reset()
		{
			this.vector3Variable = null;
			this.everyFrame = false;
		}

		// Token: 0x06003E60 RID: 15968 RVA: 0x001081D8 File Offset: 0x001063D8
		public override void OnEnter()
		{
			this.vector3Variable.Value = this.vector3Variable.Value * Time.deltaTime;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E61 RID: 15969 RVA: 0x0010820C File Offset: 0x0010640C
		public override void OnUpdate()
		{
			this.vector3Variable.Value = this.vector3Variable.Value * Time.deltaTime;
		}

		// Token: 0x0400301F RID: 12319
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector3 vector3Variable;

		// Token: 0x04003020 RID: 12320
		public bool everyFrame;
	}
}
