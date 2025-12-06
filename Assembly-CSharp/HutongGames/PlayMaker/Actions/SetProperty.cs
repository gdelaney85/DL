using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000824 RID: 2084
	[ActionTarget(typeof(Component), "targetProperty", false)]
	[ActionCategory(ActionCategory.UnityObject)]
	[Tooltip("Sets the value of any public property or field on the targeted Unity Object. E.g., Drag and drop any component attached to a Game Object to access its properties.")]
	[ActionTarget(typeof(GameObject), "targetProperty", false)]
	public class SetProperty : FsmStateAction
	{
		// Token: 0x06003CD5 RID: 15573 RVA: 0x00102630 File Offset: 0x00100830
		public override void Reset()
		{
			this.targetProperty = new FsmProperty
			{
				setProperty = true
			};
			this.everyFrame = false;
		}

		// Token: 0x06003CD6 RID: 15574 RVA: 0x00102658 File Offset: 0x00100858
		public override void OnEnter()
		{
			this.targetProperty.SetValue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003CD7 RID: 15575 RVA: 0x00102678 File Offset: 0x00100878
		public override void OnUpdate()
		{
			this.targetProperty.SetValue();
		}

		// Token: 0x04002E69 RID: 11881
		public FsmProperty targetProperty;

		// Token: 0x04002E6A RID: 11882
		public bool everyFrame;
	}
}
