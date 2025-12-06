using System;
using UnityEngine;

// Token: 0x02000BC3 RID: 3011
public class ControlButton : MonoBehaviour
{
	// Token: 0x06005A79 RID: 23161 RVA: 0x0019C00C File Offset: 0x0019A20C
	private void OnPress(bool isDown)
	{
		if (!this._pressed && isDown)
		{
			this.TouchDown();
		}
		this._pressed = isDown;
	}

	// Token: 0x06005A7A RID: 23162 RVA: 0x0019C02C File Offset: 0x0019A22C
	public virtual void TouchDown()
	{
	}

	// Token: 0x06005A7B RID: 23163 RVA: 0x0019C030 File Offset: 0x0019A230
	public bool isPressed()
	{
		return this._pressed;
	}

	// Token: 0x04004B4F RID: 19279
	private bool _pressed;
}
