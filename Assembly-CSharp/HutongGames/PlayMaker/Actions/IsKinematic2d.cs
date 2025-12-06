using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200077C RID: 1916
	[Tooltip("Tests if a Game Object's Rigid Body 2D is Kinematic.")]
	[ActionCategory(ActionCategory.Physics2D)]
	public class IsKinematic2d : ComponentAction<Rigidbody2D>
	{
		// Token: 0x060039D0 RID: 14800 RVA: 0x000F7F84 File Offset: 0x000F6184
		public override void Reset()
		{
			this.gameObject = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.store = null;
			this.everyFrame = false;
		}

		// Token: 0x060039D1 RID: 14801 RVA: 0x000F7FAC File Offset: 0x000F61AC
		public override void OnEnter()
		{
			this.DoIsKinematic();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039D2 RID: 14802 RVA: 0x000F7FC8 File Offset: 0x000F61C8
		public override void OnUpdate()
		{
			this.DoIsKinematic();
		}

		// Token: 0x060039D3 RID: 14803 RVA: 0x000F7FD0 File Offset: 0x000F61D0
		private void DoIsKinematic()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			bool isKinematic = base.rigidbody2d.isKinematic;
			this.store.Value = isKinematic;
			base.Fsm.Event((!isKinematic) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x04002B67 RID: 11111
		[CheckForComponent(typeof(Rigidbody2D))]
		[RequiredField]
		[Tooltip("the GameObject with a Rigidbody2D attached")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002B68 RID: 11112
		[Tooltip("Event Sent if Kinematic")]
		public FsmEvent trueEvent;

		// Token: 0x04002B69 RID: 11113
		[Tooltip("Event sent if not Kinematic")]
		public FsmEvent falseEvent;

		// Token: 0x04002B6A RID: 11114
		[Tooltip("Store the Kinematic state")]
		[UIHint(UIHint.Variable)]
		public FsmBool store;

		// Token: 0x04002B6B RID: 11115
		[Tooltip("Repeat every frame")]
		public bool everyFrame;
	}
}
