using System;

namespace SocialPoint.AssetSerializer.Exceptions
{
	// Token: 0x0200044D RID: 1101
	public class SerializationPurePrefabNotSupported : Exception
	{
		// Token: 0x06002478 RID: 9336 RVA: 0x000ADA70 File Offset: 0x000ABC70
		public SerializationPurePrefabNotSupported(string objName, string fieldName, string msg = "")
		{
			this.field = fieldName;
			this.name = objName;
			if (!msg.Equals(string.Empty))
			{
				this.message = msg;
			}
			else
			{
				this.message = string.Format("Pure prefab as property is not supported: {0}, {1}(field, value)", this.field, this.name);
			}
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x000ADACC File Offset: 0x000ABCCC
		public override string ToString()
		{
			return "SerializationPurePrefabNotSupported - Error: " + this.message;
		}

		// Token: 0x04001B3D RID: 6973
		public string field;

		// Token: 0x04001B3E RID: 6974
		public string name;

		// Token: 0x04001B3F RID: 6975
		public string message;
	}
}
