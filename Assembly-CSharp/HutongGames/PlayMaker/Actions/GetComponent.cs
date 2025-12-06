using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006D7 RID: 1751
	[ActionCategory(ActionCategory.UnityObject)]
	[Tooltip("Gets a Component attached to a GameObject and stores it in an Object variable. NOTE: Set the Object variable's Object Type to get a component of that type. E.g., set Object Type to UnityEngine.AudioListener to get the AudioListener component on the camera.")]
	public class GetComponent : FsmStateAction
	{
		// Token: 0x0600370F RID: 14095 RVA: 0x000EE884 File Offset: 0x000ECA84
		public override void Reset()
		{
			this.gameObject = null;
			this.storeComponent = null;
			this.everyFrame = false;
		}

		// Token: 0x06003710 RID: 14096 RVA: 0x000EE89C File Offset: 0x000ECA9C
		public override void OnEnter()
		{
			this.DoGetComponent();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x000EE8B8 File Offset: 0x000ECAB8
		public override void OnUpdate()
		{
			this.DoGetComponent();
		}

		// Token: 0x06003712 RID: 14098 RVA: 0x000EE8C0 File Offset: 0x000ECAC0
		private void DoGetComponent()
		{
			if (this.storeComponent == null)
			{
				return;
			}
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (this.storeComponent.IsNone)
			{
				return;
			}
			this.storeComponent.Value = ownerDefaultTarget.GetComponent(this.storeComponent.ObjectType);
		}

		// Token: 0x04002832 RID: 10290
		[Tooltip("The GameObject that owns the component.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002833 RID: 10291
		[RequiredField]
		[Tooltip("Store the component in an Object variable.\nNOTE: Set theObject variable's Object Type to get a component of that type. E.g., set Object Type to UnityEngine.AudioListener to get the AudioListener component on the camera.")]
		[UIHint(UIHint.Variable)]
		public FsmObject storeComponent;

		// Token: 0x04002834 RID: 10292
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
