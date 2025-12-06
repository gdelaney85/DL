using System;

namespace SocialPoint.Attributes
{
	// Token: 0x0200047B RID: 1147
	public class AttrString : AttrValue
	{
		// Token: 0x0600258A RID: 9610 RVA: 0x000B1E18 File Offset: 0x000B0018
		public AttrString(string v = null) : base(AttrValueType.STRING)
		{
			if (v == null)
			{
				v = string.Empty;
			}
			this.value = v;
		}

		// Token: 0x0600258B RID: 9611 RVA: 0x000B1E38 File Offset: 0x000B0038
		public AttrString(AttrString attr) : this(attr.ToString())
		{
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x000B1E48 File Offset: 0x000B0048
		public override string ToString()
		{
			return this.value.ToString();
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x000B1E58 File Offset: 0x000B0058
		public override float ToFloat()
		{
			float result = 0f;
			if (float.TryParse(this.value, out result))
			{
				return result;
			}
			return 0f;
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x000B1E84 File Offset: 0x000B0084
		public override int ToInt()
		{
			int result = 0;
			if (int.TryParse(this.value, out result))
			{
				return result;
			}
			return 0;
		}

		// Token: 0x0600258F RID: 9615 RVA: 0x000B1EA8 File Offset: 0x000B00A8
		public override long ToLong()
		{
			long result = 0L;
			if (long.TryParse(this.value, out result))
			{
				return result;
			}
			return 0L;
		}

		// Token: 0x06002590 RID: 9616 RVA: 0x000B1ED0 File Offset: 0x000B00D0
		public override double ToDouble()
		{
			double result = 0.0;
			if (double.TryParse(this.value, out result))
			{
				return result;
			}
			return 0.0;
		}

		// Token: 0x06002591 RID: 9617 RVA: 0x000B1F04 File Offset: 0x000B0104
		public override bool ToBool()
		{
			bool flag = false;
			return bool.TryParse(this.value, out flag) && flag;
		}

		// Token: 0x06002592 RID: 9618 RVA: 0x000B1F28 File Offset: 0x000B0128
		public override void SetFloat(float val)
		{
			this.value = val.ToString();
		}

		// Token: 0x06002593 RID: 9619 RVA: 0x000B1F38 File Offset: 0x000B0138
		public override void SetInt(int val)
		{
			this.value = val.ToString();
		}

		// Token: 0x06002594 RID: 9620 RVA: 0x000B1F48 File Offset: 0x000B0148
		public override void SetBool(bool val)
		{
			this.value = val.ToString();
		}

		// Token: 0x06002595 RID: 9621 RVA: 0x000B1F58 File Offset: 0x000B0158
		public override void SetLong(long val)
		{
			this.value = val.ToString();
		}

		// Token: 0x06002596 RID: 9622 RVA: 0x000B1F68 File Offset: 0x000B0168
		public override void SetDouble(double val)
		{
			this.value = val.ToString();
		}

		// Token: 0x06002597 RID: 9623 RVA: 0x000B1F78 File Offset: 0x000B0178
		public override void SetString(string val)
		{
			this.value = val.ToString();
		}

		// Token: 0x06002598 RID: 9624 RVA: 0x000B1F88 File Offset: 0x000B0188
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrString attrString = obj as AttrString;
			return attrString != null && this == attrString;
		}

		// Token: 0x06002599 RID: 9625 RVA: 0x000B1FB4 File Offset: 0x000B01B4
		public override int GetHashCode()
		{
			return (int)(base.AttrType ^ (AttrType)this.value.GetHashCode());
		}

		// Token: 0x0600259A RID: 9626 RVA: 0x000B1FC8 File Offset: 0x000B01C8
		protected override object GetValue()
		{
			return this.value;
		}

		// Token: 0x0600259B RID: 9627 RVA: 0x000B1FD0 File Offset: 0x000B01D0
		public static bool operator ==(AttrString la, AttrString ra)
		{
			return la.value == ra.value;
		}

		// Token: 0x0600259C RID: 9628 RVA: 0x000B1FE4 File Offset: 0x000B01E4
		public static bool operator !=(AttrString la, AttrString ra)
		{
			return !(la == ra);
		}

		// Token: 0x04001B84 RID: 7044
		protected string value;
	}
}
