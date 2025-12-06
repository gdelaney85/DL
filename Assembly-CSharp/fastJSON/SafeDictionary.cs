using System;
using System.Collections.Generic;

namespace fastJSON
{
	// Token: 0x020004A1 RID: 1185
	public sealed class SafeDictionary<TKey, TValue>
	{
		// Token: 0x060026CD RID: 9933 RVA: 0x000B8C94 File Offset: 0x000B6E94
		public SafeDictionary(int capacity)
		{
			this._Dictionary = new Dictionary<TKey, TValue>(capacity);
		}

		// Token: 0x060026CE RID: 9934 RVA: 0x000B8CB4 File Offset: 0x000B6EB4
		public SafeDictionary()
		{
			this._Dictionary = new Dictionary<TKey, TValue>();
		}

		// Token: 0x060026CF RID: 9935 RVA: 0x000B8CD4 File Offset: 0x000B6ED4
		public bool TryGetValue(TKey key, out TValue value)
		{
			object padlock = this._Padlock;
			bool result;
			lock (padlock)
			{
				result = this._Dictionary.TryGetValue(key, out value);
			}
			return result;
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x060026D0 RID: 9936 RVA: 0x000B8D2C File Offset: 0x000B6F2C
		public int Count
		{
			get
			{
				object padlock = this._Padlock;
				int count;
				lock (padlock)
				{
					count = this._Dictionary.Count;
				}
				return count;
			}
		}

		// Token: 0x170005BE RID: 1470
		public TValue this[TKey key]
		{
			get
			{
				object padlock = this._Padlock;
				TValue result;
				lock (padlock)
				{
					result = this._Dictionary[key];
				}
				return result;
			}
			set
			{
				object padlock = this._Padlock;
				lock (padlock)
				{
					this._Dictionary[key] = value;
				}
			}
		}

		// Token: 0x060026D3 RID: 9939 RVA: 0x000B8E28 File Offset: 0x000B7028
		public void Add(TKey key, TValue value)
		{
			object padlock = this._Padlock;
			lock (padlock)
			{
				if (!this._Dictionary.ContainsKey(key))
				{
					this._Dictionary.Add(key, value);
				}
			}
		}

		// Token: 0x04001C21 RID: 7201
		private readonly object _Padlock = new object();

		// Token: 0x04001C22 RID: 7202
		private readonly Dictionary<TKey, TValue> _Dictionary;
	}
}
