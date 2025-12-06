using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x0200045B RID: 1115
	public class DecimalPropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024B2 RID: 9394 RVA: 0x000AF4D4 File Offset: 0x000AD6D4
		public DecimalPropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x000AF4E0 File Offset: 0x000AD6E0
		public override object ReadValueObject()
		{
			string message = string.Format("<color=yellow>decimal is not currently suported for serialization. Consider using custom class SerializableDecimal instead.", new object[0]);
			Debug.LogWarning(message);
			decimal num;
			if (decimal.TryParse((string)this.value, out num))
			{
				return num;
			}
			throw new Exception("Decimal could not be deserialized");
		}
	}
}
