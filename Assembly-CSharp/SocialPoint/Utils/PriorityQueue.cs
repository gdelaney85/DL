using System;
using System.Collections;
using System.Collections.Generic;

namespace SocialPoint.Utils
{
	// Token: 0x020005A9 RID: 1449
	public class PriorityQueue<TPriority, TValue> : IDisposable, IEnumerable, ICloneable, IEnumerable<TValue>
	{
		// Token: 0x060031B0 RID: 12720 RVA: 0x000D84B8 File Offset: 0x000D66B8
		public PriorityQueue(IComparer<TPriority> comparer = null)
		{
			this._queues = new SortedList<TPriority, Queue<TValue>>(new ReverseComparer<TPriority>(comparer));
		}

		// Token: 0x060031B1 RID: 12721 RVA: 0x000D84D4 File Offset: 0x000D66D4
		public PriorityQueue(PriorityQueue<TPriority, TValue> other)
		{
			this._queues = other.CopyQueues();
		}

		// Token: 0x060031B2 RID: 12722 RVA: 0x000D84E8 File Offset: 0x000D66E8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060031B3 RID: 12723 RVA: 0x000D84F0 File Offset: 0x000D66F0
		protected SortedList<TPriority, Queue<TValue>> CopyQueues()
		{
			SortedList<TPriority, Queue<TValue>> sortedList = new SortedList<TPriority, Queue<TValue>>(this._queues.Comparer);
			foreach (KeyValuePair<TPriority, Queue<TValue>> keyValuePair in this._queues)
			{
				sortedList[keyValuePair.Key] = new Queue<TValue>(keyValuePair.Value);
			}
			return sortedList;
		}

		// Token: 0x060031B4 RID: 12724 RVA: 0x000D8578 File Offset: 0x000D6778
		public void Dispose()
		{
			this.Clear();
		}

		// Token: 0x060031B5 RID: 12725 RVA: 0x000D8580 File Offset: 0x000D6780
		public virtual object Clone()
		{
			return new PriorityQueue<TPriority, TValue>(this);
		}

		// Token: 0x060031B6 RID: 12726 RVA: 0x000D8588 File Offset: 0x000D6788
		public void Add(TPriority priority, TValue obj)
		{
			Queue<TValue> queue;
			if (!this._queues.TryGetValue(priority, out queue))
			{
				queue = new Queue<TValue>();
				this._queues.Add(priority, queue);
			}
			queue.Enqueue(obj);
		}

		// Token: 0x060031B7 RID: 12727 RVA: 0x000D85C4 File Offset: 0x000D67C4
		[Obsolete("Use Add")]
		public void Enqueue(TPriority priority, TValue obj)
		{
			this.Add(priority, obj);
		}

		// Token: 0x060031B8 RID: 12728 RVA: 0x000D85D0 File Offset: 0x000D67D0
		public TValue Remove()
		{
			foreach (KeyValuePair<TPriority, Queue<TValue>> keyValuePair in this._queues)
			{
				if (keyValuePair.Value.Count > 0)
				{
					return keyValuePair.Value.Dequeue();
				}
			}
			return default(TValue);
		}

		// Token: 0x060031B9 RID: 12729 RVA: 0x000D865C File Offset: 0x000D685C
		[Obsolete("Use Remove")]
		public TValue Dequeue()
		{
			return this.Remove();
		}

		// Token: 0x060031BA RID: 12730 RVA: 0x000D8664 File Offset: 0x000D6864
		public bool Remove(TValue value)
		{
			bool result = false;
			for (int i = 0; i < this._queues.Count; i++)
			{
				TPriority key = this._queues.Keys[i];
				if (this._queues[key].Contains(value))
				{
					result = true;
					Queue<TValue> queue = new Queue<TValue>();
					foreach (TValue tvalue in this._queues[key])
					{
						if (!EqualityComparer<TValue>.Default.Equals(tvalue, value))
						{
							queue.Enqueue(tvalue);
						}
					}
					this._queues[key] = queue;
				}
			}
			return result;
		}

		// Token: 0x060031BB RID: 12731 RVA: 0x000D8744 File Offset: 0x000D6944
		public IEnumerator<TValue> GetEnumerator()
		{
			foreach (KeyValuePair<TPriority, Queue<TValue>> currQueue in this._queues)
			{
				foreach (TValue obj in currQueue.Value)
				{
					yield return obj;
				}
			}
			yield break;
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x060031BC RID: 12732 RVA: 0x000D8760 File Offset: 0x000D6960
		[Obsolete("iterate over the queue")]
		public IEnumerable<TValue> All
		{
			get
			{
				return (IEnumerable<TValue>)this.GetEnumerator();
			}
		}

		// Token: 0x060031BD RID: 12733 RVA: 0x000D8770 File Offset: 0x000D6970
		public void Clear()
		{
			this._queues.Clear();
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x060031BE RID: 12734 RVA: 0x000D8780 File Offset: 0x000D6980
		public int Count
		{
			get
			{
				int num = 0;
				foreach (KeyValuePair<TPriority, Queue<TValue>> keyValuePair in this._queues)
				{
					num += keyValuePair.Value.Count;
				}
				return num;
			}
		}

		// Token: 0x0400228B RID: 8843
		protected SortedList<TPriority, Queue<TValue>> _queues;
	}
}
