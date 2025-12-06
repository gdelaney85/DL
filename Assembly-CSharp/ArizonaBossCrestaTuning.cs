using System;
using UnityEngine;

// Token: 0x02000A1E RID: 2590
public class ArizonaBossCrestaTuning : MonoBehaviour
{
	// Token: 0x06004CD4 RID: 19668 RVA: 0x0015912C File Offset: 0x0015732C
	private void Update()
	{
		this._time += Time.deltaTime;
		Color color = Color.Lerp(this.From, this.To, 0.5f * (1f + Mathf.Sin(this._time * this.Speed)));
		this.Mat.SetColor("_ColorLow", color);
	}

	// Token: 0x04003C2A RID: 15402
	public Material Mat;

	// Token: 0x04003C2B RID: 15403
	public Color From;

	// Token: 0x04003C2C RID: 15404
	public Color To;

	// Token: 0x04003C2D RID: 15405
	public float Speed = 2f;

	// Token: 0x04003C2E RID: 15406
	private float _time;
}
