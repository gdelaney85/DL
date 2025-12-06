using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000871 RID: 2161
	[ActionCategory(ActionCategory.Vector2)]
	[Tooltip("Multiplies a Vector2 variable by Time.deltaTime. Useful for frame rate independent motion.")]
	public class Vector2PerSecond : FsmStateAction
	{
		// Token: 0x06003E22 RID: 15906 RVA: 0x0010732C File Offset: 0x0010552C
		public override void Reset()
		{
			this.vector2Variable = null;
			this.everyFrame = true;
		}

		// Token: 0x06003E23 RID: 15907 RVA: 0x0010733C File Offset: 0x0010553C
		public override void OnEnter()
		{
			this.vector2Variable.Value = this.vector2Variable.Value * Time.deltaTime;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E24 RID: 15908 RVA: 0x00107370 File Offset: 0x00105570
		public override void OnUpdate()
		{
			this.vector2Variable.Value = this.vector2Variable.Value * Time.deltaTime;
		}

		// Token: 0x04002FDA RID: 12250
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Vector2")]
		public FsmVector2 vector2Variable;

		// Token: 0x04002FDB RID: 12251
		[Tooltip("Repeat every frame")]
		public bool everyFrame;
	}
}
