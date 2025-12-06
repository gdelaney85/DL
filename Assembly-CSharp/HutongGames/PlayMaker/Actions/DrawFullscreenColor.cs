using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000677 RID: 1655
	[Tooltip("Fills the screen with a Color. NOTE: Uses OnGUI so you need a PlayMakerGUI component in the scene.")]
	[ActionCategory(ActionCategory.GUI)]
	public class DrawFullscreenColor : FsmStateAction
	{
		// Token: 0x060035A4 RID: 13732 RVA: 0x000E9754 File Offset: 0x000E7954
		public override void Reset()
		{
			this.color = Color.white;
		}

		// Token: 0x060035A5 RID: 13733 RVA: 0x000E9768 File Offset: 0x000E7968
		public override void OnGUI()
		{
			Color color = GUI.color;
			GUI.color = this.color.Value;
			GUI.DrawTexture(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), ActionHelpers.WhiteTexture);
			GUI.color = color;
		}

		// Token: 0x0400269E RID: 9886
		[Tooltip("Color. NOTE: Uses OnGUI so you need a PlayMakerGUI component in the scene.")]
		[RequiredField]
		public FsmColor color;
	}
}
