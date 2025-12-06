using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006F7 RID: 1783
	[ActionTarget(typeof(Camera), "storeGameObject", false)]
	[ActionCategory(ActionCategory.Camera)]
	[Tooltip("Gets the GameObject tagged MainCamera from the scene")]
	public class GetMainCamera : FsmStateAction
	{
		// Token: 0x0600379F RID: 14239 RVA: 0x000F0604 File Offset: 0x000EE804
		public override void Reset()
		{
			this.storeGameObject = null;
		}

		// Token: 0x060037A0 RID: 14240 RVA: 0x000F0610 File Offset: 0x000EE810
		public override void OnEnter()
		{
			this.storeGameObject.Value = ((!(Camera.main != null)) ? null : Camera.main.gameObject);
			base.Finish();
		}

		// Token: 0x040028F8 RID: 10488
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmGameObject storeGameObject;
	}
}
