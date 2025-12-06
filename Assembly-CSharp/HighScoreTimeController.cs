using System;
using UnityEngine;

// Token: 0x02000A9B RID: 2715
public class HighScoreTimeController : MonoBehaviour
{
	// Token: 0x06005023 RID: 20515 RVA: 0x0016D6A0 File Offset: 0x0016B8A0
	private void Update()
	{
		if (UserState.Instance.GetTimeToResetMicroSerie() > 0)
		{
			this.timeLabel.SetKey("tid_time_left", false, new string[]
			{
				PrototypeHelper.FormatTimeHourMinSec((float)UserState.Instance.GetTimeToResetMicroSerie())
			});
		}
		else
		{
			this.timeLabel.Clear();
		}
	}

	// Token: 0x04003FFC RID: 16380
	public UILabel timeLabel;
}
