using System;
using SocialPoint.IosKeychain;

namespace SocialPoint.Attributes
{
	// Token: 0x0200048A RID: 1162
	internal class KeychainAttrStorage : IAttrStorage
	{
		// Token: 0x06002633 RID: 9779 RVA: 0x000B3778 File Offset: 0x000B1978
		public KeychainAttrStorage(string prefix = null, string accessGroup = null, string service = null)
		{
			this.Prefix = prefix;
			this.AccessGroup = accessGroup;
			this.Service = service;
		}

		// Token: 0x06002634 RID: 9780 RVA: 0x000B37D8 File Offset: 0x000B19D8
		public Attr Load(string key)
		{
			if (this.Prefix != null)
			{
				key = this.Prefix + key;
			}
			string value = new KeychainItem(key, this.AccessGroup, this.Service).Value;
			if (value == null)
			{
				return null;
			}
			return this.Parser.ParseString(value);
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x000B382C File Offset: 0x000B1A2C
		public bool Has(string key)
		{
			if (this.Prefix != null)
			{
				key = this.Prefix + key;
			}
			return new KeychainItem(key, this.AccessGroup, this.Service).Value != null;
		}

		// Token: 0x06002636 RID: 9782 RVA: 0x000B3870 File Offset: 0x000B1A70
		public void Save(string key, Attr attr)
		{
			if (this.Prefix != null)
			{
				key = this.Prefix + key;
			}
			string value = this.Serializer.SerializeString(attr);
			new KeychainItem(key, this.AccessGroup, this.Service).Value = value;
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x000B38BC File Offset: 0x000B1ABC
		public void Remove(string key)
		{
			if (this.Prefix != null)
			{
				key = this.Prefix + key;
			}
			new KeychainItem(key, this.AccessGroup, this.Service).Clear();
		}

		// Token: 0x04001BA7 RID: 7079
		public IAttrSerializer Serializer = new JsonAttrSerializer();

		// Token: 0x04001BA8 RID: 7080
		public IAttrParser Parser = new JsonAttrParser();

		// Token: 0x04001BA9 RID: 7081
		public string Prefix = string.Empty;

		// Token: 0x04001BAA RID: 7082
		public string AccessGroup = string.Empty;

		// Token: 0x04001BAB RID: 7083
		public string Service = string.Empty;
	}
}
