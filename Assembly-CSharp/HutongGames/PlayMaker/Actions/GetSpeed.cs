using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000710 RID: 1808
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Gets the Speed of a Game Object and stores it in a Float Variable. NOTE: The Game Object must have a rigid body.")]
	public class GetSpeed : ComponentAction<Rigidbody>
	{
		// Token: 0x06003808 RID: 14344 RVA: 0x000F1734 File Offset: 0x000EF934
		public override void Reset()
		{
			this.gameObject = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003809 RID: 14345 RVA: 0x000F174C File Offset: 0x000EF94C
		public override void OnEnter()
		{
			this.DoGetSpeed();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600380A RID: 14346 RVA: 0x000F1768 File Offset: 0x000EF968
		public override void OnUpdate()
		{
			this.DoGetSpeed();
		}

		// Token: 0x0600380B RID: 14347 RVA: 0x000F1770 File Offset: 0x000EF970
		private void DoGetSpeed()
		{
			if (this.storeResult == null)
			{
				return;
			}
			GameObject go = (this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner;
			if (base.UpdateCache(go))
			{
				Vector3 velocity = base.rigidbody.velocity;
				this.storeResult.Value = velocity.magnitude;
			}
		}

		// Token: 0x0400294B RID: 10571
		[CheckForComponent(typeof(Rigidbody))]
		[Tooltip("The GameObject with a Rigidbody.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400294C RID: 10572
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the speed in a float variable.")]
		[RequiredField]
		public FsmFloat storeResult;

		// Token: 0x0400294D RID: 10573
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
