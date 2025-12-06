using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E8 RID: 2024
	[HelpUrl("http://hutonggames.com/playmakerforum/index.php?topic=4734.0")]
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Sets the Drag of a Game Object's Rigid Body.")]
	public class SetDrag : ComponentAction<Rigidbody>
	{
		// Token: 0x06003BD0 RID: 15312 RVA: 0x000FF538 File Offset: 0x000FD738
		public override void Reset()
		{
			this.gameObject = null;
			this.drag = 1f;
		}

		// Token: 0x06003BD1 RID: 15313 RVA: 0x000FF554 File Offset: 0x000FD754
		public override void OnEnter()
		{
			this.DoSetDrag();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BD2 RID: 15314 RVA: 0x000FF570 File Offset: 0x000FD770
		public override void OnUpdate()
		{
			this.DoSetDrag();
		}

		// Token: 0x06003BD3 RID: 15315 RVA: 0x000FF578 File Offset: 0x000FD778
		private void DoSetDrag()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.rigidbody.drag = this.drag.Value;
			}
		}

		// Token: 0x04002D66 RID: 11622
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D67 RID: 11623
		[RequiredField]
		[HasFloatSlider(0f, 10f)]
		public FsmFloat drag;

		// Token: 0x04002D68 RID: 11624
		[Tooltip("Repeat every frame. Typically this would be set to True.")]
		public bool everyFrame;
	}
}
