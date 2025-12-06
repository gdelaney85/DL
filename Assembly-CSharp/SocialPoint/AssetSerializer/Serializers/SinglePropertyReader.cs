using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000466 RID: 1126
	public class SinglePropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024CE RID: 9422 RVA: 0x000AFB18 File Offset: 0x000ADD18
		public SinglePropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x000AFB24 File Offset: 0x000ADD24
		public override object ReadValueObject()
		{
			return float.Parse(this.value.ToString());
		}
	}
}
