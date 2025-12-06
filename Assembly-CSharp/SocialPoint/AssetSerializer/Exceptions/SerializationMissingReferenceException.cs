using System;

namespace SocialPoint.AssetSerializer.Exceptions
{
	// Token: 0x0200044B RID: 1099
	public class SerializationMissingReferenceException : Exception
	{
		// Token: 0x06002474 RID: 9332 RVA: 0x000AD9D8 File Offset: 0x000ABBD8
		public SerializationMissingReferenceException(string msg)
		{
			this.message = msg;
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x000AD9F4 File Offset: 0x000ABBF4
		public override string ToString()
		{
			return "SerializationMissingReferenceException - Error: " + this.message;
		}

		// Token: 0x04001B3A RID: 6970
		public string message = string.Empty;
	}
}
