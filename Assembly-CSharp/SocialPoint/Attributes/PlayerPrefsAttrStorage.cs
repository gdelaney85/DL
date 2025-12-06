using System;
using UnityEngine;

namespace SocialPoint.Attributes
{
	// Token: 0x02000490 RID: 1168
	public class PlayerPrefsAttrStorage : IAttrStorage
	{
		// Token: 0x0600264D RID: 9805 RVA: 0x000B4054 File Offset: 0x000B2254
		public Attr Load(string key)
		{
			if (this.Prefix != null)
			{
				key = this.Prefix + key;
			}
			string @string = PlayerPrefs.GetString(key, null);
			if (string.IsNullOrEmpty(@string))
			{
				return null;
			}
			return this.Parser.ParseString(@string);
		}

		// Token: 0x0600264E RID: 9806 RVA: 0x000B409C File Offset: 0x000B229C
		public bool Has(string key)
		{
			if (this.Prefix != null)
			{
				key = this.Prefix + key;
			}
			return PlayerPrefs.HasKey(key);
		}

		// Token: 0x0600264F RID: 9807 RVA: 0x000B40C0 File Offset: 0x000B22C0
		public void Save(string key, Attr attr)
		{
			string value = this.Serializer.SerializeString(attr);
			if (this.Prefix != null)
			{
				key = this.Prefix + key;
			}
			PlayerPrefs.SetString(key, value);
			PlayerPrefs.Save();
		}

		// Token: 0x06002650 RID: 9808 RVA: 0x000B4100 File Offset: 0x000B2300
		public void Remove(string key)
		{
			if (this.Prefix != null)
			{
				key = this.Prefix + key;
			}
			PlayerPrefs.DeleteKey(key);
		}

		// Token: 0x04001BB3 RID: 7091
		public IAttrSerializer Serializer = new JsonAttrSerializer();

		// Token: 0x04001BB4 RID: 7092
		public IAttrParser Parser = new JsonAttrParser();

		// Token: 0x04001BB5 RID: 7093
		public string Prefix = string.Empty;
	}
}
