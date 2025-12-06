using System;

namespace LitJson
{
	// Token: 0x02000271 RID: 625
	internal struct ArrayMetadata
	{
		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060013ED RID: 5101 RVA: 0x00046E14 File Offset: 0x00045014
		// (set) Token: 0x060013EE RID: 5102 RVA: 0x00046E34 File Offset: 0x00045034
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

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060013EF RID: 5103 RVA: 0x00046E40 File Offset: 0x00045040
		// (set) Token: 0x060013F0 RID: 5104 RVA: 0x00046E48 File Offset: 0x00045048
		public bool IsArray
		{
			get
			{
				return this.is_array;
			}
			set
			{
				this.is_array = value;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060013F1 RID: 5105 RVA: 0x00046E54 File Offset: 0x00045054
		// (set) Token: 0x060013F2 RID: 5106 RVA: 0x00046E5C File Offset: 0x0004505C
		public bool IsList
		{
			get
			{
				return this.is_list;
			}
			set
			{
				this.is_list = value;
			}
		}

		// Token: 0x04000DF8 RID: 3576
		private Type element_type;

		// Token: 0x04000DF9 RID: 3577
		private bool is_array;

		// Token: 0x04000DFA RID: 3578
		private bool is_list;
	}
}
