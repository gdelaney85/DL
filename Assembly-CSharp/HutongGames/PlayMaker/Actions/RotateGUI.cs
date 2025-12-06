using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C6 RID: 1990
	[Tooltip("Rotates the GUI around a pivot point. By default only effects GUI rendered by this FSM, check Apply Globally to effect all GUI controls.")]
	[ActionCategory(ActionCategory.GUI)]
	public class RotateGUI : FsmStateAction
	{
		// Token: 0x06003B31 RID: 15153 RVA: 0x000FD378 File Offset: 0x000FB578
		public override void Reset()
		{
			this.angle = 0f;
			this.pivotX = 0.5f;
			this.pivotY = 0.5f;
			this.normalized = true;
			this.applyGlobally = false;
		}

		// Token: 0x06003B32 RID: 15154 RVA: 0x000FD3C4 File Offset: 0x000FB5C4
		public override void OnGUI()
		{
			if (this.applied)
			{
				return;
			}
			Vector2 pivotPoint = new Vector2(this.pivotX.Value, this.pivotY.Value);
			if (this.normalized)
			{
				pivotPoint.x *= (float)Screen.width;
				pivotPoint.y *= (float)Screen.height;
			}
			GUIUtility.RotateAroundPivot(this.angle.Value, pivotPoint);
			if (this.applyGlobally)
			{
				PlayMakerGUI.GUIMatrix = GUI.matrix;
				this.applied = true;
			}
		}

		// Token: 0x06003B33 RID: 15155 RVA: 0x000FD45C File Offset: 0x000FB65C
		public override void OnUpdate()
		{
			this.applied = false;
		}

		// Token: 0x04002CD9 RID: 11481
		[RequiredField]
		public FsmFloat angle;

		// Token: 0x04002CDA RID: 11482
		[RequiredField]
		public FsmFloat pivotX;

		// Token: 0x04002CDB RID: 11483
		[RequiredField]
		public FsmFloat pivotY;

		// Token: 0x04002CDC RID: 11484
		public bool normalized;

		// Token: 0x04002CDD RID: 11485
		public bool applyGlobally;

		// Token: 0x04002CDE RID: 11486
		private bool applied;
	}
}
