using System;
using UnityEngine;

// Token: 0x02000BC2 RID: 3010
[RequireComponent(typeof(UITexture))]
[RequireComponent(typeof(SphereCollider))]
public class CircleButtonExtended : MonoBehaviour
{
	// Token: 0x06005A6A RID: 23146 RVA: 0x0019BE08 File Offset: 0x0019A008
	private void Awake()
	{
		this._sphereColliderRadius = base.GetComponent<SphereCollider>().radius;
	}

	// Token: 0x06005A6B RID: 23147 RVA: 0x0019BE1C File Offset: 0x0019A01C
	public void OnButtonInteraction(bool isDown)
	{
		if (!this._pressed && isDown)
		{
			this.FeedbackButtonPressed();
			this.ButtonTouchDown();
		}
		else if (this._pressed && !isDown)
		{
			this.FeedbackButtonReleased();
		}
		this._pressed = isDown;
	}

	// Token: 0x06005A6C RID: 23148 RVA: 0x0019BE6C File Offset: 0x0019A06C
	public virtual void ButtonTouchDown()
	{
	}

	// Token: 0x06005A6D RID: 23149 RVA: 0x0019BE70 File Offset: 0x0019A070
	public bool isPressed()
	{
		return this._pressed;
	}

	// Token: 0x06005A6E RID: 23150 RVA: 0x0019BE78 File Offset: 0x0019A078
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(base.transform.position, this.ButtonRadius);
	}

	// Token: 0x06005A6F RID: 23151 RVA: 0x0019BEA8 File Offset: 0x0019A0A8
	public void Enable()
	{
		base.GetComponent<SphereCollider>().radius = this._sphereColliderRadius;
	}

	// Token: 0x06005A70 RID: 23152 RVA: 0x0019BEBC File Offset: 0x0019A0BC
	public void Disable()
	{
		base.GetComponent<SphereCollider>().radius = 0f;
	}

	// Token: 0x06005A71 RID: 23153 RVA: 0x0019BED0 File Offset: 0x0019A0D0
	public bool IsDisable()
	{
		return base.GetComponent<SphereCollider>().radius == 0f;
	}

	// Token: 0x06005A72 RID: 23154 RVA: 0x0019BEE4 File Offset: 0x0019A0E4
	public void RefreshColor()
	{
		Color colorTune = this._colorTune;
		Color backgroundColor = this._baseColor * this._colorTune;
		this.ChangeColor(colorTune, backgroundColor);
	}

	// Token: 0x06005A73 RID: 23155 RVA: 0x0019BF14 File Offset: 0x0019A114
	public void SetBaseColor(Color baseColor)
	{
		if (this._baseColor != baseColor)
		{
			this._baseColor = baseColor;
			this.RefreshColor();
		}
	}

	// Token: 0x06005A74 RID: 23156 RVA: 0x0019BF34 File Offset: 0x0019A134
	private void FeedbackButtonPressed()
	{
		this._colorTune = new Color(0.5f, 0.5f, 0.5f);
		this.RefreshColor();
	}

	// Token: 0x06005A75 RID: 23157 RVA: 0x0019BF64 File Offset: 0x0019A164
	private void FeedbackButtonReleased()
	{
		this._colorTune = Color.white;
		this.RefreshColor();
	}

	// Token: 0x06005A76 RID: 23158 RVA: 0x0019BF78 File Offset: 0x0019A178
	private void ChangeColor(Color iconColor, Color backgroundColor)
	{
		UITexture component = base.GetComponent<UITexture>();
		if (component != null)
		{
			component.color = iconColor;
		}
		UISprite component2 = base.GetComponent<UISprite>();
		if (component2 != null)
		{
			component2.color = iconColor;
		}
		if (this.Background != null)
		{
			this.Background.GetComponent<UISprite>().color = backgroundColor;
		}
	}

	// Token: 0x06005A77 RID: 23159 RVA: 0x0019BFDC File Offset: 0x0019A1DC
	public Vector3 GetButtonBounds()
	{
		return this.Background.GetComponent<UISprite>().CalculateBounds().size;
	}

	// Token: 0x04004B49 RID: 19273
	public GameObject Background;

	// Token: 0x04004B4A RID: 19274
	public float ButtonRadius;

	// Token: 0x04004B4B RID: 19275
	private bool _pressed;

	// Token: 0x04004B4C RID: 19276
	private float _sphereColliderRadius;

	// Token: 0x04004B4D RID: 19277
	private Color _baseColor = Color.white;

	// Token: 0x04004B4E RID: 19278
	private Color _colorTune = Color.white;
}
