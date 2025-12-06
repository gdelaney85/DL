using System;

namespace SocialPoint.AssetSerializer.Exceptions
{
	// Token: 0x0200044A RID: 1098
	public class LoadBundleException : Exception
	{
		// Token: 0x06002472 RID: 9330 RVA: 0x000AD9A8 File Offset: 0x000ABBA8
		public LoadBundleException(string msg)
		{
			this.message = msg;
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x000AD9C4 File Offset: 0x000ABBC4
		public override string ToString()
		{
			return "LoadBundleException - Error: " + this.message;
		}

		// Token: 0x04001B39 RID: 6969
		private string message = string.Empty;
	}
}
