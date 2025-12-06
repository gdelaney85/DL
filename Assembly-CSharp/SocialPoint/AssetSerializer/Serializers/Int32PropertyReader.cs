using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x0200045E RID: 1118
	public class Int32PropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024B8 RID: 9400 RVA: 0x000AF574 File Offset: 0x000AD774
		public Int32PropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024B9 RID: 9401 RVA: 0x000AF580 File Offset: 0x000AD780
		public override object ReadValueObject()
		{
			return (int)this.value;
		}
	}
}
