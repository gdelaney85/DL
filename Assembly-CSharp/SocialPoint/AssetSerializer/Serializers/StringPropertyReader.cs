using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000467 RID: 1127
	public class StringPropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024D0 RID: 9424 RVA: 0x000AFB3C File Offset: 0x000ADD3C
		public StringPropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024D1 RID: 9425 RVA: 0x000AFB48 File Offset: 0x000ADD48
		public override object ReadValueObject()
		{
			return (string)this.value;
		}
	}
}
