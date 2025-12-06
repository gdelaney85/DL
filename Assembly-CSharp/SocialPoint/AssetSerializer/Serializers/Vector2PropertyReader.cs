using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x0200046A RID: 1130
	public class Vector2PropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024D6 RID: 9430 RVA: 0x000AFBCC File Offset: 0x000ADDCC
		public Vector2PropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024D7 RID: 9431 RVA: 0x000AFBD8 File Offset: 0x000ADDD8
		public override object ReadValueObject()
		{
			return new Vector2((float)((double)this.value["x"]), (float)((double)this.value["y"]));
		}
	}
}
