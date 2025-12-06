using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007CA RID: 1994
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Scales the GUI around a pivot point. By default only effects GUI rendered by this FSM, check Apply Globally to effect all GUI controls.")]
	public class ScaleGUI : FsmStateAction
	{
		// Token: 0x06003B50 RID: 15184 RVA: 0x000FD8A4 File Offset: 0x000FBAA4
		public override void Reset()
		{
			this.scaleX = 1f;
			this.scaleY = 1f;
			this.pivotX = 0.5f;
			this.pivotY = 0.5f;
			this.normalized = true;
			this.applyGlobally = false;
		}

		// Token: 0x06003B51 RID: 15185 RVA: 0x000FD900 File Offset: 0x000FBB00
		public override void OnGUI()
		{
			if (this.applied)
			{
				return;
			}
			Vector2 scale = new Vector2(this.scaleX.Value, this.scaleY.Value);
			if (object.Equals(scale.x, 0))
			{
				scale.x = 0.0001f;
			}
			if (object.Equals(scale.y, 0))
			{
				scale.x = 0.0001f;
			}
			Vector2 pivotPoint = new Vector2(this.pivotX.Value, this.pivotY.Value);
			if (this.normalized)
			{
				pivotPoint.x *= (float)Screen.width;
				pivotPoint.y *= (float)Screen.height;
			}
			GUIUtility.ScaleAroundPivot(scale, pivotPoint);
			if (this.applyGlobally)
			{
				PlayMakerGUI.GUIMatrix = GUI.matrix;
				this.applied = true;
			}
		}

		// Token: 0x06003B52 RID: 15186 RVA: 0x000FD9FC File Offset: 0x000FBBFC
		public override void OnUpdate()
		{
			this.applied = false;
		}

		// Token: 0x04002CE7 RID: 11495
		[RequiredField]
		public FsmFloat scaleX;

		// Token: 0x04002CE8 RID: 11496
		[RequiredField]
		public FsmFloat scaleY;

		// Token: 0x04002CE9 RID: 11497
		[RequiredField]
		public FsmFloat pivotX;

		// Token: 0x04002CEA RID: 11498
		[RequiredField]
		public FsmFloat pivotY;

		// Token: 0x04002CEB RID: 11499
		[Tooltip("Pivot point uses normalized coordinates. E.g. 0.5 is the center of the screen.")]
		public bool normalized;

		// Token: 0x04002CEC RID: 11500
		public bool applyGlobally;

		// Token: 0x04002CED RID: 11501
		private bool applied;
	}
}
