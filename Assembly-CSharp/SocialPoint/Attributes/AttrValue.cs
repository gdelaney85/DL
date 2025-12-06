using System;
using System.Globalization;

namespace SocialPoint.Attributes
{
	// Token: 0x02000477 RID: 1143
	public class AttrValue : Attr
	{
		// Token: 0x06002539 RID: 9529 RVA: 0x000B15E4 File Offset: 0x000AF7E4
		public AttrValue(AttrValueType type) : base(AttrType.VALUE)
		{
			this.AttrValueType = type;
		}

		// Token: 0x0600253A RID: 9530 RVA: 0x000B15F4 File Offset: 0x000AF7F4
		public AttrValue(AttrValue attr) : this(attr.AttrValueType)
		{
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x0600253B RID: 9531 RVA: 0x000B1604 File Offset: 0x000AF804
		// (set) Token: 0x0600253C RID: 9532 RVA: 0x000B160C File Offset: 0x000AF80C
		public AttrValueType AttrValueType { get; private set; }

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x0600253D RID: 9533 RVA: 0x000B1618 File Offset: 0x000AF818
		public static AttrValue Invalid
		{
			get
			{
				return new AttrValue(AttrValueType.UNKNOWN);
			}
		}

		// Token: 0x0600253E RID: 9534 RVA: 0x000B1620 File Offset: 0x000AF820
		public virtual float ToFloat()
		{
			return (float)this.ToInt();
		}

		// Token: 0x0600253F RID: 9535 RVA: 0x000B162C File Offset: 0x000AF82C
		public virtual int ToInt()
		{
			return 0;
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x000B1630 File Offset: 0x000AF830
		public virtual bool ToBool()
		{
			return this.ToInt() != 0;
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x000B1640 File Offset: 0x000AF840
		public virtual long ToLong()
		{
			return (long)this.ToInt();
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x000B164C File Offset: 0x000AF84C
		public virtual double ToDouble()
		{
			return (double)this.ToFloat();
		}

		// Token: 0x06002543 RID: 9539 RVA: 0x000B1658 File Offset: 0x000AF858
		public virtual void SetFloat(float val)
		{
			this.SetInt((int)val);
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x000B1664 File Offset: 0x000AF864
		public virtual void SetInt(int val)
		{
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x000B1668 File Offset: 0x000AF868
		public virtual void SetBool(bool val)
		{
			this.SetInt((!val) ? 0 : 1);
		}

		// Token: 0x06002546 RID: 9542 RVA: 0x000B1680 File Offset: 0x000AF880
		public virtual void SetLong(long val)
		{
			this.SetInt((int)val);
		}

		// Token: 0x06002547 RID: 9543 RVA: 0x000B168C File Offset: 0x000AF88C
		public virtual void SetDouble(double val)
		{
			this.SetFloat((float)val);
		}

		// Token: 0x06002548 RID: 9544 RVA: 0x000B1698 File Offset: 0x000AF898
		public virtual void SetString(string val)
		{
		}

		// Token: 0x06002549 RID: 9545 RVA: 0x000B169C File Offset: 0x000AF89C
		public static AttrValue Copy(AttrValue attr)
		{
			switch (attr.AttrValueType)
			{
			case AttrValueType.STRING:
				return new AttrString((AttrString)attr);
			case AttrValueType.BOOL:
				return new AttrBool((AttrBool)attr);
			case AttrValueType.INT:
				return new AttrInt((AttrInt)attr);
			case AttrValueType.LONG:
				return new AttrLong((AttrLong)attr);
			case AttrValueType.FLOAT:
				return new AttrFloat((AttrFloat)attr);
			case AttrValueType.DOUBLE:
				return new AttrDouble((AttrDouble)attr);
			default:
				return new AttrValue(attr.AttrValueType);
			}
		}

		// Token: 0x0600254A RID: 9546 RVA: 0x000B1728 File Offset: 0x000AF928
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrValue attrValue = obj as AttrValue;
			return attrValue != null && this == attrValue;
		}

		// Token: 0x0600254B RID: 9547 RVA: 0x000B1754 File Offset: 0x000AF954
		public override int GetHashCode()
		{
			return (int)(this.AttrValueType ^ (AttrValueType)this.ToInt());
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x0600254C RID: 9548 RVA: 0x000B1764 File Offset: 0x000AF964
		public override AttrValue AsValue
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600254D RID: 9549 RVA: 0x000B1768 File Offset: 0x000AF968
		protected virtual object GetValue()
		{
			return null;
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x000B176C File Offset: 0x000AF96C
		public T ToValue<T>()
		{
			if (typeof(T) == typeof(int))
			{
				return (T)((object)Convert.ChangeType(this.ToInt(), typeof(T), CultureInfo.CurrentCulture));
			}
			if (typeof(T) == typeof(bool))
			{
				return (T)((object)Convert.ChangeType(this.ToBool(), typeof(T), CultureInfo.CurrentCulture));
			}
			if (typeof(T) == typeof(float))
			{
				return (T)((object)Convert.ChangeType(this.ToFloat(), typeof(T), CultureInfo.CurrentCulture));
			}
			if (typeof(T) == typeof(double))
			{
				return (T)((object)Convert.ChangeType(this.ToDouble(), typeof(T), CultureInfo.CurrentCulture));
			}
			if (typeof(T) == typeof(long))
			{
				return (T)((object)Convert.ChangeType(this.ToLong(), typeof(T), CultureInfo.CurrentCulture));
			}
			if (typeof(T) == typeof(string))
			{
				return (T)((object)Convert.ChangeType(this.ToString(), typeof(T), CultureInfo.CurrentCulture));
			}
			return (T)((object)Convert.ChangeType(this.GetValue(), typeof(T), CultureInfo.CurrentCulture));
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x000B1908 File Offset: 0x000AFB08
		public static bool operator ==(AttrValue la, bool ra)
		{
			return la.ToBool() == ra;
		}

		// Token: 0x06002550 RID: 9552 RVA: 0x000B1914 File Offset: 0x000AFB14
		public static bool operator ==(AttrValue la, int ra)
		{
			return la.ToInt() == ra;
		}

		// Token: 0x06002551 RID: 9553 RVA: 0x000B1920 File Offset: 0x000AFB20
		public static bool operator ==(AttrValue la, long ra)
		{
			return la.ToLong() == ra;
		}

		// Token: 0x06002552 RID: 9554 RVA: 0x000B192C File Offset: 0x000AFB2C
		public static bool operator ==(AttrValue la, float ra)
		{
			return la.ToFloat() == ra;
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x000B1938 File Offset: 0x000AFB38
		public static bool operator ==(AttrValue la, double ra)
		{
			return la.ToDouble() == ra;
		}

		// Token: 0x06002554 RID: 9556 RVA: 0x000B1944 File Offset: 0x000AFB44
		public static bool operator ==(AttrValue la, string ra)
		{
			return la.ToString() == ra;
		}

		// Token: 0x06002555 RID: 9557 RVA: 0x000B1954 File Offset: 0x000AFB54
		public static bool operator !=(AttrValue la, bool ra)
		{
			return !(la == ra);
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x000B1960 File Offset: 0x000AFB60
		public static bool operator !=(AttrValue la, int ra)
		{
			return !(la == ra);
		}

		// Token: 0x06002557 RID: 9559 RVA: 0x000B196C File Offset: 0x000AFB6C
		public static bool operator !=(AttrValue la, long ra)
		{
			return !(la == ra);
		}

		// Token: 0x06002558 RID: 9560 RVA: 0x000B1978 File Offset: 0x000AFB78
		public static bool operator !=(AttrValue la, float ra)
		{
			return !(la == ra);
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x000B1984 File Offset: 0x000AFB84
		public static bool operator !=(AttrValue la, double ra)
		{
			return !(la == ra);
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x000B1990 File Offset: 0x000AFB90
		public static bool operator !=(AttrValue la, string ra)
		{
			return !(la == ra);
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x000B199C File Offset: 0x000AFB9C
		public static bool operator ==(AttrValue la, AttrValue ra)
		{
			if (object.ReferenceEquals(la, ra))
			{
				return true;
			}
			if (la == null || ra == null)
			{
				return false;
			}
			if (la.AttrValueType != ra.AttrValueType)
			{
				return false;
			}
			switch (la.AttrValueType)
			{
			case AttrValueType.STRING:
				return (AttrString)la == (AttrString)ra;
			case AttrValueType.BOOL:
				return (AttrBool)la == (AttrBool)ra;
			case AttrValueType.INT:
				return (AttrInt)la == (AttrInt)ra;
			case AttrValueType.LONG:
				return (AttrLong)la == (AttrLong)ra;
			case AttrValueType.FLOAT:
				return (AttrFloat)la == (AttrFloat)ra;
			case AttrValueType.DOUBLE:
				return (AttrDouble)la == (AttrDouble)ra;
			default:
				return false;
			}
		}

		// Token: 0x0600255C RID: 9564 RVA: 0x000B1A74 File Offset: 0x000AFC74
		public static bool operator !=(AttrValue la, AttrValue ra)
		{
			return !(la == ra);
		}
	}
}
