using System;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Utils;

namespace SocialPoint.ServerSync
{
	// Token: 0x02000560 RID: 1376
	public class Command
	{
		// Token: 0x06002EED RID: 12013 RVA: 0x000D1E38 File Offset: 0x000D0038
		public Command(string name, Attr args = null, bool unique = false, bool atomic = true)
		{
			this.Id = RandomUtils.GetUuid(null);
			this.Name = name;
			this.Arguments = args;
			this.Unique = unique;
			this.Atomic = atomic;
			this.Timestamp = TimeUtils.Timestamp;
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x000D1E80 File Offset: 0x000D0080
		public Command(Attr data)
		{
			this.FromAttr(data);
		}

		// Token: 0x06002EF0 RID: 12016 RVA: 0x000D1EDC File Offset: 0x000D00DC
		public override string ToString()
		{
			return this.ToAttr().ToString();
		}

		// Token: 0x06002EF1 RID: 12017 RVA: 0x000D1EEC File Offset: 0x000D00EC
		public void FromAttr(Attr data)
		{
			AttrDic assertDic = data.AssertDic;
			this.Id = assertDic.GetValue(Command.AttrKeyId).ToString();
			this.Name = assertDic.GetValue(Command.AttrKeyName).ToString();
			this.Timestamp = assertDic.GetValue(Command.AttrKeyTimestamp).ToLong();
			this.Unique = assertDic.GetValue(Command.AttrKeyUnique).ToBool();
			this.Atomic = assertDic.GetValue(Command.AttrKeyAtomic).ToBool();
			this.Arguments = assertDic.Get(Command.AttrKeyArguments);
		}

		// Token: 0x06002EF2 RID: 12018 RVA: 0x000D1F80 File Offset: 0x000D0180
		public Attr ToAttr()
		{
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue(Command.AttrKeyId, this.Id);
			attrDic.SetValue(Command.AttrKeyName, this.Name);
			attrDic.SetValue(Command.AttrKeyUnique, this.Unique);
			attrDic.SetValue(Command.AttrKeyAtomic, this.Atomic);
			attrDic.SetValue(Command.AttrKeyTimestamp, this.Timestamp);
			if (this.Arguments != null)
			{
				attrDic.Set(Command.AttrKeyArguments, this.Arguments);
			}
			return attrDic;
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x000D2014 File Offset: 0x000D0214
		public Attr ToRequestAttr()
		{
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue(Command.AttrKeyId, this.Id);
			attrDic.SetValue(Command.AttrKeyName, this.Name);
			attrDic.SetValue(Command.AttrKeyTimestamp, this.Timestamp);
			if (this.Arguments != null)
			{
				attrDic.Set(Command.AttrKeyArguments, this.Arguments);
			}
			return attrDic;
		}

		// Token: 0x06002EF4 RID: 12020 RVA: 0x000D2084 File Offset: 0x000D0284
		public Error Validate(Attr response)
		{
			return null;
		}

		// Token: 0x0400213D RID: 8509
		public string Id;

		// Token: 0x0400213E RID: 8510
		public string Name;

		// Token: 0x0400213F RID: 8511
		public long Timestamp;

		// Token: 0x04002140 RID: 8512
		public bool Unique;

		// Token: 0x04002141 RID: 8513
		public bool Atomic;

		// Token: 0x04002142 RID: 8514
		public Attr Arguments;

		// Token: 0x04002143 RID: 8515
		private static readonly string AttrKeyName = "cmd";

		// Token: 0x04002144 RID: 8516
		private static readonly string AttrKeyId = "cid";

		// Token: 0x04002145 RID: 8517
		private static readonly string AttrKeyTimestamp = "ts";

		// Token: 0x04002146 RID: 8518
		private static readonly string AttrKeyArguments = "args";

		// Token: 0x04002147 RID: 8519
		private static readonly string AttrKeyUnique = "unique";

		// Token: 0x04002148 RID: 8520
		private static readonly string AttrKeyAtomic = "atomic";
	}
}
