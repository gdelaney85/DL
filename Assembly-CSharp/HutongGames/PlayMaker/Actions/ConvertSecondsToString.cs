using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200065B RID: 1627
	[ActionCategory(ActionCategory.Convert)]
	[HelpUrl("http://hutonggames.com/playmakerforum/index.php?topic=1711.0")]
	[Tooltip("Converts Seconds to a String value representing the time.")]
	public class ConvertSecondsToString : FsmStateAction
	{
		// Token: 0x06003548 RID: 13640 RVA: 0x000E85C0 File Offset: 0x000E67C0
		public override void Reset()
		{
			this.secondsVariable = null;
			this.stringVariable = null;
			this.everyFrame = false;
			this.format = "{1:D2}h:{2:D2}m:{3:D2}s:{10}ms";
		}

		// Token: 0x06003549 RID: 13641 RVA: 0x000E85E8 File Offset: 0x000E67E8
		public override void OnEnter()
		{
			this.DoConvertSecondsToString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x000E8604 File Offset: 0x000E6804
		public override void OnUpdate()
		{
			this.DoConvertSecondsToString();
		}

		// Token: 0x0600354B RID: 13643 RVA: 0x000E860C File Offset: 0x000E680C
		private void DoConvertSecondsToString()
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds((double)this.secondsVariable.Value);
			string text = timeSpan.Milliseconds.ToString("D3").PadLeft(2, '0');
			text = text.Substring(0, 2);
			this.stringVariable.Value = string.Format(this.format.Value, new object[]
			{
				timeSpan.Days,
				timeSpan.Hours,
				timeSpan.Minutes,
				timeSpan.Seconds,
				timeSpan.Milliseconds,
				timeSpan.TotalDays,
				timeSpan.TotalHours,
				timeSpan.TotalMinutes,
				timeSpan.TotalSeconds,
				timeSpan.TotalMilliseconds,
				text
			});
		}

		// Token: 0x0400264D RID: 9805
		[Tooltip("The seconds variable to convert.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat secondsVariable;

		// Token: 0x0400264E RID: 9806
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("A string variable to store the time value.")]
		public FsmString stringVariable;

		// Token: 0x0400264F RID: 9807
		[RequiredField]
		[Tooltip("Format. 0 for days, 1 is for hours, 2 for minutes, 3 for seconds and 4 for milliseconds. 5 for total days, 6 for total hours, 7 for total minutes, 8 for total seconds, 9 for total milliseconds, 10 for two digits milliseconds. so {2:D2} would just show the seconds of the current time, NOT the grand total number of seconds, the grand total of seconds would be {8:F0}")]
		public FsmString format;

		// Token: 0x04002650 RID: 9808
		[Tooltip("Repeat every frame. Useful if the seconds variable is changing.")]
		public bool everyFrame;
	}
}
