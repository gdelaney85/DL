using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007CD RID: 1997
	[ActionCategory(ActionCategory.Camera)]
	[Tooltip("Transforms position from screen space into world space. NOTE: Uses the MainCamera!")]
	public class ScreenToWorldPoint : FsmStateAction
	{
		// Token: 0x06003B5E RID: 15198 RVA: 0x000FDD2C File Offset: 0x000FBF2C
		public override void Reset()
		{
			this.screenVector = null;
			this.screenX = new FsmFloat
			{
				UseVariable = true
			};
			this.screenY = new FsmFloat
			{
				UseVariable = true
			};
			this.screenZ = 1f;
			this.normalized = false;
			this.storeWorldVector = null;
			this.storeWorldX = null;
			this.storeWorldY = null;
			this.storeWorldZ = null;
			this.everyFrame = false;
		}

		// Token: 0x06003B5F RID: 15199 RVA: 0x000FDDA8 File Offset: 0x000FBFA8
		public override void OnEnter()
		{
			this.DoScreenToWorldPoint();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003B60 RID: 15200 RVA: 0x000FDDC4 File Offset: 0x000FBFC4
		public override void OnUpdate()
		{
			this.DoScreenToWorldPoint();
		}

		// Token: 0x06003B61 RID: 15201 RVA: 0x000FDDCC File Offset: 0x000FBFCC
		private void DoScreenToWorldPoint()
		{
			if (Camera.main == null)
			{
				this.LogError("No MainCamera defined!");
				base.Finish();
				return;
			}
			Vector3 vector = Vector3.zero;
			if (!this.screenVector.IsNone)
			{
				vector = this.screenVector.Value;
			}
			if (!this.screenX.IsNone)
			{
				vector.x = this.screenX.Value;
			}
			if (!this.screenY.IsNone)
			{
				vector.y = this.screenY.Value;
			}
			if (!this.screenZ.IsNone)
			{
				vector.z = this.screenZ.Value;
			}
			if (this.normalized.Value)
			{
				vector.x *= (float)Screen.width;
				vector.y *= (float)Screen.height;
			}
			vector = Camera.main.ScreenToWorldPoint(vector);
			this.storeWorldVector.Value = vector;
			this.storeWorldX.Value = vector.x;
			this.storeWorldY.Value = vector.y;
			this.storeWorldZ.Value = vector.z;
		}

		// Token: 0x04002CFE RID: 11518
		[Tooltip("Screen position as a vector.")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 screenVector;

		// Token: 0x04002CFF RID: 11519
		[Tooltip("Screen X position in pixels or normalized. See Normalized.")]
		public FsmFloat screenX;

		// Token: 0x04002D00 RID: 11520
		[Tooltip("Screen X position in pixels or normalized. See Normalized.")]
		public FsmFloat screenY;

		// Token: 0x04002D01 RID: 11521
		[Tooltip("Distance into the screen in world units.")]
		public FsmFloat screenZ;

		// Token: 0x04002D02 RID: 11522
		[Tooltip("If true, X/Y coordinates are considered normalized (0-1), otherwise they are expected to be in pixels")]
		public FsmBool normalized;

		// Token: 0x04002D03 RID: 11523
		[Tooltip("Store the world position in a vector3 variable.")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeWorldVector;

		// Token: 0x04002D04 RID: 11524
		[Tooltip("Store the world X position in a float variable.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeWorldX;

		// Token: 0x04002D05 RID: 11525
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the world Y position in a float variable.")]
		public FsmFloat storeWorldY;

		// Token: 0x04002D06 RID: 11526
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the world Z position in a float variable.")]
		public FsmFloat storeWorldZ;

		// Token: 0x04002D07 RID: 11527
		[Tooltip("Repeat every frame")]
		public bool everyFrame;
	}
}
