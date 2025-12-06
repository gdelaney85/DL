using System;
using UnityEngine;

// Token: 0x02000A99 RID: 2713
public class HighScoreNumController : MonoBehaviour
{
	// Token: 0x0600501E RID: 20510 RVA: 0x0016D3D8 File Offset: 0x0016B5D8
	public void Init(int score, bool highScore, bool modifiyColor = true)
	{
		if (highScore)
		{
			this.scoreLabel.SetKey("tid_high_score_your_newscore", false, new string[]
			{
				PrototypeHelper.FormatValueWithPoints(score)
			});
		}
		else
		{
			this.scoreLabel.SetKey("tid_high_score_your_score", false, new string[]
			{
				PrototypeHelper.FormatValueWithPoints(score)
			});
		}
		this.star1.SetActive(highScore);
		this.star2.SetActive(highScore);
	}

	// Token: 0x04003FEE RID: 16366
	public UILabel scoreLabel;

	// Token: 0x04003FEF RID: 16367
	public GameObject star1;

	// Token: 0x04003FF0 RID: 16368
	public GameObject star2;
}
