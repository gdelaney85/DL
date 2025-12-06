using System;

namespace SocialPoint.Attributes
{
	// Token: 0x02000476 RID: 1142
	public class AttrEmpty : Attr
	{
		// Token: 0x06002533 RID: 9523 RVA: 0x000B1594 File Offset: 0x000AF794
		public AttrEmpty() : base(AttrType.EMPTY)
		{
		}

		// Token: 0x06002534 RID: 9524 RVA: 0x000B15A0 File Offset: 0x000AF7A0
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrEmpty attrEmpty = obj as AttrEmpty;
			return attrEmpty != null && this == attrEmpty;
		}

		// Token: 0x06002535 RID: 9525 RVA: 0x000B15CC File Offset: 0x000AF7CC
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06002536 RID: 9526 RVA: 0x000B15D4 File Offset: 0x000AF7D4
		public override string ToString()
		{
			return "NULL";
		}

		// Token: 0x06002537 RID: 9527 RVA: 0x000B15DC File Offset: 0x000AF7DC
		public static bool operator ==(AttrEmpty la, AttrEmpty ra)
		{
			return true;
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x000B15E0 File Offset: 0x000AF7E0
		public static bool operator !=(AttrEmpty la, AttrEmpty ra)
		{
			return false;
		}

		// Token: 0x04001B7F RID: 7039
		private const string NullString = "NULL";
	}
}
