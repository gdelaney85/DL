using System;
using UnityEngine;

// Token: 0x02000BDC RID: 3036
public class MortarBallBoss : MonoBehaviour
{
	// Token: 0x06005B45 RID: 23365 RVA: 0x0019F13C File Offset: 0x0019D33C
	public void Init(float maxTime, MoonBoss.CheckBlocksCallback callback)
	{
		this._callback = callback;
		this._maxTime = maxTime;
		this._started = true;
		this._currentTime = 0f;
	}

	// Token: 0x06005B46 RID: 23366 RVA: 0x0019F16C File Offset: 0x0019D36C
	private void Update()
	{
		if (!this._started)
		{
			return;
		}
		this._currentTime += Time.deltaTime;
		if (this._currentTime >= this._maxTime)
		{
			this._currentTime = 0f;
			this._started = false;
			if (this._callback != null)
			{
				this._callback(base.gameObject);
			}
			base.enabled = false;
		}
	}

	// Token: 0x04004BDB RID: 19419
	private float _maxTime;

	// Token: 0x04004BDC RID: 19420
	private float _currentTime;

	// Token: 0x04004BDD RID: 19421
	private MoonBoss.CheckBlocksCallback _callback;

	// Token: 0x04004BDE RID: 19422
	private bool _started;
}
