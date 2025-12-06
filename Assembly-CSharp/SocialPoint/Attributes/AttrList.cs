using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace SocialPoint.Attributes
{
	// Token: 0x0200047F RID: 1151
	public class AttrList : Attr, IEnumerable, IEnumerable<Attr>
	{
		// Token: 0x060025E0 RID: 9696 RVA: 0x000B2804 File Offset: 0x000B0A04
		public AttrList(List<Attr> val = null) : base(AttrType.LIST)
		{
			this.AllowDuplicates = true;
			if (val != null)
			{
				foreach (Attr attr in val)
				{
					this.Add(Attr.Copy(attr));
				}
			}
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x000B288C File Offset: 0x000B0A8C
		public AttrList(AttrDic otherDic) : this(null)
		{
			foreach (KeyValuePair<string, Attr> keyValuePair in otherDic)
			{
				this.Add(keyValuePair.Value);
			}
		}

		// Token: 0x060025E2 RID: 9698 RVA: 0x000B28F8 File Offset: 0x000B0AF8
		public AttrList(AttrList otherList) : this(otherList.List)
		{
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x000B2908 File Offset: 0x000B0B08
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x060025E4 RID: 9700 RVA: 0x000B2910 File Offset: 0x000B0B10
		// (set) Token: 0x060025E5 RID: 9701 RVA: 0x000B2918 File Offset: 0x000B0B18
		public bool AllowDuplicates { get; set; }

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x060025E6 RID: 9702 RVA: 0x000B2924 File Offset: 0x000B0B24
		public int Count
		{
			get
			{
				return this.List.Count;
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x060025E7 RID: 9703 RVA: 0x000B2934 File Offset: 0x000B0B34
		public static AttrList Invalid
		{
			get
			{
				return new AttrList(null);
			}
		}

		// Token: 0x170005B2 RID: 1458
		public Attr this[int index]
		{
			get
			{
				return this.List[index];
			}
			set
			{
				this.List[index] = value;
			}
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x000B295C File Offset: 0x000B0B5C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			int num = 0;
			foreach (Attr value in this)
			{
				stringBuilder.Append(value);
				if (num != this.List.Count - 1)
				{
					stringBuilder.Append(",");
				}
				num++;
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x000B2A04 File Offset: 0x000B0C04
		public IEnumerator<Attr> GetEnumerator()
		{
			return this.List.GetEnumerator();
		}

		// Token: 0x060025EC RID: 9708 RVA: 0x000B2A18 File Offset: 0x000B0C18
		public bool Set(Attr attr, int idx)
		{
			if (this.AllowDuplicates || (!this.AllowDuplicates && !this.Contains(attr)))
			{
				this.List[idx] = attr;
				return true;
			}
			return false;
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x000B2A58 File Offset: 0x000B0C58
		public bool Add(Attr attr)
		{
			if (this.AllowDuplicates || (!this.AllowDuplicates && !this.Contains(attr)))
			{
				this.List.Add(attr);
				return true;
			}
			return false;
		}

		// Token: 0x060025EE RID: 9710 RVA: 0x000B2A98 File Offset: 0x000B0C98
		public bool AddValue(string key, bool val)
		{
			return this.Add(new AttrBool(val));
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x000B2AA8 File Offset: 0x000B0CA8
		public bool AddValue(int val)
		{
			return this.Add(new AttrInt(val));
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x000B2AB8 File Offset: 0x000B0CB8
		public bool AddValue(short val)
		{
			return this.Add(new AttrInt((int)val));
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x000B2AC8 File Offset: 0x000B0CC8
		public bool AddValue(float val)
		{
			return this.Add(new AttrFloat(val));
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x000B2AD8 File Offset: 0x000B0CD8
		public bool AddValue(double val)
		{
			return this.Add(new AttrDouble(val));
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x000B2AE8 File Offset: 0x000B0CE8
		public bool AddValue(long val)
		{
			return this.Add(new AttrLong(val));
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x000B2AF8 File Offset: 0x000B0CF8
		public bool AddValue(string val)
		{
			return this.Add(new AttrString(val));
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x000B2B08 File Offset: 0x000B0D08
		public bool AddValue(bool val)
		{
			return this.Add(new AttrBool(val));
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x000B2B18 File Offset: 0x000B0D18
		public void Clear()
		{
			this.List.Clear();
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x000B2B28 File Offset: 0x000B0D28
		public Attr Get(int idx)
		{
			return this.List[idx];
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x000B2B38 File Offset: 0x000B0D38
		public AttrValue GetValue(int idx)
		{
			return this.List[idx].AsValue;
		}

		// Token: 0x060025F9 RID: 9721 RVA: 0x000B2B4C File Offset: 0x000B0D4C
		public int IndexOf(Attr attr)
		{
			return this.List.IndexOf(attr);
		}

		// Token: 0x060025FA RID: 9722 RVA: 0x000B2B5C File Offset: 0x000B0D5C
		public bool Contains(Attr attr)
		{
			return this.List.Contains(attr);
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x000B2B6C File Offset: 0x000B0D6C
		public bool Remove(Attr attr)
		{
			return this.List.Remove(attr);
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x000B2B7C File Offset: 0x000B0D7C
		public void RemoveAt(int idx)
		{
			this.List.RemoveAt(idx);
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060025FD RID: 9725 RVA: 0x000B2B8C File Offset: 0x000B0D8C
		public override AttrDic AsDic
		{
			get
			{
				return new AttrDic(this);
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x060025FE RID: 9726 RVA: 0x000B2B94 File Offset: 0x000B0D94
		public override AttrList AsList
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x000B2B98 File Offset: 0x000B0D98
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrList attrList = obj as AttrList;
			return attrList != null && this == attrList;
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x000B2BC4 File Offset: 0x000B0DC4
		public bool Equals(AttrList list)
		{
			return list != null && this == list;
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x000B2BD8 File Offset: 0x000B0DD8
		public override int GetHashCode()
		{
			return this.List.GetHashCode();
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x000B2BE8 File Offset: 0x000B0DE8
		public List<T> ToList<T>()
		{
			List<T> list = new List<T>();
			foreach (Attr attr in this)
			{
				list.Add(attr.AsValue.ToValue<T>());
			}
			return list;
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x000B2C58 File Offset: 0x000B0E58
		public override void Dispose()
		{
			foreach (Attr attr in this)
			{
				if (attr != null)
				{
					attr.Dispose();
				}
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x000B2CC8 File Offset: 0x000B0EC8
		public static bool operator ==(AttrList la, AttrList ra)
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
			using (IEnumerator<Attr> enumerator = ra.GetEnumerator())
			{
				foreach (Attr la2 in la)
				{
					if (la2 != enumerator.Current)
					{
						return false;
					}
					enumerator.MoveNext();
				}
			}
			return true;
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x000B2DA4 File Offset: 0x000B0FA4
		public static bool operator !=(AttrList la, AttrList ra)
		{
			return !(la == ra);
		}

		// Token: 0x04001B88 RID: 7048
		public List<Attr> List = new List<Attr>();
	}
}
