using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000866 RID: 2150
	[Tooltip("Clamps the Magnitude of Vector2 Variable.")]
	[ActionCategory(ActionCategory.Vector2)]
	public class Vector2ClampMagnitude : FsmStateAction
	{
		// Token: 0x06003DF7 RID: 15863 RVA: 0x00106990 File Offset: 0x00104B90
		public override void Reset()
		{
			this.vector2Variable = null;
			this.maxLength = null;
			this.everyFrame = false;
		}

		// Token: 0x06003DF8 RID: 15864 RVA: 0x001069A8 File Offset: 0x00104BA8
		public override void OnEnter()
		{
			this.DoVector2ClampMagnitude();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DF9 RID: 15865 RVA: 0x001069C4 File Offset: 0x00104BC4
		public override void OnUpdate()
		{
			this.DoVector2ClampMagnitude();
		}

		// Token: 0x06003DFA RID: 15866 RVA: 0x001069CC File Offset: 0x00104BCC
		private void DoVector2ClampMagnitude()
		{
			this.vector2Variable.Value = Vector2.ClampMagnitude(this.vector2Variable.Value, this.maxLength.Value);
		}

		// Token: 0x04002FA7 RID: 12199
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Vector2")]
		public FsmVector2 vector2Variable;

		// Token: 0x04002FA8 RID: 12200
		[RequiredField]
		[Tooltip("The maximum Magnitude")]
		public FsmFloat maxLength;

		// Token: 0x04002FA9 RID: 12201
		[Tooltip("Repeat every frame")]
		public bool everyFrame;
	}
}
