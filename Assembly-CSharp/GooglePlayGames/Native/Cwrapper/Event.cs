using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x0200013F RID: 319
	internal static class Event
	{
		// Token: 0x06000AA1 RID: 2721
		[DllImport("gpg")]
		internal static extern ulong Event_Count(HandleRef self);

		// Token: 0x06000AA2 RID: 2722
		[DllImport("gpg")]
		internal static extern UIntPtr Event_Description(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000AA3 RID: 2723
		[DllImport("gpg")]
		internal static extern UIntPtr Event_ImageUrl(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000AA4 RID: 2724
		[DllImport("gpg")]
		internal static extern Types.EventVisibility Event_Visibility(HandleRef self);

		// Token: 0x06000AA5 RID: 2725
		[DllImport("gpg")]
		internal static extern UIntPtr Event_Id(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000AA6 RID: 2726
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool Event_Valid(HandleRef self);

		// Token: 0x06000AA7 RID: 2727
		[DllImport("gpg")]
		internal static extern void Event_Dispose(HandleRef self);

		// Token: 0x06000AA8 RID: 2728
		[DllImport("gpg")]
		internal static extern IntPtr Event_Copy(HandleRef self);

		// Token: 0x06000AA9 RID: 2729
		[DllImport("gpg")]
		internal static extern UIntPtr Event_Name(HandleRef self, StringBuilder out_arg, UIntPtr out_size);
	}
}
