using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000465 RID: 1125
	public class SerializableDecimalPropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024CC RID: 9420 RVA: 0x000AFACC File Offset: 0x000ADCCC
		public SerializableDecimalPropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024CD RID: 9421 RVA: 0x000AFAD8 File Offset: 0x000ADCD8
		public override object ReadValueObject()
		{
			decimal value;
			if (decimal.TryParse((string)this.value, out value))
			{
				return new SerializableDecimal
				{
					value = value
				};
			}
			throw new Exception("SerailizableDecimal could not be deserialized");
		}
	}
}
