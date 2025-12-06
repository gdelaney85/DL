using System;
using System.Collections.Generic;

namespace SocialPoint.AssetSerializer.Exceptions
{
	// Token: 0x02000447 RID: 1095
	public class DeserializationException : Exception
	{
		// Token: 0x0600246B RID: 9323 RVA: 0x000AD854 File Offset: 0x000ABA54
		public DeserializationException()
		{
			this.MissingComponents = new List<string>();
			this.MissingFields = new List<string>();
			this.MissingReaders = new List<string>();
			this.MissingTypes = new List<string>();
		}

		// Token: 0x0600246C RID: 9324 RVA: 0x000AD894 File Offset: 0x000ABA94
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"DeserializationException - MissingComponents: ",
				string.Join(", ", this.MissingComponents.ToArray()),
				" MissingFields: ",
				string.Join(", ", this.MissingFields.ToArray()),
				" MissingReaders: ",
				string.Join(", ", this.MissingReaders.ToArray()),
				" MissingTypes: ",
				string.Join(", ", this.MissingTypes.ToArray())
			});
		}

		// Token: 0x04001B32 RID: 6962
		public List<string> MissingComponents;

		// Token: 0x04001B33 RID: 6963
		public List<string> MissingFields;

		// Token: 0x04001B34 RID: 6964
		public List<string> MissingReaders;

		// Token: 0x04001B35 RID: 6965
		public List<string> MissingTypes;
	}
}
