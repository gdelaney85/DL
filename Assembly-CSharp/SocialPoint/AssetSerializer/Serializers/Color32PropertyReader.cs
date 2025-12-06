using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000459 RID: 1113
	public class Color32PropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024AE RID: 9390 RVA: 0x000AF3DC File Offset: 0x000AD5DC
		public Color32PropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x000AF3E8 File Offset: 0x000AD5E8
		public override object ReadValueObject()
		{
			return new Color32((byte)((int)this.value["r"]), (byte)((int)this.value["g"]), (byte)((int)this.value["b"]), (byte)((int)this.value["a"]));
		}
	}
}
