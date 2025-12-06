using System;

namespace SocialPoint.Attributes
{
	// Token: 0x0200047C RID: 1148
	public class AttrFloat : AttrValue
	{
		// Token: 0x0600259D RID: 9629 RVA: 0x000B1FF0 File Offset: 0x000B01F0
		public AttrFloat(float v) : base(AttrValueType.FLOAT)
		{
			this.value = v;
		}

		// Token: 0x0600259E RID: 9630 RVA: 0x000B2000 File Offset: 0x000B0200
		public AttrFloat(AttrFloat attr) : this(attr.ToFloat())
		{
		}

		// Token: 0x0600259F RID: 9631 RVA: 0x000B2010 File Offset: 0x000B0210
		public override string ToString()
		{
			return this.value.ToString();
		}

		// Token: 0x060025A0 RID: 9632 RVA: 0x000B2020 File Offset: 0x000B0220
		public override float ToFloat()
		{
			return this.value;
		}

		// Token: 0x060025A1 RID: 9633 RVA: 0x000B2028 File Offset: 0x000B0228
		public override int ToInt()
		{
			return (int)this.value;
		}

		// Token: 0x060025A2 RID: 9634 RVA: 0x000B2034 File Offset: 0x000B0234
		public override void SetString(string val)
		{
			float.TryParse(val, out this.value);
		}

		// Token: 0x060025A3 RID: 9635 RVA: 0x000B2044 File Offset: 0x000B0244
		public override void SetInt(int val)
		{
			this.value = (float)val;
		}

		// Token: 0x060025A4 RID: 9636 RVA: 0x000B2050 File Offset: 0x000B0250
		public override void SetFloat(float val)
		{
			this.value = val;
		}

		// Token: 0x060025A5 RID: 9637 RVA: 0x000B205C File Offset: 0x000B025C
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrFloat attrFloat = obj as AttrFloat;
			return attrFloat != null && this == attrFloat;
		}

		// Token: 0x060025A6 RID: 9638 RVA: 0x000B2088 File Offset: 0x000B0288
		public override int GetHashCode()
		{
			return (int)(base.AttrType ^ (AttrType)this.value.GetHashCode());
		}

		// Token: 0x060025A7 RID: 9639 RVA: 0x000B209C File Offset: 0x000B029C
		protected override object GetValue()
		{
			return this.value;
		}

		// Token: 0x060025A8 RID: 9640 RVA: 0x000B20AC File Offset: 0x000B02AC
		public static bool operator ==(AttrFloat la, AttrFloat ra)
		{
			return la.value == ra.value;
		}

		// Token: 0x060025A9 RID: 9641 RVA: 0x000B20BC File Offset: 0x000B02BC
		public static bool operator !=(AttrFloat la, AttrFloat ra)
		{
			return !(la == ra);
		}

		// Token: 0x04001B85 RID: 7045
		protected float value;
	}
}
