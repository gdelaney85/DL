using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000885 RID: 2181
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Forces a Game Object's Rigid Body to wake up.")]
	public class WakeUp : ComponentAction<Rigidbody>
	{
		// Token: 0x06003E73 RID: 15987 RVA: 0x00108548 File Offset: 0x00106748
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x06003E74 RID: 15988 RVA: 0x00108554 File Offset: 0x00106754
		public override void OnEnter()
		{
			this.DoWakeUp();
			base.Finish();
		}

		// Token: 0x06003E75 RID: 15989 RVA: 0x00108564 File Offset: 0x00106764
		private void DoWakeUp()
		{
			GameObject go = (this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner;
			if (base.UpdateCache(go))
			{
				base.rigidbody.WakeUp();
			}
		}

		// Token: 0x0400302F RID: 12335
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody))]
		public FsmOwnerDefault gameObject;
	}
}
