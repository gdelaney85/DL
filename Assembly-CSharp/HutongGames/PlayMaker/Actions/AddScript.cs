using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005BC RID: 1468
	[ActionCategory(ActionCategory.ScriptControl)]
	[Tooltip("Adds a Script to a Game Object. Use this to change the behaviour of objects on the fly. Optionally remove the Script on exiting the state.")]
	public class AddScript : FsmStateAction
	{
		// Token: 0x0600326B RID: 12907 RVA: 0x000DA728 File Offset: 0x000D8928
		public override void Reset()
		{
			this.gameObject = null;
			this.script = null;
		}

		// Token: 0x0600326C RID: 12908 RVA: 0x000DA738 File Offset: 0x000D8938
		public override void OnEnter()
		{
			this.DoAddComponent((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
			base.Finish();
		}

		// Token: 0x0600326D RID: 12909 RVA: 0x000DA77C File Offset: 0x000D897C
		public override void OnExit()
		{
			if (this.removeOnExit.Value && this.addedComponent != null)
			{
				UnityEngine.Object.Destroy(this.addedComponent);
			}
		}

		// Token: 0x0600326E RID: 12910 RVA: 0x000DA7B8 File Offset: 0x000D89B8
		private void DoAddComponent(GameObject go)
		{
			this.addedComponent = go.AddComponent(ReflectionUtils.GetGlobalType(this.script.Value));
			if (this.addedComponent == null)
			{
				this.LogError("Can't add script: " + this.script.Value);
			}
		}

		// Token: 0x040022DB RID: 8923
		[RequiredField]
		[Tooltip("The GameObject to add the script to.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040022DC RID: 8924
		[Tooltip("The Script to add to the GameObject.")]
		[UIHint(UIHint.ScriptComponent)]
		[RequiredField]
		public FsmString script;

		// Token: 0x040022DD RID: 8925
		[Tooltip("Remove the script from the GameObject when this State is exited.")]
		public FsmBool removeOnExit;

		// Token: 0x040022DE RID: 8926
		private Component addedComponent;
	}
}
