using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000469 RID: 1129
	public class UnityObjectReferencePropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024D4 RID: 9428 RVA: 0x000AFBA0 File Offset: 0x000ADDA0
		public UnityObjectReferencePropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x000AFBAC File Offset: 0x000ADDAC
		public override object ReadValueObject()
		{
			if (this.value == null)
			{
				return null;
			}
			return (int)this.value;
		}
	}
}
