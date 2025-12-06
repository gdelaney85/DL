using System;
using UnityEngine;

// Token: 0x02000DC5 RID: 3525
public class WaitForSecondsUpdate : MonoBehaviour
{
	// Token: 0x06006BA3 RID: 27555 RVA: 0x001FA514 File Offset: 0x001F8714
	private void Update()
	{
		if (!this._start)
		{
			return;
		}
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this.MaxTime)
		{
			if (this.Callback != null)
			{
				try
				{
					this.Callback();
				}
				catch
				{
				}
			}
			if (this._destroyMono)
			{
				UnityEngine.Object.Destroy(this);
			}
			else
			{
				this._start = false;
			}
		}
	}

	// Token: 0x06006BA4 RID: 27556 RVA: 0x001FA5AC File Offset: 0x001F87AC
	public void DontDestroyMono()
	{
		this._destroyMono = false;
	}

	// Token: 0x06006BA5 RID: 27557 RVA: 0x001FA5B8 File Offset: 0x001F87B8
	public void PauseStart()
	{
		this._start = false;
		this._destroyMono = false;
	}

	// Token: 0x06006BA6 RID: 27558 RVA: 0x001FA5C8 File Offset: 0x001F87C8
	public void Restart()
	{
		this._deltaTime = 0f;
		this._start = true;
	}

	// Token: 0x04005ABD RID: 23229
	public float MaxTime = 0.5f;

	// Token: 0x04005ABE RID: 23230
	public Action Callback;

	// Token: 0x04005ABF RID: 23231
	private bool _destroyMono = true;

	// Token: 0x04005AC0 RID: 23232
	private float _deltaTime;

	// Token: 0x04005AC1 RID: 23233
	private bool _start = true;
}
