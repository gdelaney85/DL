using System;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Exceptions
{
	// Token: 0x0200044E RID: 1102
	public class SerializationProcessException : UnityException
	{
		// Token: 0x0600247A RID: 9338 RVA: 0x000ADAE0 File Offset: 0x000ABCE0
		public SerializationProcessException(List<string> errors) : base("Serialization process finished with errors")
		{
			this.serialization_errors = new string[errors.Count];
			for (int i = 0; i < errors.Count; i++)
			{
				this.serialization_errors[i] = errors[i];
			}
		}

		// Token: 0x0600247B RID: 9339 RVA: 0x000ADB30 File Offset: 0x000ABD30
		public override string ToString()
		{
			return "SerializationProcessException - " + this.Message;
		}

		// Token: 0x04001B40 RID: 6976
		private const string errMessage = "Serialization process finished with errors";

		// Token: 0x04001B41 RID: 6977
		public string[] serialization_errors;
	}
}
