using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000463 RID: 1123
	public class QuaternionPropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024C2 RID: 9410 RVA: 0x000AF760 File Offset: 0x000AD960
		public QuaternionPropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024C3 RID: 9411 RVA: 0x000AF76C File Offset: 0x000AD96C
		public override object ReadValueObject()
		{
			return new Quaternion((float)((double)this.value["x"]), (float)((double)this.value["y"]), (float)((double)this.value["z"]), (float)((double)this.value["w"]));
		}
	}
}
