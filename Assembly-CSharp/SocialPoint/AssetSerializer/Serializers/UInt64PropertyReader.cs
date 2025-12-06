using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000468 RID: 1128
	public class UInt64PropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024D2 RID: 9426 RVA: 0x000AFB58 File Offset: 0x000ADD58
		public UInt64PropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024D3 RID: 9427 RVA: 0x000AFB64 File Offset: 0x000ADD64
		public override object ReadValueObject()
		{
			string message = string.Format("<color=yellow>UInt64 is not currently suported for serialization. Consider using Int32 instead.", new object[0]);
			Debug.LogWarning(message);
			return ulong.Parse(this.value.ToString());
		}
	}
}
