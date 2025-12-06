using System;
using System.Collections.Generic;

// Token: 0x020004AE RID: 1198
public class ButtonControlInput
{
	// Token: 0x06002732 RID: 10034 RVA: 0x000B9F10 File Offset: 0x000B8110
	public ButtonControlInput(string axeName)
	{
		this._axeName = axeName;
		this._aditionalInputChanels = new List<IControlInput>();
	}

	// Token: 0x14000032 RID: 50
	// (add) Token: 0x06002733 RID: 10035 RVA: 0x000B9F7C File Offset: 0x000B817C
	// (remove) Token: 0x06002734 RID: 10036 RVA: 0x000B9F98 File Offset: 0x000B8198
	public event Action EventJustPressed = delegate()
	{
	};

	// Token: 0x14000033 RID: 51
	// (add) Token: 0x06002735 RID: 10037 RVA: 0x000B9FB4 File Offset: 0x000B81B4
	// (remove) Token: 0x06002736 RID: 10038 RVA: 0x000B9FD0 File Offset: 0x000B81D0
	public event Action EventJustReleased = delegate()
	{
	};

	// Token: 0x170005C7 RID: 1479
	// (get) Token: 0x06002737 RID: 10039 RVA: 0x000B9FEC File Offset: 0x000B81EC
	public bool Pressed
	{
		get
		{
			bool result;
			if (!cInput.GetButton(this._axeName))
			{
				result = this._aditionalInputChanels.Exists((IControlInput c) => c.Pressed);
			}
			else
			{
				result = true;
			}
			return result;
		}
	}

	// Token: 0x170005C8 RID: 1480
	// (get) Token: 0x06002738 RID: 10040 RVA: 0x000BA02C File Offset: 0x000B822C
	public bool JustPressed
	{
		get
		{
			bool result;
			if (!cInput.GetButtonDown(this._axeName))
			{
				result = this._aditionalInputChanels.Exists((IControlInput c) => c.JustPressed);
			}
			else
			{
				result = true;
			}
			return result;
		}
	}

	// Token: 0x170005C9 RID: 1481
	// (get) Token: 0x06002739 RID: 10041 RVA: 0x000BA06C File Offset: 0x000B826C
	public bool JustReleased
	{
		get
		{
			bool result;
			if (!cInput.GetButtonUp(this._axeName))
			{
				result = this._aditionalInputChanels.Exists((IControlInput c) => c.JustReleased);
			}
			else
			{
				result = true;
			}
			return result;
		}
	}

	// Token: 0x0600273A RID: 10042 RVA: 0x000BA0AC File Offset: 0x000B82AC
	public void Update()
	{
		if (this.JustPressed)
		{
			this.EventJustPressed();
		}
		if (this.JustReleased)
		{
			this.EventJustReleased();
		}
	}

	// Token: 0x0600273B RID: 10043 RVA: 0x000BA0E8 File Offset: 0x000B82E8
	public void AddAditionalInputChannel(IControlInput inputChannel)
	{
		this._aditionalInputChanels.Add(inputChannel);
	}

	// Token: 0x0600273C RID: 10044 RVA: 0x000BA0F8 File Offset: 0x000B82F8
	public void RemoveAditionalInputChannel(IControlInput inputChannel)
	{
		if (this._aditionalInputChanels.Contains(inputChannel))
		{
			this._aditionalInputChanels.Remove(inputChannel);
		}
	}

	// Token: 0x04001C2E RID: 7214
	private string _axeName;

	// Token: 0x04001C2F RID: 7215
	private List<IControlInput> _aditionalInputChanels;
}
