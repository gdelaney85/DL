using System;
using System.Reflection;

namespace SocialPoint.AssetSerializer.Helpers
{
	// Token: 0x0200044F RID: 1103
	public class LinkActionArguments
	{
		// Token: 0x04001B42 RID: 6978
		public LinkActionArguments.LinkActionType actionType;

		// Token: 0x04001B43 RID: 6979
		public object instanceObject;

		// Token: 0x04001B44 RID: 6980
		public int containerPosition;

		// Token: 0x04001B45 RID: 6981
		public FieldInfo fieldInfo;

		// Token: 0x04001B46 RID: 6982
		public int refObjectId;

		// Token: 0x02000450 RID: 1104
		public enum LinkActionType
		{
			// Token: 0x04001B48 RID: 6984
			LINK_OBJECT_TO_LIST = 1,
			// Token: 0x04001B49 RID: 6985
			LINK_OBJECT_TO_ARRAY,
			// Token: 0x04001B4A RID: 6986
			LINK_OBJECT_TO_PROPERTY,
			// Token: 0x04001B4B RID: 6987
			LINK_OBJECT_TO_FIELD
		}
	}
}
