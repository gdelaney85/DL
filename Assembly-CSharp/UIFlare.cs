using System;
using UnityEngine;

// Token: 0x02000AE0 RID: 2784
[RequireComponent(typeof(UISprite))]
public class UIFlare : MonoBehaviour
{
	// Token: 0x06005264 RID: 21092 RVA: 0x0017BA1C File Offset: 0x00179C1C
	private void Start()
	{
		this._sprite = base.GetComponent<UISprite>();
		this._sprite.enabled = false;
		this._sprite.alpha = 0f;
	}

	// Token: 0x06005265 RID: 21093 RVA: 0x0017BA54 File Offset: 0x00179C54
	public void Show(float disappearRatio)
	{
		base.gameObject.SetActive(true);
		this._disappearRatio = disappearRatio;
		this._first = true;
		this._sprite.enabled = true;
		this._sprite.alpha = 1f;
	}

	// Token: 0x06005266 RID: 21094 RVA: 0x0017BA98 File Offset: 0x00179C98
	private void Update()
	{
		if (this._sprite.alpha > 0f)
		{
			if (this._first)
			{
				this._first = false;
			}
			else
			{
				this._sprite.alpha = Mathf.Max(0f, this._sprite.alpha - this._disappearRatio);
			}
		}
	}

	// Token: 0x040042DB RID: 17115
	private UISprite _sprite;

	// Token: 0x040042DC RID: 17116
	private float _disappearRatio = 0.1f;

	// Token: 0x040042DD RID: 17117
	private bool _first;
}
