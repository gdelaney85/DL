using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001A4 RID: 420
	internal abstract class BaseReferenceHolder : IDisposable
	{
		// Token: 0x06000D93 RID: 3475 RVA: 0x0002C770 File Offset: 0x0002A970
		public BaseReferenceHolder(IntPtr pointer)
		{
			this.mSelfPointer = PInvokeUtilities.CheckNonNull(new HandleRef(this, pointer));
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x0002C798 File Offset: 0x0002A998
		protected bool IsDisposed()
		{
			return PInvokeUtilities.IsNull(this.mSelfPointer);
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x0002C7A8 File Offset: 0x0002A9A8
		protected HandleRef SelfPtr()
		{
			if (this.IsDisposed())
			{
				throw new InvalidOperationException("Attempted to use object after it was cleaned up");
			}
			return this.mSelfPointer;
		}

		// Token: 0x06000D97 RID: 3479
		protected abstract void CallDispose(HandleRef selfPointer);

		// Token: 0x06000D98 RID: 3480 RVA: 0x0002C7C8 File Offset: 0x0002A9C8
		~BaseReferenceHolder()
		{
			this.Dispose(true);
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x0002C804 File Offset: 0x0002AA04
		public void Dispose()
		{
			this.Dispose(false);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x0002C814 File Offset: 0x0002AA14
		internal IntPtr AsPointer()
		{
			return this.SelfPtr().Handle;
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x0002C830 File Offset: 0x0002AA30
		private void Dispose(bool fromFinalizer)
		{
			if ((fromFinalizer || !BaseReferenceHolder._refs.ContainsKey(this.mSelfPointer)) && !PInvokeUtilities.IsNull(this.mSelfPointer))
			{
				this.CallDispose(this.mSelfPointer);
				this.mSelfPointer = new HandleRef(this, IntPtr.Zero);
			}
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x0002C888 File Offset: 0x0002AA88
		internal void ReferToMe()
		{
			BaseReferenceHolder._refs[this.SelfPtr()] = this;
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x0002C89C File Offset: 0x0002AA9C
		internal void ForgetMe()
		{
			if (BaseReferenceHolder._refs.ContainsKey(this.SelfPtr()))
			{
				BaseReferenceHolder._refs.Remove(this.SelfPtr());
				this.Dispose(false);
			}
		}

		// Token: 0x04000933 RID: 2355
		private static Dictionary<HandleRef, BaseReferenceHolder> _refs = new Dictionary<HandleRef, BaseReferenceHolder>();

		// Token: 0x04000934 RID: 2356
		private HandleRef mSelfPointer;
	}
}
