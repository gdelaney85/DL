using System;
using SocialPoint.AssetSerializer.Exceptions;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000455 RID: 1109
	public abstract class AbstractPropertyReader
	{
		// Token: 0x060024A6 RID: 9382 RVA: 0x000AF094 File Offset: 0x000AD294
		public AbstractPropertyReader(JsonData propDef)
		{
			this.propType = Type.GetType((string)propDef["fullType"]);
			if (this.propType == null)
			{
				throw new MissingTypeException((string)propDef["fullType"]);
			}
			this.propName = (string)propDef["name"];
			this.propTypeName = (string)propDef["type"];
			this.value = propDef["value"];
		}

		// Token: 0x060024A7 RID: 9383
		public abstract object ReadValueObject();

		// Token: 0x04001B54 RID: 6996
		protected string propName;

		// Token: 0x04001B55 RID: 6997
		protected string propTypeName;

		// Token: 0x04001B56 RID: 6998
		protected JsonData value;

		// Token: 0x04001B57 RID: 6999
		protected Type propType;
	}
}
