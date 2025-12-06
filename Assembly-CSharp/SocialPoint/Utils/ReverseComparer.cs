using System;
using System.Collections.Generic;

namespace SocialPoint.Utils
{
	// Token: 0x020005A8 RID: 1448
	internal class ReverseComparer<TPriority> : IComparer<TPriority>
	{
		// Token: 0x060031AE RID: 12718 RVA: 0x000D8488 File Offset: 0x000D6688
		public ReverseComparer(IComparer<TPriority> comparer = null)
		{
			if (comparer == null)
			{
				comparer = Comparer<TPriority>.Default;
			}
			this._comparer = comparer;
		}

		// Token: 0x060031AF RID: 12719 RVA: 0x000D84A4 File Offset: 0x000D66A4
		public int Compare(TPriority x, TPriority y)
		{
			return -1 * this._comparer.Compare(x, y);
		}

		// Token: 0x0400228A RID: 8842
		private IComparer<TPriority> _comparer;
	}
}
