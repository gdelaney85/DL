using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x020005B4 RID: 1460
	public class Timer
	{
		// Token: 0x06003240 RID: 12864 RVA: 0x000D9E84 File Offset: 0x000D8084
		public Timer()
		{
			this._startTime = 0f;
			this._endTime = 0f;
		}

		// Token: 0x06003241 RID: 12865 RVA: 0x000D9EA4 File Offset: 0x000D80A4
		public void Wait(float waitTime)
		{
			this._startTime = Time.timeSinceLevelLoad;
			this._endTime = this._startTime + waitTime;
			this._isCanceled = false;
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06003242 RID: 12866 RVA: 0x000D9ED4 File Offset: 0x000D80D4
		public bool IsWaiting
		{
			get
			{
				return !this._isCanceled && Time.timeSinceLevelLoad < this._endTime;
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06003243 RID: 12867 RVA: 0x000D9EF0 File Offset: 0x000D80F0
		public bool IsFinished
		{
			get
			{
				return !this._isCanceled && Time.timeSinceLevelLoad >= this._endTime;
			}
		}

		// Token: 0x06003244 RID: 12868 RVA: 0x000D9F10 File Offset: 0x000D8110
		public void Cancel()
		{
			this._isCanceled = true;
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06003245 RID: 12869 RVA: 0x000D9F1C File Offset: 0x000D811C
		public float Delta
		{
			get
			{
				return Time.timeSinceLevelLoad - this._startTime;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06003246 RID: 12870 RVA: 0x000D9F2C File Offset: 0x000D812C
		public float DeltaNormalized
		{
			get
			{
				float value = this.Delta / (this._endTime - this._startTime);
				return Mathf.Clamp(value, 0f, 1f);
			}
		}

		// Token: 0x040022B2 RID: 8882
		private float _startTime;

		// Token: 0x040022B3 RID: 8883
		private float _endTime;

		// Token: 0x040022B4 RID: 8884
		private bool _isCanceled;
	}
}
