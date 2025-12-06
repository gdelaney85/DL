using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SocialPoint.Attributes
{
	// Token: 0x0200047E RID: 1150
	public class AttrDic : Attr, IEnumerable, IEnumerable<KeyValuePair<string, Attr>>
	{
		// Token: 0x060025BB RID: 9659 RVA: 0x000B21D0 File Offset: 0x000B03D0
		public AttrDic(Dictionary<string, Attr> val = null) : base(AttrType.DICTIONARY)
		{
			if (val != null)
			{
				foreach (KeyValuePair<string, Attr> keyValuePair in val)
				{
					this.Set(keyValuePair.Key, Attr.Copy(keyValuePair.Value));
				}
			}
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x000B225C File Offset: 0x000B045C
		public AttrDic(AttrDic other) : this(other.Dic)
		{
		}

		// Token: 0x060025BD RID: 9661 RVA: 0x000B226C File Offset: 0x000B046C
		public AttrDic(Dictionary<string, string> val) : this(null)
		{
			if (val != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in val)
				{
					this.Set(keyValuePair.Key, new AttrString(keyValuePair.Value));
				}
			}
		}

		// Token: 0x060025BE RID: 9662 RVA: 0x000B22F0 File Offset: 0x000B04F0
		public AttrDic(AttrList other) : this(null)
		{
			if (other != null)
			{
				int num = 0;
				foreach (Attr attr in other)
				{
					this.Set(num.ToString(), Attr.Copy(attr));
					num++;
				}
			}
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x000B2374 File Offset: 0x000B0574
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x060025C0 RID: 9664 RVA: 0x000B237C File Offset: 0x000B057C
		public int Count
		{
			get
			{
				return this.Dic.Count;
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x060025C1 RID: 9665 RVA: 0x000B238C File Offset: 0x000B058C
		public static AttrDic Invalid
		{
			get
			{
				return new AttrDic(null);
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060025C2 RID: 9666 RVA: 0x000B2394 File Offset: 0x000B0594
		public ICollection<string> Keys
		{
			get
			{
				return this.Dic.Keys;
			}
		}

		// Token: 0x060025C3 RID: 9667 RVA: 0x000B23A4 File Offset: 0x000B05A4
		public bool ContainsValue(Attr value)
		{
			return this.Dic.ContainsValue(value);
		}

		// Token: 0x060025C4 RID: 9668 RVA: 0x000B23B4 File Offset: 0x000B05B4
		public bool ContainsValue(string value)
		{
			return this.ContainsValue(new AttrString((value == null) ? string.Empty : value));
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x000B23D4 File Offset: 0x000B05D4
		public IEnumerator<KeyValuePair<string, Attr>> GetEnumerator()
		{
			return this.Dic.GetEnumerator();
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x000B23E8 File Offset: 0x000B05E8
		public KeyValuePair<string, Attr> ElementAt(int index)
		{
			return this.Dic.ElementAt(index);
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x000B23F8 File Offset: 0x000B05F8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			int num = 0;
			foreach (KeyValuePair<string, Attr> keyValuePair in this)
			{
				stringBuilder.Append(keyValuePair.Key);
				stringBuilder.Append(" = ");
				stringBuilder.Append(keyValuePair.Value);
				if (num < this.Count - 1)
				{
					stringBuilder.Append(", ");
				}
				num++;
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x000B24BC File Offset: 0x000B06BC
		public void Clear()
		{
			this.Dic.Clear();
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x060025C9 RID: 9673 RVA: 0x000B24CC File Offset: 0x000B06CC
		public override AttrDic AsDic
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x060025CA RID: 9674 RVA: 0x000B24D0 File Offset: 0x000B06D0
		public override AttrList AsList
		{
			get
			{
				return new AttrList(this);
			}
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x000B24D8 File Offset: 0x000B06D8
		public bool Set(string key, Attr attr)
		{
			if (!this.ContainsKey(key))
			{
				this.Dic.Add(key, attr);
			}
			else
			{
				this.Dic[key] = attr;
			}
			return true;
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x000B2514 File Offset: 0x000B0714
		public bool SetValue(string key, bool val)
		{
			return this.Set(key, new AttrBool(val));
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x000B2524 File Offset: 0x000B0724
		public bool SetValue(string key, int val)
		{
			return this.Set(key, new AttrInt(val));
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x000B2534 File Offset: 0x000B0734
		public bool SetValue(string key, short val)
		{
			return this.Set(key, new AttrInt((int)val));
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x000B2544 File Offset: 0x000B0744
		public bool SetValue(string key, float val)
		{
			return this.Set(key, new AttrFloat(val));
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x000B2554 File Offset: 0x000B0754
		public bool SetValue(string key, double val)
		{
			return this.Set(key, new AttrDouble(val));
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x000B2564 File Offset: 0x000B0764
		public bool SetValue(string key, long val)
		{
			return this.Set(key, new AttrLong(val));
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x000B2574 File Offset: 0x000B0774
		public bool SetValue(string key, string val)
		{
			return this.Set(key, new AttrString(val));
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x000B2584 File Offset: 0x000B0784
		public bool ContainsKey(string key)
		{
			return this.Dic.ContainsKey(key);
		}

		// Token: 0x170005AE RID: 1454
		public Attr this[string key]
		{
			get
			{
				return this.Get(key);
			}
			set
			{
				this.Set(key, value);
			}
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x000B25AC File Offset: 0x000B07AC
		public Attr Get(string key)
		{
			if (!this.ContainsKey(key))
			{
				return new Attr(AttrType.UNKNOWN);
			}
			return this.Dic[key];
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x000B25D0 File Offset: 0x000B07D0
		public AttrValue GetValue(string key)
		{
			return this.Get(key).AsValue;
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x000B25E0 File Offset: 0x000B07E0
		public bool Remove(string key)
		{
			return this.Dic.Remove(key);
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x000B25F0 File Offset: 0x000B07F0
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrDic attrDic = obj as AttrDic;
			return attrDic != null && this == attrDic;
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x000B261C File Offset: 0x000B081C
		public bool Equals(AttrDic dic)
		{
			return dic != null && this == dic;
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x000B2630 File Offset: 0x000B0830
		public override int GetHashCode()
		{
			return this.Dic.GetHashCode();
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x000B2640 File Offset: 0x000B0840
		public Dictionary<string, V> ToDictionary<V>()
		{
			Dictionary<string, V> dictionary = new Dictionary<string, V>();
			foreach (KeyValuePair<string, Attr> keyValuePair in this)
			{
				dictionary.Add(keyValuePair.Key, keyValuePair.Value.AsValue.ToValue<V>());
			}
			return dictionary;
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x000B26BC File Offset: 0x000B08BC
		public override void Dispose()
		{
			foreach (KeyValuePair<string, Attr> keyValuePair in this)
			{
				if (keyValuePair.Value != null)
				{
					keyValuePair.Value.Dispose();
				}
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x000B2738 File Offset: 0x000B0938
		public static bool operator ==(AttrDic la, AttrDic ra)
		{
			if (object.ReferenceEquals(la, ra))
			{
				return true;
			}
			if (la == null || ra == null)
			{
				return false;
			}
			if (la.Count != ra.Count)
			{
				return false;
			}
			foreach (KeyValuePair<string, Attr> keyValuePair in la)
			{
				if (!ra.ContainsKey(keyValuePair.Key) || !keyValuePair.Value.Equals(ra.Get(keyValuePair.Key)))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x000B27F8 File Offset: 0x000B09F8
		public static bool operator !=(AttrDic la, AttrDic ra)
		{
			return !(la == ra);
		}

		// Token: 0x04001B87 RID: 7047
		public Dictionary<string, Attr> Dic = new Dictionary<string, Attr>();
	}
}
