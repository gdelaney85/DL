using System;
using UnityEngine;

// Token: 0x02000BA7 RID: 2983
public class HeartBrakePiece : MonoBehaviour
{
	// Token: 0x06005986 RID: 22918 RVA: 0x001975D8 File Offset: 0x001957D8
	private void Start()
	{
		this.BreakDirection.Normalize();
		this._tex = base.GetComponent<UITexture>();
	}

	// Token: 0x06005987 RID: 22919 RVA: 0x001975F4 File Offset: 0x001957F4
	private void Update()
	{
		if (this._fadeOut && this._fadeCounter < this.AnimationTime)
		{
			this._tex.alpha = 1f - this._fadeCounter / this.AnimationTime;
			this._fadeCounter += Time.fixedDeltaTime;
		}
		else
		{
			this._tex.alpha = 0f;
		}
	}

	// Token: 0x06005988 RID: 22920 RVA: 0x00197664 File Offset: 0x00195864
	public void Break()
	{
		Vector3 vector = this.BreakDirection * 0.3f;
		vector.z = 0f;
		iTween.MoveBy(base.gameObject, iTween.Hash(new object[]
		{
			"amount",
			vector,
			"time",
			this.AnimationTime,
			"easetype",
			"easeOutQuad"
		}));
		this._fadeCounter = 0f;
		this._fadeOut = true;
	}

	// Token: 0x04004AEB RID: 19179
	public Vector2 BreakDirection;

	// Token: 0x04004AEC RID: 19180
	private float AnimationTime = 1f;

	// Token: 0x04004AED RID: 19181
	private bool _fadeOut;

	// Token: 0x04004AEE RID: 19182
	private float _fadeCounter;

	// Token: 0x04004AEF RID: 19183
	private UITexture _tex;
}
