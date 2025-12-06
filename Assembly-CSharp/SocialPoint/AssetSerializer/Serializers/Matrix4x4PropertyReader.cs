using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000462 RID: 1122
	public class Matrix4x4PropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024C0 RID: 9408 RVA: 0x000AF6F0 File Offset: 0x000AD8F0
		public Matrix4x4PropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x000AF6FC File Offset: 0x000AD8FC
		public override object ReadValueObject()
		{
			Matrix4x4 matrix4x = default(Matrix4x4);
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					matrix4x[i, j] = float.Parse(this.value[i * 4 + j].ToString());
				}
			}
			return matrix4x;
		}
	}
}
