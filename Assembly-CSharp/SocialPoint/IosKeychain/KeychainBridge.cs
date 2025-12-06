using System;
using System.Runtime.InteropServices;

namespace SocialPoint.IosKeychain
{
	// Token: 0x02000503 RID: 1283
	public static class KeychainBridge
	{
		// Token: 0x06002ACC RID: 10956 RVA: 0x000C50C4 File Offset: 0x000C32C4
		public static int SPUnityKeychainSet(KeychainBridge.ItemStruct item, string value)
		{
			throw new NotImplementedException("Keychain is only supported on Ios");
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x000C50D0 File Offset: 0x000C32D0
		public static string SPUnityKeychainGet(KeychainBridge.ItemStruct item)
		{
			throw new NotImplementedException("Keychain is only supported on Ios");
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x000C50DC File Offset: 0x000C32DC
		public static int SPUnityKeychainClear(KeychainBridge.ItemStruct item)
		{
			throw new NotImplementedException("Keychain is only supported on Ios");
		}

		// Token: 0x06002ACF RID: 10959 RVA: 0x000C50E8 File Offset: 0x000C32E8
		public static string SPUnityKeychainGetDefaultAccessGroup()
		{
			throw new NotImplementedException("Keychain is only supported on Ios");
		}

		// Token: 0x02000504 RID: 1284
		public struct ItemStruct
		{
			// Token: 0x04001E33 RID: 7731
			[MarshalAs(UnmanagedType.LPTStr)]
			public string Id;

			// Token: 0x04001E34 RID: 7732
			[MarshalAs(UnmanagedType.LPTStr)]
			public string Service;

			// Token: 0x04001E35 RID: 7733
			[MarshalAs(UnmanagedType.LPTStr)]
			public string AccessGroup;
		}
	}
}
