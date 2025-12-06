using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x0200045A RID: 1114
	public class ColorPropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024B0 RID: 9392 RVA: 0x000AF458 File Offset: 0x000AD658
		public ColorPropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x000AF464 File Offset: 0x000AD664
		public override object ReadValueObject()
		{
			return new Color((float)((double)this.value["r"]), (float)((double)this.value["g"]), (float)((double)this.value["b"]), (float)((double)this.value["a"]));
		}
	}
}
