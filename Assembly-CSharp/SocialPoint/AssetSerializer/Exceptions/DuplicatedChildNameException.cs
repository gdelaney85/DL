using System;

namespace SocialPoint.AssetSerializer.Exceptions
{
	// Token: 0x02000449 RID: 1097
	public class DuplicatedChildNameException : Exception
	{
		// Token: 0x0600246F RID: 9327 RVA: 0x000AD950 File Offset: 0x000ABB50
		public DuplicatedChildNameException(string _name)
		{
			this.name = _name;
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x000AD96C File Offset: 0x000ABB6C
		public DuplicatedChildNameException(string _name, string _prefix)
		{
			this.name = _name;
			this.prefix = _prefix;
		}

		// Token: 0x06002471 RID: 9329 RVA: 0x000AD990 File Offset: 0x000ABB90
		public override string ToString()
		{
			return "DeserializationException - DuplicatedChildNameException: " + this.prefix + this.name;
		}

		// Token: 0x04001B37 RID: 6967
		public string name;

		// Token: 0x04001B38 RID: 6968
		public string prefix = string.Empty;
	}
}
