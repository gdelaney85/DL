using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000460 RID: 1120
	public class LayerMaskPropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024BC RID: 9404 RVA: 0x000AF5DC File Offset: 0x000AD7DC
		public LayerMaskPropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024BD RID: 9405 RVA: 0x000AF5E8 File Offset: 0x000AD7E8
		public override object ReadValueObject()
		{
			return (int)this.value;
		}
	}
}
