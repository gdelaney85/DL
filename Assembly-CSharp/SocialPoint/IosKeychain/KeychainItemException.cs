using System;

namespace SocialPoint.IosKeychain
{
	// Token: 0x02000505 RID: 1285
	public class KeychainItemException : Exception
	{
		// Token: 0x06002AD0 RID: 10960 RVA: 0x000C50F4 File Offset: 0x000C32F4
		public KeychainItemException(int status) : base("Keychain returned error " + status)
		{
		}
	}
}
