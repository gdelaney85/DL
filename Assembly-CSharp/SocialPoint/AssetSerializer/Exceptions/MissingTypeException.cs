using System;

namespace SocialPoint.AssetSerializer.Exceptions
{
	// Token: 0x02000448 RID: 1096
	public class MissingTypeException : Exception
	{
		// Token: 0x0600246D RID: 9325 RVA: 0x000AD92C File Offset: 0x000ABB2C
		public MissingTypeException(string missingType)
		{
			this.MissingType = missingType;
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x000AD93C File Offset: 0x000ABB3C
		public override string ToString()
		{
			return "DeserializationException - MissingType: " + this.MissingType;
		}

		// Token: 0x04001B36 RID: 6966
		public string MissingType;
	}
}
