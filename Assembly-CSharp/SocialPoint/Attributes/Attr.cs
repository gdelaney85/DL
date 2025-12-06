using System;

namespace SocialPoint.Attributes
{
	// Token: 0x02000475 RID: 1141
	public class Attr : IDisposable
	{
		// Token: 0x06002520 RID: 9504 RVA: 0x000B13B8 File Offset: 0x000AF5B8
		public Attr(AttrType type = AttrType.UNKNOWN)
		{
			this.AttrType = type;
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06002521 RID: 9505 RVA: 0x000B13C8 File Offset: 0x000AF5C8
		// (set) Token: 0x06002522 RID: 9506 RVA: 0x000B13D0 File Offset: 0x000AF5D0
		public AttrType AttrType { get; private set; }

		// Token: 0x06002523 RID: 9507 RVA: 0x000B13DC File Offset: 0x000AF5DC
		public static Attr Copy(Attr attr)
		{
			switch (attr.AttrType)
			{
			case AttrType.EMPTY:
				return new AttrEmpty();
			case AttrType.VALUE:
				return AttrValue.Copy((AttrValue)attr);
			case AttrType.DICTIONARY:
				return new AttrDic((AttrDic)attr);
			case AttrType.LIST:
				return new AttrList((AttrList)attr);
			default:
				return new Attr(attr.AttrType);
			}
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x000B1444 File Offset: 0x000AF644
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			Attr attr = obj as Attr;
			return attr != null && this == attr;
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x000B1470 File Offset: 0x000AF670
		public override int GetHashCode()
		{
			return (int)this.AttrType;
		}

		// Token: 0x06002526 RID: 9510 RVA: 0x000B1478 File Offset: 0x000AF678
		public override string ToString()
		{
			return string.Empty;
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06002527 RID: 9511 RVA: 0x000B1480 File Offset: 0x000AF680
		public virtual AttrValue AsValue
		{
			get
			{
				return AttrValue.Invalid;
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06002528 RID: 9512 RVA: 0x000B1488 File Offset: 0x000AF688
		public virtual AttrDic AsDic
		{
			get
			{
				return AttrDic.Invalid;
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06002529 RID: 9513 RVA: 0x000B1490 File Offset: 0x000AF690
		public virtual AttrList AsList
		{
			get
			{
				return AttrList.Invalid;
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x0600252A RID: 9514 RVA: 0x000B1498 File Offset: 0x000AF698
		public bool IsValue
		{
			get
			{
				return this.AttrType == AttrType.VALUE;
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x0600252B RID: 9515 RVA: 0x000B14A4 File Offset: 0x000AF6A4
		public bool IsDic
		{
			get
			{
				return this.AttrType == AttrType.DICTIONARY;
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x0600252C RID: 9516 RVA: 0x000B14B0 File Offset: 0x000AF6B0
		public bool IsList
		{
			get
			{
				return this.AttrType == AttrType.LIST;
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x0600252D RID: 9517 RVA: 0x000B14BC File Offset: 0x000AF6BC
		public AttrValue AssertValue
		{
			get
			{
				return this.AsValue;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x0600252E RID: 9518 RVA: 0x000B14C4 File Offset: 0x000AF6C4
		public AttrDic AssertDic
		{
			get
			{
				return this.AsDic;
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x0600252F RID: 9519 RVA: 0x000B14CC File Offset: 0x000AF6CC
		public AttrList AssertList
		{
			get
			{
				return this.AsList;
			}
		}

		// Token: 0x06002530 RID: 9520 RVA: 0x000B14D4 File Offset: 0x000AF6D4
		public virtual void Dispose()
		{
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002531 RID: 9521 RVA: 0x000B14DC File Offset: 0x000AF6DC
		public static bool operator ==(Attr la, Attr ra)
		{
			if (object.ReferenceEquals(la, ra))
			{
				return true;
			}
			if (la == null || ra == null)
			{
				return false;
			}
			if (la.AttrType != ra.AttrType)
			{
				return false;
			}
			switch (la.AttrType)
			{
			case AttrType.EMPTY:
				return (AttrEmpty)la == (AttrEmpty)ra;
			case AttrType.VALUE:
				return (AttrValue)la == (AttrValue)ra;
			case AttrType.DICTIONARY:
				return (AttrDic)la == (AttrDic)ra;
			case AttrType.LIST:
				return (AttrList)la == (AttrList)ra;
			default:
				return false;
			}
		}

		// Token: 0x06002532 RID: 9522 RVA: 0x000B1588 File Offset: 0x000AF788
		public static bool operator !=(Attr la, Attr ra)
		{
			return !(la == ra);
		}
	}
}
