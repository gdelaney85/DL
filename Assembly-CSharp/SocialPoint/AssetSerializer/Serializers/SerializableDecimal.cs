using System;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000454 RID: 1108
	[Serializable]
	public class SerializableDecimal : ISerializationCallbackReceiver
	{
		// Token: 0x060024A4 RID: 9380 RVA: 0x000AF048 File Offset: 0x000AD248
		public void OnBeforeSerialize()
		{
			this.data = decimal.GetBits(this.value);
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x000AF05C File Offset: 0x000AD25C
		public void OnAfterDeserialize()
		{
			if (this.data != null && this.data.Length == 4)
			{
				this.value = new decimal(this.data);
			}
		}

		// Token: 0x04001B52 RID: 6994
		public decimal value;

		// Token: 0x04001B53 RID: 6995
		[SerializeField]
		private int[] data;
	}
}
