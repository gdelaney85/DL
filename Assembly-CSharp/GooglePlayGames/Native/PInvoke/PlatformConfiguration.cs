using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001CE RID: 462
	internal abstract class PlatformConfiguration : BaseReferenceHolder
	{
		// Token: 0x06000F2F RID: 3887 RVA: 0x0002FC20 File Offset: 0x0002DE20
		protected PlatformConfiguration(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x0002FC2C File Offset: 0x0002DE2C
		internal HandleRef AsHandle()
		{
			return base.SelfPtr();
		}
	}
}
