using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace fastJSON
{
	// Token: 0x02000497 RID: 1175
	public sealed class JSONParameters
	{
		// Token: 0x0600266A RID: 9834 RVA: 0x000B4A90 File Offset: 0x000B2C90
		public void FixValues()
		{
			if (!this.UseExtensions)
			{
				this.UsingGlobalTypes = false;
				this.InlineCircularReferences = true;
			}
			if (this.EnableAnonymousTypes)
			{
				this.ShowReadOnlyProperties = true;
			}
		}

		// Token: 0x04001BC4 RID: 7108
		public bool UseOptimizedDatasetSchema = true;

		// Token: 0x04001BC5 RID: 7109
		public bool UseFastGuid = true;

		// Token: 0x04001BC6 RID: 7110
		public bool SerializeNullValues = true;

		// Token: 0x04001BC7 RID: 7111
		public bool UseUTCDateTime = true;

		// Token: 0x04001BC8 RID: 7112
		public bool ShowReadOnlyProperties;

		// Token: 0x04001BC9 RID: 7113
		public bool UsingGlobalTypes = true;

		// Token: 0x04001BCA RID: 7114
		[Obsolete("Not needed anymore and will always match")]
		public bool IgnoreCaseOnDeserialize;

		// Token: 0x04001BCB RID: 7115
		public bool EnableAnonymousTypes;

		// Token: 0x04001BCC RID: 7116
		public bool UseExtensions = true;

		// Token: 0x04001BCD RID: 7117
		public bool UseEscapedUnicode = true;

		// Token: 0x04001BCE RID: 7118
		public bool KVStyleStringDictionary;

		// Token: 0x04001BCF RID: 7119
		public bool UseValuesOfEnums;

		// Token: 0x04001BD0 RID: 7120
		public List<Type> IgnoreAttributes = new List<Type>
		{
			typeof(XmlIgnoreAttribute)
		};

		// Token: 0x04001BD1 RID: 7121
		public bool ParametricConstructorOverride;

		// Token: 0x04001BD2 RID: 7122
		public bool DateTimeMilliseconds;

		// Token: 0x04001BD3 RID: 7123
		public byte SerializerMaxDepth = 20;

		// Token: 0x04001BD4 RID: 7124
		public bool InlineCircularReferences;

		// Token: 0x04001BD5 RID: 7125
		public bool SerializeToLowerCaseNames;
	}
}
