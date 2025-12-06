using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000457 RID: 1111
	public class BooleanPropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024AA RID: 9386 RVA: 0x000AF2A0 File Offset: 0x000AD4A0
		public BooleanPropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x000AF2AC File Offset: 0x000AD4AC
		public override object ReadValueObject()
		{
			return (bool)this.value;
		}
	}
}
