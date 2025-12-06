using System;
using System.Collections.Generic;

namespace LitJson
{
	// Token: 0x02000272 RID: 626
	internal struct ObjectMetadata
	{
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060013F3 RID: 5107 RVA: 0x00046E68 File Offset: 0x00045068
		// (set) Token: 0x060013F4 RID: 5108 RVA: 0x00046E88 File Offset: 0x00045088
		public Type ElementType
		{
			get
			{
				if (this.element_type == null)
				{
					return typeof(JsonData);
				}
				return this.element_type;
			}
			set
			{
				this.element_type = value;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060013F5 RID: 5109 RVA: 0x00046E94 File Offset: 0x00045094
		// (set) Token: 0x060013F6 RID: 5110 RVA: 0x00046E9C File Offset: 0x0004509C
		public bool IsDictionary
		{
			get
			{
				return this.is_dictionary;
			}
			set
			{
				this.is_dictionary = value;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060013F7 RID: 5111 RVA: 0x00046EA8 File Offset: 0x000450A8
		// (set) Token: 0x060013F8 RID: 5112 RVA: 0x00046EB0 File Offset: 0x000450B0
		public IDictionary<string, PropertyMetadata> Properties
		{
			get
			{
				return this.properties;
			}
			set
			{
				this.properties = value;
			}
		}

		// Token: 0x04000DFB RID: 3579
		private Type element_type;

		// Token: 0x04000DFC RID: 3580
		private bool is_dictionary;

		// Token: 0x04000DFD RID: 3581
		private IDictionary<string, PropertyMetadata> properties;
	}
}
