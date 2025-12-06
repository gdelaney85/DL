using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006A4 RID: 1700
	[Tooltip("Begin a GUILayout area that follows the specified game object. Useful for overlays (e.g., playerName). NOTE: Block must end with a corresponding GUILayoutEndArea.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutBeginAreaFollowObject : FsmStateAction
	{
		// Token: 0x0600365B RID: 13915 RVA: 0x000EBF58 File Offset: 0x000EA158
		public override void Reset()
		{
			this.gameObject = null;
			this.offsetLeft = 0f;
			this.offsetTop = 0f;
			this.width = 1f;
			this.height = 1f;
			this.normalized = true;
			this.style = string.Empty;
		}

		// Token: 0x0600365C RID: 13916 RVA: 0x000EBFC8 File Offset: 0x000EA1C8
		public override void OnGUI()
		{
			GameObject value = this.gameObject.Value;
			if (value == null || Camera.main == null)
			{
				GUILayoutBeginAreaFollowObject.DummyBeginArea();
				return;
			}
			Vector3 position = value.transform.position;
			if (Camera.main.transform.InverseTransformPoint(position).z < 0f)
			{
				GUILayoutBeginAreaFollowObject.DummyBeginArea();
				return;
			}
			Vector2 vector = Camera.main.WorldToScreenPoint(position);
			float x = vector.x + ((!this.normalized.Value) ? this.offsetLeft.Value : (this.offsetLeft.Value * (float)Screen.width));
			float y = vector.y + ((!this.normalized.Value) ? this.offsetTop.Value : (this.offsetTop.Value * (float)Screen.width));
			Rect screenRect = new Rect(x, y, this.width.Value, this.height.Value);
			if (this.normalized.Value)
			{
				screenRect.width *= (float)Screen.width;
				screenRect.height *= (float)Screen.height;
			}
			screenRect.y = (float)Screen.height - screenRect.y;
			GUILayout.BeginArea(screenRect, this.style.Value);
		}

		// Token: 0x0600365D RID: 13917 RVA: 0x000EC140 File Offset: 0x000EA340
		private static void DummyBeginArea()
		{
			GUILayout.BeginArea(default(Rect));
		}

		// Token: 0x0400276C RID: 10092
		[RequiredField]
		[Tooltip("The GameObject to follow.")]
		public FsmGameObject gameObject;

		// Token: 0x0400276D RID: 10093
		[RequiredField]
		public FsmFloat offsetLeft;

		// Token: 0x0400276E RID: 10094
		[RequiredField]
		public FsmFloat offsetTop;

		// Token: 0x0400276F RID: 10095
		[RequiredField]
		public FsmFloat width;

		// Token: 0x04002770 RID: 10096
		[RequiredField]
		public FsmFloat height;

		// Token: 0x04002771 RID: 10097
		[Tooltip("Use normalized screen coordinates (0-1).")]
		public FsmBool normalized;

		// Token: 0x04002772 RID: 10098
		[Tooltip("Optional named style in the current GUISkin")]
		public FsmString style;
	}
}
