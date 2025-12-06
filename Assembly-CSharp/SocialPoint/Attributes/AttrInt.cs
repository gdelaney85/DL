using System;

namespace SocialPoint.Attributes
{
	// Token: 0x02000479 RID: 1145
	public class AttrInt : AttrValue
	{
		// Token: 0x0600256E RID: 9582 RVA: 0x000B1C50 File Offset: 0x000AFE50
		public AttrInt(int v) : base(AttrValueType.INT)
		{
			this.value = v;
		}

		// Token: 0x0600256F RID: 9583 RVA: 0x000B1C60 File Offset: 0x000AFE60
		public AttrInt(AttrInt attr) : this(attr.ToInt())
		{
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x000B1C70 File Offset: 0x000AFE70
		public override string ToString()
		{
			return this.value.ToString();
		}

		// Token: 0x06002571 RID: 9585 RVA: 0x000B1C80 File Offset: 0x000AFE80
		public override int ToInt()
		{
			return this.value;
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x000B1C88 File Offset: 0x000AFE88
		public override void SetInt(int val)
		{
			this.value = val;
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x000B1C94 File Offset: 0x000AFE94
		public override void SetString(string val)
		{
			int.TryParse(val, out this.value);
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x000B1CA4 File Offset: 0x000AFEA4
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrInt attrInt = obj as AttrInt;
			return attrInt != null && this == attrInt;
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x000B1CD0 File Offset: 0x000AFED0
		public override int GetHashCode()
		{
			return (int)(base.AttrType ^ (AttrType)this.value.GetHashCode());
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x000B1CE4 File Offset: 0x000AFEE4
		protected override object GetValue()
		{
			return this.value;
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x000B1CF4 File Offset: 0x000AFEF4
		public static bool operator ==(AttrInt la, AttrInt ra)
		{
			return la.value == ra.value;
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x000B1D04 File Offset: 0x000AFF04
		public static bool operator !=(AttrInt la, AttrInt ra)
		{
			return !(la == ra);
		}

		// Token: 0x04001B82 RID: 7042
		protected int value;
	}
}
