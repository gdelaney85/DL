using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000706 RID: 1798
	[ActionCategory(ActionCategory.UnityObject)]
	[ActionTarget(typeof(Component), "targetProperty", false)]
	[ActionTarget(typeof(GameObject), "targetProperty", false)]
	[Tooltip("Gets the value of any public property or field on the targeted Unity Object and stores it in a variable. E.g., Drag and drop any component attached to a Game Object to access its properties.")]
	public class GetProperty : FsmStateAction
	{
		// Token: 0x060037DD RID: 14301 RVA: 0x000F1044 File Offset: 0x000EF244
		public override void Reset()
		{
			this.targetProperty = new FsmProperty
			{
				setProperty = false
			};
			this.everyFrame = false;
		}

		// Token: 0x060037DE RID: 14302 RVA: 0x000F106C File Offset: 0x000EF26C
		public override void OnEnter()
		{
			this.targetProperty.GetValue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037DF RID: 14303 RVA: 0x000F108C File Offset: 0x000EF28C
		public override void OnUpdate()
		{
			this.targetProperty.GetValue();
		}

		// Token: 0x04002926 RID: 10534
		public FsmProperty targetProperty;

		// Token: 0x04002927 RID: 10535
		public bool everyFrame;
	}
}
