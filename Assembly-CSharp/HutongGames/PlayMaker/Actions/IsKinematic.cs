using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000731 RID: 1841
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Tests if a Game Object's Rigid Body is Kinematic.")]
	public class IsKinematic : ComponentAction<Rigidbody>
	{
		// Token: 0x06003898 RID: 14488 RVA: 0x000F2FB4 File Offset: 0x000F11B4
		public override void Reset()
		{
			this.gameObject = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.store = null;
			this.everyFrame = false;
		}

		// Token: 0x06003899 RID: 14489 RVA: 0x000F2FDC File Offset: 0x000F11DC
		public override void OnEnter()
		{
			this.DoIsKinematic();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600389A RID: 14490 RVA: 0x000F2FF8 File Offset: 0x000F11F8
		public override void OnUpdate()
		{
			this.DoIsKinematic();
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x000F3000 File Offset: 0x000F1200
		private void DoIsKinematic()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				bool isKinematic = base.rigidbody.isKinematic;
				this.store.Value = isKinematic;
				base.Fsm.Event((!isKinematic) ? this.falseEvent : this.trueEvent);
			}
		}

		// Token: 0x040029D7 RID: 10711
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040029D8 RID: 10712
		public FsmEvent trueEvent;

		// Token: 0x040029D9 RID: 10713
		public FsmEvent falseEvent;

		// Token: 0x040029DA RID: 10714
		[UIHint(UIHint.Variable)]
		public FsmBool store;

		// Token: 0x040029DB RID: 10715
		public bool everyFrame;
	}
}
