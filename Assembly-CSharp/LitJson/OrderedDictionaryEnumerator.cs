using System;
using System.Collections;
using System.Collections.Generic;

namespace LitJson
{
	// Token: 0x0200026E RID: 622
	internal class OrderedDictionaryEnumerator : IEnumerator, IDictionaryEnumerator
	{
		// Token: 0x060013DF RID: 5087 RVA: 0x00046CDC File Offset: 0x00044EDC
		public OrderedDictionaryEnumerator(IEnumerator<KeyValuePair<string, JsonData>> enumerator)
		{
			this.list_enumerator = enumerator;
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060013E0 RID: 5088 RVA: 0x00046CEC File Offset: 0x00044EEC
		public object Current
		{
			get
			{
				return this.Entry;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060013E1 RID: 5089 RVA: 0x00046CFC File Offset: 0x00044EFC
		public DictionaryEntry Entry
		{
			get
			{
				KeyValuePair<string, JsonData> keyValuePair = this.list_enumerator.Current;
				return new DictionaryEntry(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060013E2 RID: 5090 RVA: 0x00046D28 File Offset: 0x00044F28
		public object Key
		{
			get
			{
				KeyValuePair<string, JsonData> keyValuePair = this.list_enumerator.Current;
				return keyValuePair.Key;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x00046D48 File Offset: 0x00044F48
		public object Value
		{
			get
			{
				KeyValuePair<string, JsonData> keyValuePair = this.list_enumerator.Current;
				return keyValuePair.Value;
			}
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x00046D68 File Offset: 0x00044F68
		public bool MoveNext()
		{
			return this.list_enumerator.MoveNext();
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x00046D78 File Offset: 0x00044F78
		public void Reset()
		{
			this.list_enumerator.Reset();
		}

		// Token: 0x04000DF4 RID: 3572
		private IEnumerator<KeyValuePair<string, JsonData>> list_enumerator;
	}
}
