using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x0200045C RID: 1116
	public class DoublePropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024B4 RID: 9396 RVA: 0x000AF52C File Offset: 0x000AD72C
		public DoublePropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x000AF538 File Offset: 0x000AD738
		public override object ReadValueObject()
		{
			return double.Parse(this.value.ToString());
		}
	}
}
