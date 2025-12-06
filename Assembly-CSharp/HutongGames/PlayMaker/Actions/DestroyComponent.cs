using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200066B RID: 1643
	[Tooltip("Destroys a Component of an Object.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class DestroyComponent : FsmStateAction
	{
		// Token: 0x0600357B RID: 13691 RVA: 0x000E915C File Offset: 0x000E735C
		public override void Reset()
		{
			this.aComponent = null;
			this.gameObject = null;
			this.component = null;
		}

		// Token: 0x0600357C RID: 13692 RVA: 0x000E9174 File Offset: 0x000E7374
		public override void OnEnter()
		{
			this.DoDestroyComponent((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
			base.Finish();
		}

		// Token: 0x0600357D RID: 13693 RVA: 0x000E91B8 File Offset: 0x000E73B8
		private void DoDestroyComponent(GameObject go)
		{
			this.aComponent = go.GetComponent(ReflectionUtils.GetGlobalType(this.component.Value));
			if (this.aComponent == null)
			{
				this.LogError("No such component: " + this.component.Value);
			}
			else
			{
				UnityEngine.Object.Destroy(this.aComponent);
			}
		}

		// Token: 0x04002680 RID: 9856
		[RequiredField]
		[Tooltip("The GameObject that owns the Component.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002681 RID: 9857
		[Tooltip("The name of the Component to destroy.")]
		[UIHint(UIHint.ScriptComponent)]
		[RequiredField]
		public FsmString component;

		// Token: 0x04002682 RID: 9858
		private Component aComponent;
	}
}
