using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000724 RID: 1828
	[Tooltip("Checks if an Object has a Component. Optionally remove the Component on exiting the state.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class HasComponent : FsmStateAction
	{
		// Token: 0x06003860 RID: 14432 RVA: 0x000F25EC File Offset: 0x000F07EC
		public override void Reset()
		{
			this.aComponent = null;
			this.gameObject = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.component = null;
			this.store = null;
			this.everyFrame = false;
		}

		// Token: 0x06003861 RID: 14433 RVA: 0x000F2620 File Offset: 0x000F0820
		public override void OnEnter()
		{
			this.DoHasComponent((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003862 RID: 14434 RVA: 0x000F2670 File Offset: 0x000F0870
		public override void OnUpdate()
		{
			this.DoHasComponent((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
		}

		// Token: 0x06003863 RID: 14435 RVA: 0x000F26B0 File Offset: 0x000F08B0
		public override void OnExit()
		{
			if (this.removeOnExit.Value && this.aComponent != null)
			{
				UnityEngine.Object.Destroy(this.aComponent);
			}
		}

		// Token: 0x06003864 RID: 14436 RVA: 0x000F26EC File Offset: 0x000F08EC
		private void DoHasComponent(GameObject go)
		{
			this.aComponent = go.GetComponent(ReflectionUtils.GetGlobalType(this.component.Value));
			base.Fsm.Event((!(this.aComponent != null)) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x0400299C RID: 10652
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400299D RID: 10653
		[UIHint(UIHint.ScriptComponent)]
		[RequiredField]
		public FsmString component;

		// Token: 0x0400299E RID: 10654
		public FsmBool removeOnExit;

		// Token: 0x0400299F RID: 10655
		public FsmEvent trueEvent;

		// Token: 0x040029A0 RID: 10656
		public FsmEvent falseEvent;

		// Token: 0x040029A1 RID: 10657
		[UIHint(UIHint.Variable)]
		public FsmBool store;

		// Token: 0x040029A2 RID: 10658
		public bool everyFrame;

		// Token: 0x040029A3 RID: 10659
		private Component aComponent;
	}
}
