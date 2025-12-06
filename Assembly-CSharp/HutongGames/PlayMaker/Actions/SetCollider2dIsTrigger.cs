using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000785 RID: 1925
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Set the isTrigger option of a Collider2D. Optionally set all collider2D found on the gameobject Target.")]
	public class SetCollider2dIsTrigger : FsmStateAction
	{
		// Token: 0x060039FE RID: 14846 RVA: 0x000F9140 File Offset: 0x000F7340
		public override void Reset()
		{
			this.gameObject = null;
			this.isTrigger = false;
			this.setAllColliders = false;
		}

		// Token: 0x060039FF RID: 14847 RVA: 0x000F915C File Offset: 0x000F735C
		public override void OnEnter()
		{
			this.DoSetIsTrigger();
			base.Finish();
		}

		// Token: 0x06003A00 RID: 14848 RVA: 0x000F916C File Offset: 0x000F736C
		private void DoSetIsTrigger()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (this.setAllColliders)
			{
				Collider2D[] components = ownerDefaultTarget.GetComponents<Collider2D>();
				foreach (Collider2D collider2D in components)
				{
					collider2D.isTrigger = this.isTrigger.Value;
				}
			}
			else if (ownerDefaultTarget.GetComponent<Collider2D>() != null)
			{
				ownerDefaultTarget.GetComponent<Collider2D>().isTrigger = this.isTrigger.Value;
			}
		}

		// Token: 0x04002BC0 RID: 11200
		[Tooltip("The GameObject with the Collider2D attached")]
		[RequiredField]
		[CheckForComponent(typeof(Collider2D))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002BC1 RID: 11201
		[RequiredField]
		[Tooltip("The flag value")]
		public FsmBool isTrigger;

		// Token: 0x04002BC2 RID: 11202
		[Tooltip("Set all Colliders on the GameObject target")]
		public bool setAllColliders;
	}
}
