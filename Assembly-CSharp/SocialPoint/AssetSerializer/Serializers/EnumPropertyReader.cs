using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x0200045D RID: 1117
	public class EnumPropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024B6 RID: 9398 RVA: 0x000AF550 File Offset: 0x000AD750
		public EnumPropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024B7 RID: 9399 RVA: 0x000AF55C File Offset: 0x000AD75C
		public override object ReadValueObject()
		{
			return Enum.Parse(this.propType, (string)this.value);
		}
	}
}
