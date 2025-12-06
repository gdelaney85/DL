using System;
using UnityEngine;

// Token: 0x02000BEB RID: 3051
public class ShieldVisualController : MonoBehaviour
{
	// Token: 0x06005BA2 RID: 23458 RVA: 0x001A0BD4 File Offset: 0x0019EDD4
	private void Start()
	{
		if (this.debugging)
		{
			this.Init(6f);
		}
	}

	// Token: 0x06005BA3 RID: 23459 RVA: 0x001A0BEC File Offset: 0x0019EDEC
	public void Init(float end)
	{
		this.initTime = Time.time;
		this.endTime = end;
		this.col = this.rend.material.GetColor("_Color");
		this.inited = true;
	}

	// Token: 0x06005BA4 RID: 23460 RVA: 0x001A0C30 File Offset: 0x0019EE30
	private void Update()
	{
		if (!this.inited)
		{
			return;
		}
		if (this.debugging && Time.time >= this.initTime + this.endTime)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float num = -1f;
		float t = Mathf.Clamp((Time.time - this.initTime) / this.endTime, 0f, 1f);
		if (Time.time > this.initTime + this.endTime - this.timeToSlowBlink)
		{
			num = Mathf.Lerp(this.timeBetweenBlinkS, this.timeBetweenBlinkF, t);
		}
		if (num < 0f)
		{
			return;
		}
		float f = (Time.time - this.initTime) * (3.1415927f / num);
		float num2 = Mathf.Sin(f) * this.alphaMax;
		num2 = ((num2 >= 0f) ? num2 : (-num2));
		this.col.a = num2;
		this.rend.material.SetColor("_Color", this.col);
	}

	// Token: 0x04004C32 RID: 19506
	public bool debugging;

	// Token: 0x04004C33 RID: 19507
	private float initTime;

	// Token: 0x04004C34 RID: 19508
	private float endTime;

	// Token: 0x04004C35 RID: 19509
	public float timeToSlowBlink = 4f;

	// Token: 0x04004C36 RID: 19510
	public float timeBetweenBlinkS = 1.2f;

	// Token: 0x04004C37 RID: 19511
	public float timeBetweenBlinkF = 0.3f;

	// Token: 0x04004C38 RID: 19512
	private float alphaMax = 0.3019608f;

	// Token: 0x04004C39 RID: 19513
	public MeshRenderer rend;

	// Token: 0x04004C3A RID: 19514
	private Color col;

	// Token: 0x04004C3B RID: 19515
	private bool inited;
}
