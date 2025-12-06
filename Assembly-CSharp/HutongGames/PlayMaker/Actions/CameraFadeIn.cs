using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000643 RID: 1603
	[ActionCategory(ActionCategory.Camera)]
	[Tooltip("Fade from a fullscreen Color. NOTE: Uses OnGUI so requires a PlayMakerGUI component in the scene.")]
	public class CameraFadeIn : FsmStateAction
	{
		// Token: 0x060034CD RID: 13517 RVA: 0x000E6C1C File Offset: 0x000E4E1C
		public override void Reset()
		{
			this.color = Color.black;
			this.time = 1f;
			this.finishEvent = null;
		}

		// Token: 0x060034CE RID: 13518 RVA: 0x000E6C48 File Offset: 0x000E4E48
		public override void OnEnter()
		{
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.currentTime = 0f;
			this.colorLerp = this.color.Value;
		}

		// Token: 0x060034CF RID: 13519 RVA: 0x000E6C74 File Offset: 0x000E4E74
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
			this.colorLerp = Color.Lerp(this.color.Value, Color.clear, this.currentTime / this.time.Value);
			if (this.currentTime > this.time.Value)
			{
				if (this.finishEvent != null)
				{
					base.Fsm.Event(this.finishEvent);
				}
				base.Finish();
			}
		}

		// Token: 0x060034D0 RID: 13520 RVA: 0x000E6D1C File Offset: 0x000E4F1C
		public override void OnGUI()
		{
			Color color = GUI.color;
			GUI.color = this.colorLerp;
			GUI.DrawTexture(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), ActionHelpers.WhiteTexture);
			GUI.color = color;
		}

		// Token: 0x040025DB RID: 9691
		[Tooltip("Color to fade from. E.g., Fade up from black.")]
		[RequiredField]
		public FsmColor color;

		// Token: 0x040025DC RID: 9692
		[Tooltip("Fade in time in seconds.")]
		[HasFloatSlider(0f, 10f)]
		[RequiredField]
		public FsmFloat time;

		// Token: 0x040025DD RID: 9693
		[Tooltip("Event to send when finished.")]
		public FsmEvent finishEvent;

		// Token: 0x040025DE RID: 9694
		[Tooltip("Ignore TimeScale. Useful if the game is paused.")]
		public bool realTime;

		// Token: 0x040025DF RID: 9695
		private float startTime;

		// Token: 0x040025E0 RID: 9696
		private float currentTime;

		// Token: 0x040025E1 RID: 9697
		private Color colorLerp;
	}
}
