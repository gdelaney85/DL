using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x0200046B RID: 1131
	public class Vector3PropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024D8 RID: 9432 RVA: 0x000AFC1C File Offset: 0x000ADE1C
		public Vector3PropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024D9 RID: 9433 RVA: 0x000AFC28 File Offset: 0x000ADE28
		public override object ReadValueObject()
		{
			return new Vector3((float)((double)this.value["x"]), (float)((double)this.value["y"]), (float)((double)this.value["z"]));
		}
	}
}
