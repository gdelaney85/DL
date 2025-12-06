using System;
using System.Collections.Generic;

namespace SocialPoint.Utils
{
	// Token: 0x020005A6 RID: 1446
	public class PriorityAction<T> : PriorityQueue<T, Action>
	{
		// Token: 0x060031A6 RID: 12710 RVA: 0x000D8344 File Offset: 0x000D6544
		public PriorityAction() : base(null)
		{
		}

		// Token: 0x060031A7 RID: 12711 RVA: 0x000D8350 File Offset: 0x000D6550
		public PriorityAction(PriorityAction<T> other) : base(other)
		{
		}

		// Token: 0x060031A8 RID: 12712 RVA: 0x000D835C File Offset: 0x000D655C
		public override object Clone()
		{
			return new PriorityAction<T>(this);
		}

		// Token: 0x060031A9 RID: 12713 RVA: 0x000D8364 File Offset: 0x000D6564
		public void Add(Action<T> action)
		{
			this._defaultAction = (Action<T>)Delegate.Combine(this._defaultAction, action);
		}

		// Token: 0x060031AA RID: 12714 RVA: 0x000D8380 File Offset: 0x000D6580
		public void Remove(Action<T> action)
		{
			this._defaultAction = (Action<T>)Delegate.Remove(this._defaultAction, action);
		}

		// Token: 0x060031AB RID: 12715 RVA: 0x000D839C File Offset: 0x000D659C
		public void Run()
		{
			SortedList<T, Queue<Action>> sortedList = base.CopyQueues();
			foreach (KeyValuePair<T, Queue<Action>> keyValuePair in sortedList)
			{
				if (this._defaultAction != null)
				{
					this._defaultAction(keyValuePair.Key);
				}
				foreach (Action action in keyValuePair.Value)
				{
					if (action != null)
					{
						action();
					}
				}
			}
		}

		// Token: 0x04002289 RID: 8841
		private Action<T> _defaultAction;
	}
}
