using System;

namespace SocialPoint.Attributes
{
	// Token: 0x0200047A RID: 1146
	public class AttrLong : AttrValue
	{
		// Token: 0x06002579 RID: 9593 RVA: 0x000B1D10 File Offset: 0x000AFF10
		public AttrLong(long v) : base(AttrValueType.LONG)
		{
			this.value = v;
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x000B1D20 File Offset: 0x000AFF20
		public AttrLong(AttrLong attr) : this(attr.ToLong())
		{
		}

		// Token: 0x0600257B RID: 9595 RVA: 0x000B1D30 File Offset: 0x000AFF30
		public override string ToString()
		{
			return this.value.ToString();
		}

		// Token: 0x0600257C RID: 9596 RVA: 0x000B1D40 File Offset: 0x000AFF40
		public override float ToFloat()
		{
			return (float)this.value;
		}

		// Token: 0x0600257D RID: 9597 RVA: 0x000B1D4C File Offset: 0x000AFF4C
		public override int ToInt()
		{
			return (int)this.value;
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x000B1D58 File Offset: 0x000AFF58
		public override long ToLong()
		{
			return this.value;
		}

		// Token: 0x0600257F RID: 9599 RVA: 0x000B1D60 File Offset: 0x000AFF60
		public override double ToDouble()
		{
			return (double)this.value;
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x000B1D6C File Offset: 0x000AFF6C
		public override void SetFloat(float val)
		{
			this.value = (long)val;
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x000B1D78 File Offset: 0x000AFF78
		public override void SetInt(int val)
		{
			this.value = (long)val;
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x000B1D84 File Offset: 0x000AFF84
		public override void SetLong(long val)
		{
			this.value = val;
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x000B1D90 File Offset: 0x000AFF90
		public override void SetDouble(double val)
		{
			this.value = (long)val;
		}

		// Token: 0x06002584 RID: 9604 RVA: 0x000B1D9C File Offset: 0x000AFF9C
		public override void SetString(string val)
		{
			long.TryParse(val, out this.value);
		}

		// Token: 0x06002585 RID: 9605 RVA: 0x000B1DAC File Offset: 0x000AFFAC
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrLong attrLong = obj as AttrLong;
			return attrLong != null && this == attrLong;
		}

		// Token: 0x06002586 RID: 9606 RVA: 0x000B1DD8 File Offset: 0x000AFFD8
		public override int GetHashCode()
		{
			return (int)(base.AttrType ^ (AttrType)this.value.GetHashCode());
		}

		// Token: 0x06002587 RID: 9607 RVA: 0x000B1DEC File Offset: 0x000AFFEC
		protected override object GetValue()
		{
			return this.value;
		}

		// Token: 0x06002588 RID: 9608 RVA: 0x000B1DFC File Offset: 0x000AFFFC
		public static bool operator ==(AttrLong la, AttrLong ra)
		{
			return la.value == ra.value;
		}

		// Token: 0x06002589 RID: 9609 RVA: 0x000B1E0C File Offset: 0x000B000C
		public static bool operator !=(AttrLong la, AttrLong ra)
		{
			return !(la == ra);
		}

		// Token: 0x04001B83 RID: 7043
		protected long value;
	}
}
