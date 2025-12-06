using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x0200015A RID: 346
	internal static class Score
	{
		// Token: 0x06000BAD RID: 2989
		[DllImport("gpg")]
		internal static extern ulong Score_Value(HandleRef self);

		// Token: 0x06000BAE RID: 2990
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool Score_Valid(HandleRef self);

		// Token: 0x06000BAF RID: 2991
		[DllImport("gpg")]
		internal static extern ulong Score_Rank(HandleRef self);

		// Token: 0x06000BB0 RID: 2992
		[DllImport("gpg")]
		internal static extern void Score_Dispose(HandleRef self);

		// Token: 0x06000BB1 RID: 2993
		[DllImport("gpg")]
		internal static extern UIntPtr Score_Metadata(HandleRef self, StringBuilder out_arg, UIntPtr out_size);
	}
}
