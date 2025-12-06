using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x0200046C RID: 1132
	public class Vector4PropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024DA RID: 9434 RVA: 0x000AFC84 File Offset: 0x000ADE84
		public Vector4PropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x000AFC90 File Offset: 0x000ADE90
		public override object ReadValueObject()
		{
			return new Vector4((float)((double)this.value["x"]), (float)((double)this.value["y"]), (float)((double)this.value["z"]), (float)((double)this.value["w"]));
		}
	}
}
