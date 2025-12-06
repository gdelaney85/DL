using System;

namespace SocialPoint.Attributes
{
	// Token: 0x02000478 RID: 1144
	public class AttrBool : AttrValue
	{
		// Token: 0x0600255D RID: 9565 RVA: 0x000B1A80 File Offset: 0x000AFC80
		public AttrBool(bool v) : base(AttrValueType.BOOL)
		{
			this.value = v;
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x000B1A90 File Offset: 0x000AFC90
		public AttrBool(AttrBool attr) : this(attr.ToBool())
		{
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x000B1AA0 File Offset: 0x000AFCA0
		public override bool ToBool()
		{
			return this.value;
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x000B1AA8 File Offset: 0x000AFCA8
		public override string ToString()
		{
			return this.value.ToString();
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x000B1AB8 File Offset: 0x000AFCB8
		public override float ToFloat()
		{
			return (!this.value) ? 0f : 1f;
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x000B1AD4 File Offset: 0x000AFCD4
		public override int ToInt()
		{
			return (!this.value) ? 0 : 1;
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x000B1AE8 File Offset: 0x000AFCE8
		public override long ToLong()
		{
			return (!this.value) ? 0L : 1L;
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x000B1B00 File Offset: 0x000AFD00
		public override double ToDouble()
		{
			return (!this.value) ? 0.0 : 1.0;
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x000B1B30 File Offset: 0x000AFD30
		public override void SetFloat(float val)
		{
			this.value = (val != 0f);
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x000B1B44 File Offset: 0x000AFD44
		public override void SetInt(int val)
		{
			this.value = (val != 0);
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x000B1B5C File Offset: 0x000AFD5C
		public override void SetBool(bool val)
		{
			this.value = val;
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x000B1B68 File Offset: 0x000AFD68
		public override void SetString(string val)
		{
			string text = val.Trim();
			if (text == "true")
			{
				this.value = true;
			}
			else if (text == "false")
			{
				this.value = false;
			}
			else if (text == "0" || text.Length == 0)
			{
				this.value = false;
			}
			else
			{
				this.value = true;
			}
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x000B1BE4 File Offset: 0x000AFDE4
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrBool attrBool = obj as AttrBool;
			return attrBool != null && this == attrBool;
		}

		// Token: 0x0600256A RID: 9578 RVA: 0x000B1C10 File Offset: 0x000AFE10
		public override int GetHashCode()
		{
			return (int)(base.AttrType ^ (AttrType)this.value.GetHashCode());
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x000B1C24 File Offset: 0x000AFE24
		protected override object GetValue()
		{
			return this.value;
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x000B1C34 File Offset: 0x000AFE34
		public static bool operator ==(AttrBool la, AttrBool ra)
		{
			return la.value == ra.value;
		}

		// Token: 0x0600256D RID: 9581 RVA: 0x000B1C44 File Offset: 0x000AFE44
		public static bool operator !=(AttrBool la, AttrBool ra)
		{
			return !(la == ra);
		}

		// Token: 0x04001B81 RID: 7041
		protected bool value;
	}
}
