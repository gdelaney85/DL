using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x0200045F RID: 1119
	public class Int64PropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024BA RID: 9402 RVA: 0x000AF594 File Offset: 0x000AD794
		public Int64PropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024BB RID: 9403 RVA: 0x000AF5A0 File Offset: 0x000AD7A0
		public override object ReadValueObject()
		{
			string message = string.Format("<color=yellow>Int64 is not currently suported for serialization.", new object[0]);
			Debug.LogWarning(message);
			return long.Parse(this.value.ToString());
		}
	}
}
