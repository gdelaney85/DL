using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A3A RID: 2618
public class StateMachineRestartDragon : MonoBehaviour
{
	// Token: 0x06004D65 RID: 19813 RVA: 0x0015BFD0 File Offset: 0x0015A1D0
	public void AddCallback(float time, Action callback)
	{
		this._callbacks.Add(new StateMachineRestartDragon.TimeCallback(time, callback));
	}

	// Token: 0x06004D66 RID: 19814 RVA: 0x0015BFE4 File Offset: 0x0015A1E4
	private void Update()
	{
		if (this._end || this._indexCallback == this._callbacks.Count)
		{
			return;
		}
		this.UpdateStates();
	}

	// Token: 0x06004D67 RID: 19815 RVA: 0x0015C01C File Offset: 0x0015A21C
	private void UpdateStates()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._callbacks[this._indexCallback].Delay)
		{
			if (this._callbacks[this._indexCallback].Callback != null)
			{
				this._callbacks[this._indexCallback].Callback();
			}
			this._deltaTime = 0f;
			this._indexCallback++;
			if (this._indexCallback == this._callbacks.Count)
			{
				this._end = true;
				UnityEngine.Object.Destroy(this);
			}
		}
	}

	// Token: 0x06004D68 RID: 19816 RVA: 0x0015C0D0 File Offset: 0x0015A2D0
	private void OnDisable()
	{
		this._end = true;
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x04003CB2 RID: 15538
	private List<StateMachineRestartDragon.TimeCallback> _callbacks = new List<StateMachineRestartDragon.TimeCallback>();

	// Token: 0x04003CB3 RID: 15539
	private float _deltaTime;

	// Token: 0x04003CB4 RID: 15540
	private int _indexCallback;

	// Token: 0x04003CB5 RID: 15541
	private bool _end;

	// Token: 0x02000A3B RID: 2619
	private class TimeCallback
	{
		// Token: 0x06004D69 RID: 19817 RVA: 0x0015C0E0 File Offset: 0x0015A2E0
		public TimeCallback(float delay, Action callback)
		{
			this.Delay = delay;
			this.Callback = callback;
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06004D6A RID: 19818 RVA: 0x0015C0F8 File Offset: 0x0015A2F8
		// (set) Token: 0x06004D6B RID: 19819 RVA: 0x0015C100 File Offset: 0x0015A300
		public float Delay { get; private set; }

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06004D6C RID: 19820 RVA: 0x0015C10C File Offset: 0x0015A30C
		// (set) Token: 0x06004D6D RID: 19821 RVA: 0x0015C114 File Offset: 0x0015A314
		public Action Callback { get; private set; }
	}
}
