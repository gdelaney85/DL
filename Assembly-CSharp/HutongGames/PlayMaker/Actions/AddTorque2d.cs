using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200076E RID: 1902
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Adds a 2d torque (rotational force) to a Game Object.")]
	public class AddTorque2d : ComponentAction<Rigidbody2D>
	{
		// Token: 0x06003989 RID: 14729 RVA: 0x000F65DC File Offset: 0x000F47DC
		public override void OnPreprocess()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x0600398A RID: 14730 RVA: 0x000F65EC File Offset: 0x000F47EC
		public override void Reset()
		{
			this.gameObject = null;
			this.torque = null;
			this.everyFrame = false;
		}

		// Token: 0x0600398B RID: 14731 RVA: 0x000F6604 File Offset: 0x000F4804
		public override void OnEnter()
		{
			this.DoAddTorque();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600398C RID: 14732 RVA: 0x000F6620 File Offset: 0x000F4820
		public override void OnFixedUpdate()
		{
			this.DoAddTorque();
		}

		// Token: 0x0600398D RID: 14733 RVA: 0x000F6628 File Offset: 0x000F4828
		private void DoAddTorque()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			base.rigidbody2d.AddTorque(this.torque.Value, this.forceMode);
		}

		// Token: 0x04002AF0 RID: 10992
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody2D))]
		[Tooltip("The GameObject to add torque to.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002AF1 RID: 10993
		[Tooltip("Option for applying the force")]
		public ForceMode2D forceMode;

		// Token: 0x04002AF2 RID: 10994
		[Tooltip("Torque")]
		public FsmFloat torque;

		// Token: 0x04002AF3 RID: 10995
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
