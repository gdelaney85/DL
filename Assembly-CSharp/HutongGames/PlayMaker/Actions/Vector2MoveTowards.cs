using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200086C RID: 2156
	[ActionCategory(ActionCategory.Vector2)]
	[Tooltip("Moves a Vector2 towards a Target. Optionally sends an event when successful.")]
	public class Vector2MoveTowards : FsmStateAction
	{
		// Token: 0x06003E11 RID: 15889 RVA: 0x00106F44 File Offset: 0x00105144
		public override void Reset()
		{
			this.source = null;
			this.target = null;
			this.maxSpeed = 10f;
			this.finishDistance = 1f;
			this.finishEvent = null;
		}

		// Token: 0x06003E12 RID: 15890 RVA: 0x00106F7C File Offset: 0x0010517C
		public override void OnUpdate()
		{
			this.DoMoveTowards();
		}

		// Token: 0x06003E13 RID: 15891 RVA: 0x00106F84 File Offset: 0x00105184
		private void DoMoveTowards()
		{
			this.source.Value = Vector2.MoveTowards(this.source.Value, this.target.Value, this.maxSpeed.Value * Time.deltaTime);
			float magnitude = (this.source.Value - this.target.Value).magnitude;
			if (magnitude < this.finishDistance.Value)
			{
				base.Fsm.Event(this.finishEvent);
				base.Finish();
			}
		}

		// Token: 0x04002FC0 RID: 12224
		[Tooltip("The Vector2 to Move")]
		[RequiredField]
		public FsmVector2 source;

		// Token: 0x04002FC1 RID: 12225
		[Tooltip("A target Vector2 to move towards.")]
		public FsmVector2 target;

		// Token: 0x04002FC2 RID: 12226
		[HasFloatSlider(0f, 20f)]
		[Tooltip("The maximum movement speed. HINT: You can make this a variable to change it over time.")]
		public FsmFloat maxSpeed;

		// Token: 0x04002FC3 RID: 12227
		[Tooltip("Distance at which the move is considered finished, and the Finish Event is sent.")]
		[HasFloatSlider(0f, 5f)]
		public FsmFloat finishDistance;

		// Token: 0x04002FC4 RID: 12228
		[Tooltip("Event to send when the Finish Distance is reached.")]
		public FsmEvent finishEvent;
	}
}
