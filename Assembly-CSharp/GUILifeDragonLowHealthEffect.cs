using System;
using UnityEngine;

// Token: 0x020009FA RID: 2554
public class GUILifeDragonLowHealthEffect : MonoBehaviour
{
	// Token: 0x06004B97 RID: 19351 RVA: 0x001530F8 File Offset: 0x001512F8
	private void Start()
	{
		this._hsbHGreen = HSBColor.FromColor(Color.green).h;
		this._hsbHRed = HSBColor.FromColor(Color.red).h;
	}

	// Token: 0x06004B98 RID: 19352 RVA: 0x00153138 File Offset: 0x00151338
	private void OnEnable()
	{
		this._timeCounter = 0f;
	}

	// Token: 0x06004B99 RID: 19353 RVA: 0x00153148 File Offset: 0x00151348
	private void OnDisable()
	{
		if (this.HelathBarFrame != null)
		{
			this.HelathBarFrame.transform.localScale = Vector3.one;
		}
		if (this.HeathBarSprite != null)
		{
			this.HeathBarSprite.color = Color.green;
		}
		if (this.DragonFrame != null)
		{
			this.DragonFrame.transform.localScale = Vector3.one;
			this.DragonFrame.color = Color.white;
		}
	}

	// Token: 0x06004B9A RID: 19354 RVA: 0x001531D4 File Offset: 0x001513D4
	private void Update()
	{
		this._timeCounter += Time.deltaTime;
		if (this._timeCounter > 1.5f)
		{
			this._timeCounter -= 1.5f;
		}
		if (this._timeCounter < 0.5f)
		{
			Color color = Color.white;
			float h;
			float d;
			if (this._timeCounter < 0.25f)
			{
				float t = this._timeCounter / 0.25f;
				h = Mathf.Lerp(this._hsbHGreen, this._hsbHRed, t);
				color = Color.Lerp(Color.white, Color.red, t);
				d = Mathf.Lerp(1f, 1.3f, t);
			}
			else
			{
				float t2 = (this._timeCounter - 0.25f) / 0.25f;
				h = Mathf.Lerp(this._hsbHRed, this._hsbHGreen, t2);
				color = Color.Lerp(Color.red, Color.white, t2);
				d = Mathf.Lerp(1.3f, 1f, t2);
			}
			this.HelathBarFrame.transform.localScale = Vector3.one * d;
			this.DragonFrame.transform.localScale = Vector3.one * d;
			UIWidget heathBarSprite = this.HeathBarSprite;
			HSBColor hsbcolor = new HSBColor(h, 1f, 1f);
			heathBarSprite.color = hsbcolor.ToColor();
			this.DragonFrame.color = color;
		}
		else
		{
			this.HelathBarFrame.transform.localScale = Vector3.one;
			this.DragonFrame.transform.localScale = Vector3.one;
			this.HeathBarSprite.color = Color.green;
			this.DragonFrame.color = Color.white;
		}
	}

	// Token: 0x04003B31 RID: 15153
	private const float TimeBetweenEffect = 1.5f;

	// Token: 0x04003B32 RID: 15154
	private const float EffectTime = 0.5f;

	// Token: 0x04003B33 RID: 15155
	private const float ScaleFactor = 1.3f;

	// Token: 0x04003B34 RID: 15156
	public UISprite HelathBarFrame;

	// Token: 0x04003B35 RID: 15157
	public UISprite HeathBarSprite;

	// Token: 0x04003B36 RID: 15158
	public UISprite DragonFrame;

	// Token: 0x04003B37 RID: 15159
	private float _hsbHGreen;

	// Token: 0x04003B38 RID: 15160
	private float _hsbHRed;

	// Token: 0x04003B39 RID: 15161
	private float _timeCounter;
}
