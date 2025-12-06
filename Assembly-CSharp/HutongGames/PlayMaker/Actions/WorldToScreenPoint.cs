using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000886 RID: 2182
	[ActionCategory(ActionCategory.Camera)]
	[Tooltip("Transforms position from world space into screen space. NOTE: Uses the MainCamera!")]
	public class WorldToScreenPoint : FsmStateAction
	{
		// Token: 0x06003E77 RID: 15991 RVA: 0x001085BC File Offset: 0x001067BC
		public override void Reset()
		{
			this.worldPosition = null;
			this.worldX = new FsmFloat
			{
				UseVariable = true
			};
			this.worldY = new FsmFloat
			{
				UseVariable = true
			};
			this.worldZ = new FsmFloat
			{
				UseVariable = true
			};
			this.storeScreenPoint = null;
			this.storeScreenX = null;
			this.storeScreenY = null;
			this.everyFrame = false;
		}

		// Token: 0x06003E78 RID: 15992 RVA: 0x00108628 File Offset: 0x00106828
		public override void OnEnter()
		{
			this.DoWorldToScreenPoint();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E79 RID: 15993 RVA: 0x00108644 File Offset: 0x00106844
		public override void OnUpdate()
		{
			this.DoWorldToScreenPoint();
		}

		// Token: 0x06003E7A RID: 15994 RVA: 0x0010864C File Offset: 0x0010684C
		private void DoWorldToScreenPoint()
		{
			if (Camera.main == null)
			{
				this.LogError("No MainCamera defined!");
				base.Finish();
				return;
			}
			Vector3 vector = Vector3.zero;
			if (!this.worldPosition.IsNone)
			{
				vector = this.worldPosition.Value;
			}
			if (!this.worldX.IsNone)
			{
				vector.x = this.worldX.Value;
			}
			if (!this.worldY.IsNone)
			{
				vector.y = this.worldY.Value;
			}
			if (!this.worldZ.IsNone)
			{
				vector.z = this.worldZ.Value;
			}
			vector = Camera.main.WorldToScreenPoint(vector);
			if (this.normalize.Value)
			{
				vector.x /= (float)Screen.width;
				vector.y /= (float)Screen.height;
			}
			this.storeScreenPoint.Value = vector;
			this.storeScreenX.Value = vector.x;
			this.storeScreenY.Value = vector.y;
		}

		// Token: 0x04003030 RID: 12336
		[UIHint(UIHint.Variable)]
		[Tooltip("World position to transform into screen coordinates.")]
		public FsmVector3 worldPosition;

		// Token: 0x04003031 RID: 12337
		[Tooltip("World X position.")]
		public FsmFloat worldX;

		// Token: 0x04003032 RID: 12338
		[Tooltip("World Y position.")]
		public FsmFloat worldY;

		// Token: 0x04003033 RID: 12339
		[Tooltip("World Z position.")]
		public FsmFloat worldZ;

		// Token: 0x04003034 RID: 12340
		[Tooltip("Store the screen position in a Vector3 Variable. Z will equal zero.")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeScreenPoint;

		// Token: 0x04003035 RID: 12341
		[Tooltip("Store the screen X position in a Float Variable.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeScreenX;

		// Token: 0x04003036 RID: 12342
		[Tooltip("Store the screen Y position in a Float Variable.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeScreenY;

		// Token: 0x04003037 RID: 12343
		[Tooltip("Normalize screen coordinates (0-1). Otherwise coordinates are in pixels.")]
		public FsmBool normalize;

		// Token: 0x04003038 RID: 12344
		[Tooltip("Repeat every frame")]
		public bool everyFrame;
	}
}
