using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000644 RID: 1604
	[Tooltip("Fade to a fullscreen Color. NOTE: Uses OnGUI so requires a PlayMakerGUI component in the scene.")]
	[ActionCategory(ActionCategory.Camera)]
	public class CameraFadeOut : FsmStateAction
	{
		// Token: 0x060034D2 RID: 13522 RVA: 0x000E6D70 File Offset: 0x000E4F70
		public override void Reset()
		{
			this.color = Color.black;
			this.time = 1f;
			this.finishEvent = null;
		}

		// Token: 0x060034D3 RID: 13523 RVA: 0x000E6D9C File Offset: 0x000E4F9C
		public override void OnEnter()
		{
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.currentTime = 0f;
			this.colorLerp = Color.clear;
		}

		// Token: 0x060034D4 RID: 13524 RVA: 0x000E6DC0 File Offset: 0x000E4FC0
		public override void OnUpdate()
		{
			if (this.realTime)
			{
				this.currentTime = FsmTime.RealtimeSinceStartup - this.startTime;
			}
			else
			{
				this.currentTime += Time.deltaTime;
			}
			this.colorLerp = Color.Lerp(Color.clear, this.color.Value, this.currentTime / this.time.Value);
			if (this.currentTime > this.time.Value && this.finishEvent != null)
			{
				base.Fsm.Event(this.finishEvent);
			}
		}

		// Token: 0x060034D5 RID: 13525 RVA: 0x000E6E60 File Offset: 0x000E5060
		public override void OnGUI()
		{
			Color color = GUI.color;
			GUI.color = this.colorLerp;
			GUI.DrawTexture(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), ActionHelpers.WhiteTexture);
			GUI.color = color;
		}

		// Token: 0x040025E2 RID: 9698
		[RequiredField]
		[Tooltip("Color to fade to. E.g., Fade to black.")]
		public FsmColor color;

		// Token: 0x040025E3 RID: 9699
		[RequiredField]
		[HasFloatSlider(0f, 10f)]
		[Tooltip("Fade out time in seconds.")]
		public FsmFloat time;

		// Token: 0x040025E4 RID: 9700
		[Tooltip("Event to send when finished.")]
		public FsmEvent finishEvent;

		// Token: 0x040025E5 RID: 9701
		[Tooltip("Ignore TimeScale. Useful if the game is paused.")]
		public bool realTime;

		// Token: 0x040025E6 RID: 9702
		private float startTime;

		// Token: 0x040025E7 RID: 9703
		private float currentTime;

		// Token: 0x040025E8 RID: 9704
		private Color colorLerp;
	}
}
