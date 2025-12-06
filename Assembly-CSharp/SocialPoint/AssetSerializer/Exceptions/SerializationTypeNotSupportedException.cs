using System;

namespace SocialPoint.AssetSerializer.Exceptions
{
	// Token: 0x0200044C RID: 1100
	public class SerializationTypeNotSupportedException : Exception
	{
		// Token: 0x06002476 RID: 9334 RVA: 0x000ADA08 File Offset: 0x000ABC08
		public SerializationTypeNotSupportedException(Type tp, string msg = "")
		{
			this.sType = tp;
			if (!msg.Equals(string.Empty))
			{
				this.message = msg;
			}
			else
			{
				this.message = string.Format("Serializable type not supported: {0}", this.sType.AssemblyQualifiedName);
			}
		}

		// Token: 0x06002477 RID: 9335 RVA: 0x000ADA5C File Offset: 0x000ABC5C
		public override string ToString()
		{
			return "SerializationTypeNotSupportedException - Error: " + this.message;
		}

		// Token: 0x04001B3B RID: 6971
		private Type sType;

		// Token: 0x04001B3C RID: 6972
		public string message;
	}
}
