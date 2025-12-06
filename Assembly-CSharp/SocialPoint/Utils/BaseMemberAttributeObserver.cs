using System;

namespace SocialPoint.Utils
{
	// Token: 0x020005A2 RID: 1442
	public abstract class BaseMemberAttributeObserver<T, A> : IDisposable, ICloneable, IMemberAttributeObserver<A> where T : class where A : Attribute
	{
		// Token: 0x06003180 RID: 12672 RVA: 0x000D7C38 File Offset: 0x000D5E38
		public bool Supports(object obj, A attr)
		{
			return obj is T;
		}

		// Token: 0x06003181 RID: 12673 RVA: 0x000D7C50 File Offset: 0x000D5E50
		public object Apply(object obj, A attr)
		{
			T t = obj as T;
			if (t == null)
			{
				throw new InvalidOperationException(string.Format("Argument needs to be of type {0}", typeof(T).FullName));
			}
			return this.ApplyType(t, attr);
		}

		// Token: 0x06003182 RID: 12674 RVA: 0x000D7CA0 File Offset: 0x000D5EA0
		public virtual void Dispose()
		{
		}

		// Token: 0x06003183 RID: 12675
		public abstract object Clone();

		// Token: 0x06003184 RID: 12676
		protected abstract T ApplyType(T obj, A attr);
	}
}
