using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200078B RID: 1931
	[Tooltip("Sets the Mass of a Game Object's Rigid Body 2D.")]
	[ActionCategory(ActionCategory.Physics2D)]
	public class SetMass2d : ComponentAction<Rigidbody2D>
	{
		// Token: 0x06003A18 RID: 14872 RVA: 0x000F96AC File Offset: 0x000F78AC
		public override void Reset()
		{
			this.gameObject = null;
			this.mass = 1f;
		}

		// Token: 0x06003A19 RID: 14873 RVA: 0x000F96C8 File Offset: 0x000F78C8
		public override void OnEnter()
		{
			this.DoSetMass();
			base.Finish();
		}

		// Token: 0x06003A1A RID: 14874 RVA: 0x000F96D8 File Offset: 0x000F78D8
		private void DoSetMass()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			base.rigidbody2d.mass = this.mass.Value;
		}

		// Token: 0x04002BD8 RID: 11224
		[CheckForComponent(typeof(Rigidbody2D))]
		[RequiredField]
		[Tooltip("The GameObject with the Rigidbody2D attached")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002BD9 RID: 11225
		[RequiredField]
		[HasFloatSlider(0.1f, 10f)]
		[Tooltip("The Mass")]
		public FsmFloat mass;
	}
}
