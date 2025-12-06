using System;

namespace SocialPoint.Attributes
{
	// Token: 0x0200047D RID: 1149
	public class AttrDouble : AttrValue
	{
		// Token: 0x060025AA RID: 9642 RVA: 0x000B20C8 File Offset: 0x000B02C8
		public AttrDouble(double v) : base(AttrValueType.DOUBLE)
		{
			this.value = v;
		}

		// Token: 0x060025AB RID: 9643 RVA: 0x000B20D8 File Offset: 0x000B02D8
		public AttrDouble(AttrDouble attr) : this(attr.ToDouble())
		{
		}

		// Token: 0x060025AC RID: 9644 RVA: 0x000B20E8 File Offset: 0x000B02E8
		public override string ToString()
		{
			return this.value.ToString();
		}

		// Token: 0x060025AD RID: 9645 RVA: 0x000B20F8 File Offset: 0x000B02F8
		public override float ToFloat()
		{
			return (float)this.value;
		}

		// Token: 0x060025AE RID: 9646 RVA: 0x000B2104 File Offset: 0x000B0304
		public override int ToInt()
		{
			return (int)this.value;
		}

		// Token: 0x060025AF RID: 9647 RVA: 0x000B2110 File Offset: 0x000B0310
		public override long ToLong()
		{
			return (long)this.value;
		}

		// Token: 0x060025B0 RID: 9648 RVA: 0x000B211C File Offset: 0x000B031C
		public override double ToDouble()
		{
			return this.value;
		}

		// Token: 0x060025B1 RID: 9649 RVA: 0x000B2124 File Offset: 0x000B0324
		public override void SetFloat(float val)
		{
			this.value = (double)val;
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x000B2130 File Offset: 0x000B0330
		public override void SetInt(int val)
		{
			this.value = (double)val;
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x000B213C File Offset: 0x000B033C
		public override void SetLong(long val)
		{
			this.value = (double)val;
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x000B2148 File Offset: 0x000B0348
		public override void SetDouble(double val)
		{
			this.value = val;
		}

		// Token: 0x060025B5 RID: 9653 RVA: 0x000B2154 File Offset: 0x000B0354
		public override void SetString(string val)
		{
			double.TryParse(val, out this.value);
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x000B2164 File Offset: 0x000B0364
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrDouble attrDouble = obj as AttrDouble;
			return attrDouble != null && this == attrDouble;
		}

		// Token: 0x060025B7 RID: 9655 RVA: 0x000B2190 File Offset: 0x000B0390
		public override int GetHashCode()
		{
			return (int)(base.AttrType ^ (AttrType)this.value.GetHashCode());
		}

		// Token: 0x060025B8 RID: 9656 RVA: 0x000B21A4 File Offset: 0x000B03A4
		protected override object GetValue()
		{
			return this.value;
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x000B21B4 File Offset: 0x000B03B4
		public static bool operator ==(AttrDouble la, AttrDouble ra)
		{
			return la.value == ra.value;
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x000B21C4 File Offset: 0x000B03C4
		public static bool operator !=(AttrDouble la, AttrDouble ra)
		{
			return !(la == ra);
		}

		// Token: 0x04001B86 RID: 7046
		protected double value;
	}
}
