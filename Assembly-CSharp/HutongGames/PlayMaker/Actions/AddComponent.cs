using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005B8 RID: 1464
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Adds a Component to a Game Object. Use this to change the behaviour of objects on the fly. Optionally remove the Component on exiting the state.")]
	public class AddComponent : FsmStateAction
	{
		// Token: 0x06003256 RID: 12886 RVA: 0x000DA274 File Offset: 0x000D8474
		public override void Reset()
		{
			this.gameObject = null;
			this.component = null;
			this.storeComponent = null;
		}

		// Token: 0x06003257 RID: 12887 RVA: 0x000DA28C File Offset: 0x000D848C
		public override void OnEnter()
		{
			this.DoAddComponent();
			base.Finish();
		}

		// Token: 0x06003258 RID: 12888 RVA: 0x000DA29C File Offset: 0x000D849C
		public override void OnExit()
		{
			if (this.removeOnExit.Value && this.addedComponent != null)
			{
				UnityEngine.Object.Destroy(this.addedComponent);
			}
		}

		// Token: 0x06003259 RID: 12889 RVA: 0x000DA2D8 File Offset: 0x000D84D8
		private void DoAddComponent()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.addedComponent = ownerDefaultTarget.AddComponent(ReflectionUtils.GetGlobalType(this.component.Value));
			this.storeComponent.Value = this.addedComponent;
			if (this.addedComponent == null)
			{
				this.LogError("Can't add component: " + this.component.Value);
			}
		}

		// Token: 0x040022C2 RID: 8898
		[RequiredField]
		[Tooltip("The GameObject to add the Component to.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040022C3 RID: 8899
		[Title("Component Type")]
		[UIHint(UIHint.ScriptComponent)]
		[Tooltip("The type of Component to add to the Game Object.")]
		[RequiredField]
		public FsmString component;

		// Token: 0x040022C4 RID: 8900
		[ObjectType(typeof(Component))]
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the component in an Object variable. E.g., to use with Set Property.")]
		public FsmObject storeComponent;

		// Token: 0x040022C5 RID: 8901
		[Tooltip("Remove the Component when this State is exited.")]
		public FsmBool removeOnExit;

		// Token: 0x040022C6 RID: 8902
		private Component addedComponent;
	}
}
