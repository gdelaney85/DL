using System;
using UnityEngine;

// Token: 0x02000A9C RID: 2716
public class HighScoreWonObjectController : MonoBehaviour
{
	// Token: 0x06005025 RID: 20517 RVA: 0x0016D700 File Offset: 0x0016B900
	public void Init(int value, bool won, bool withConfetti)
	{
		this.WonObject.SetActive(won);
		this.SoCloseObject.SetActive(!won);
		this.Confetti.SetActive(withConfetti);
		string text = PrototypeHelper.FormatValueWithPoints(value);
		this.GemLabel.SetText(text + "x", false);
		this.CoinLabel.SetText(text, false);
		this.DescLabel.SetKey((!won) ? "tid_high_score_so_close" : "tid_high_score_won", false);
	}

	// Token: 0x04003FFD RID: 16381
	public GameObject WonObject;

	// Token: 0x04003FFE RID: 16382
	public GameObject SoCloseObject;

	// Token: 0x04003FFF RID: 16383
	public UILabel GemLabel;

	// Token: 0x04004000 RID: 16384
	public UILabel CoinLabel;

	// Token: 0x04004001 RID: 16385
	public UILabel DescLabel;

	// Token: 0x04004002 RID: 16386
	public GameObject Confetti;
}
