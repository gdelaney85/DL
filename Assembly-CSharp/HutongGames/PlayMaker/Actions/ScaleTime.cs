using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007CB RID: 1995
	[ActionCategory(ActionCategory.Time)]
	[Tooltip("Scales time: 1 = normal, 0.5 = half speed, 2 = double speed.")]
	public class ScaleTime : FsmStateAction
	{
		// Token: 0x06003B54 RID: 15188 RVA: 0x000FDA10 File Offset: 0x000FBC10
		public override void Reset()
		{
			this.timeScale = 1f;
			this.adjustFixedDeltaTime = true;
			this.everyFrame = false;
		}

		// Token: 0x06003B55 RID: 15189 RVA: 0x000FDA38 File Offset: 0x000FBC38
		public override void OnEnter()
		{
			this.DoTimeScale();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003B56 RID: 15190 RVA: 0x000FDA54 File Offset: 0x000FBC54
		public override void OnUpdate()
		{
			this.DoTimeScale();
		}

		// Token: 0x06003B57 RID: 15191 RVA: 0x000FDA5C File Offset: 0x000FBC5C
		private void DoTimeScale()
		{
			Time.timeScale = this.timeScale.Value;
			Time.fixedDeltaTime = 0.02f * Time.timeScale;
		}

		// Token: 0x04002CEE RID: 11502
		[Tooltip("Scales time: 1 = normal, 0.5 = half speed, 2 = double speed.")]
		[HasFloatSlider(0f, 4f)]
		[RequiredField]
		public FsmFloat timeScale;

		// Token: 0x04002CEF RID: 11503
		[Tooltip("Adjust the fixed physics time step to match the time scale.")]
		public FsmBool adjustFixedDeltaTime;

		// Token: 0x04002CF0 RID: 11504
		[Tooltip("Repeat every frame. Useful when animating the value.")]
		public bool everyFrame;
	}
}
