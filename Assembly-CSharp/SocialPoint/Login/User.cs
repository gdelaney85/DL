using System;
using System.Collections.Generic;
using System.IO;
using SocialPoint.Attributes;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.Login
{
	// Token: 0x02000520 RID: 1312
	public class User
	{
		// Token: 0x06002C6D RID: 11373 RVA: 0x000CB204 File Offset: 0x000C9404
		public User() : this(0UL, null, null)
		{
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x000CB210 File Offset: 0x000C9410
		public User(ulong userId, List<UserMapping> links = null, AttrDic info = null)
		{
			this.Id = userId;
			this.TempId = RandomUtils.GenerateSecurityToken();
			this.Names = new Dictionary<string, string>();
			this.PhotoPaths = new Dictionary<string, string>();
			this.Links = (links ?? new List<UserMapping>());
			this.Info = (info ?? new AttrDic(null));
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x000CB274 File Offset: 0x000C9474
		public User(User other)
		{
			this.Id = other.Id;
			this.Names = other.Names;
			this.PhotoPaths = ((other.PhotoPaths == null) ? new Dictionary<string, string>() : new Dictionary<string, string>(other.PhotoPaths));
			this.Links = new List<UserMapping>(other.Links);
			this.Info = new AttrDic(other.Info);
			this.TempId = other.TempId;
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06002C70 RID: 11376 RVA: 0x000CB2F4 File Offset: 0x000C94F4
		// (set) Token: 0x06002C71 RID: 11377 RVA: 0x000CB2FC File Offset: 0x000C94FC
		public ulong Id { get; set; }

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06002C72 RID: 11378 RVA: 0x000CB308 File Offset: 0x000C9508
		// (set) Token: 0x06002C73 RID: 11379 RVA: 0x000CB310 File Offset: 0x000C9510
		public Dictionary<string, string> Names { get; set; }

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06002C74 RID: 11380 RVA: 0x000CB31C File Offset: 0x000C951C
		// (set) Token: 0x06002C75 RID: 11381 RVA: 0x000CB324 File Offset: 0x000C9524
		public Dictionary<string, string> PhotoPaths { get; set; }

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06002C76 RID: 11382 RVA: 0x000CB330 File Offset: 0x000C9530
		// (set) Token: 0x06002C77 RID: 11383 RVA: 0x000CB338 File Offset: 0x000C9538
		public List<UserMapping> Links { get; set; }

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06002C78 RID: 11384 RVA: 0x000CB344 File Offset: 0x000C9544
		// (set) Token: 0x06002C79 RID: 11385 RVA: 0x000CB34C File Offset: 0x000C954C
		public AttrDic Info { get; set; }

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06002C7A RID: 11386 RVA: 0x000CB358 File Offset: 0x000C9558
		// (set) Token: 0x06002C7B RID: 11387 RVA: 0x000CB360 File Offset: 0x000C9560
		public string TempId { get; set; }

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06002C7C RID: 11388 RVA: 0x000CB36C File Offset: 0x000C956C
		public Texture2D PhotoTexture
		{
			get
			{
				if (this._photoTexture == null && File.Exists(this.PhotoPath))
				{
					byte[] data = File.ReadAllBytes(this.PhotoPath);
					this._photoTexture = new Texture2D(1, 1);
					this._photoTexture.LoadImage(data);
				}
				return this._photoTexture;
			}
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x000CB3C8 File Offset: 0x000C95C8
		[Obsolete("Use AppRequestRecipient property")]
		public UserMapping GetAppRequestRecipient()
		{
			return this.AppRequestRecipient;
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06002C7E RID: 11390 RVA: 0x000CB3D0 File Offset: 0x000C95D0
		public UserMapping AppRequestRecipient
		{
			get
			{
				if (this.AppInstalled)
				{
					return new UserMapping(this.Id.ToString(), null);
				}
				if (this.Links.Count > 0)
				{
					return this.Links[0];
				}
				return default(UserMapping);
			}
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x000CB424 File Offset: 0x000C9624
		public string GetExternalId(string provider)
		{
			foreach (UserMapping userMapping in this.Links)
			{
				if (userMapping.Provider == provider)
				{
					return userMapping.Id;
				}
			}
			return null;
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x000CB474 File Offset: 0x000C9674
		public List<string> GetExternalIds(string provider)
		{
			List<string> list = new List<string>();
			foreach (UserMapping userMapping in this.Links)
			{
				if (userMapping.Provider == provider)
				{
					list.Add(userMapping.Id);
				}
			}
			return list;
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x000CB4CC File Offset: 0x000C96CC
		public bool HasLink(string provider, string externalId = null)
		{
			foreach (UserMapping userMapping in this.Links)
			{
				if (userMapping.Provider == provider && (externalId == null || userMapping.Id == externalId))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x000CB52C File Offset: 0x000C972C
		public bool HasExactLink(string provider, string externalId = null)
		{
			foreach (UserMapping userMapping in this.Links)
			{
				if (userMapping.Provider == provider && userMapping.Id == externalId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002C83 RID: 11395 RVA: 0x000CB588 File Offset: 0x000C9788
		public bool AddLink(string externalId, string provider)
		{
			if (this.HasLink(provider, externalId))
			{
				return false;
			}
			this.Links.Add(new UserMapping(externalId, provider));
			return true;
		}

		// Token: 0x06002C84 RID: 11396 RVA: 0x000CB5B8 File Offset: 0x000C97B8
		public void AddName(string name, string provider = "")
		{
			this.Names[provider] = name;
		}

		// Token: 0x06002C85 RID: 11397 RVA: 0x000CB5C8 File Offset: 0x000C97C8
		public string GetName(string provider)
		{
			string result = null;
			this.Names.TryGetValue(provider, out result);
			return result;
		}

		// Token: 0x06002C86 RID: 11398 RVA: 0x000CB5E8 File Offset: 0x000C97E8
		[Obsolete("Use Name property")]
		public string GetName()
		{
			return this.Name + string.Empty;
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06002C87 RID: 11399 RVA: 0x000CB5FC File Offset: 0x000C97FC
		public string Name
		{
			get
			{
				foreach (KeyValuePair<string, string> keyValuePair in this.Names)
				{
					if (!string.IsNullOrEmpty(keyValuePair.Value))
					{
						return keyValuePair.Value;
					}
				}
				return null;
			}
		}

		// Token: 0x06002C88 RID: 11400 RVA: 0x000CB648 File Offset: 0x000C9848
		public void AddPhotoPath(string photoPath, string provider = "")
		{
			this.PhotoPaths[provider] = photoPath;
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x000CB658 File Offset: 0x000C9858
		public string GetPhotoPath(string provider)
		{
			string result = null;
			this.PhotoPaths.TryGetValue(provider, out result);
			return result;
		}

		// Token: 0x06002C8A RID: 11402 RVA: 0x000CB678 File Offset: 0x000C9878
		[Obsolete("Use PhotoPath property")]
		public string GetPhotoPath()
		{
			return this.PhotoPath;
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06002C8B RID: 11403 RVA: 0x000CB680 File Offset: 0x000C9880
		public string PhotoPath
		{
			get
			{
				foreach (KeyValuePair<string, string> keyValuePair in this.PhotoPaths)
				{
					if (!string.IsNullOrEmpty(keyValuePair.Value))
					{
						return keyValuePair.Value;
					}
				}
				return null;
			}
		}

		// Token: 0x06002C8C RID: 11404 RVA: 0x000CB6CC File Offset: 0x000C98CC
		[Obsolete("Use AppInstalled property")]
		public bool UsesApp()
		{
			return this.AppInstalled;
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06002C8D RID: 11405 RVA: 0x000CB6D4 File Offset: 0x000C98D4
		public bool AppInstalled
		{
			get
			{
				return this.Id != 0UL;
			}
		}

		// Token: 0x06002C8E RID: 11406 RVA: 0x000CB6E4 File Offset: 0x000C98E4
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			User user = obj as User;
			return user != null && this == user;
		}

		// Token: 0x06002C8F RID: 11407 RVA: 0x000CB710 File Offset: 0x000C9910
		public override int GetHashCode()
		{
			return (int)this.Id;
		}

		// Token: 0x06002C90 RID: 11408 RVA: 0x000CB71C File Offset: 0x000C991C
		public bool Combine(User other)
		{
			if (this != other)
			{
				this.Id = other.Id;
				this.TempId = other.TempId;
				this.Links = new List<UserMapping>(other.Links);
				this.Info = new AttrDic(other.Info);
				this.PhotoPaths = new Dictionary<string, string>(other.PhotoPaths);
				this.Names = new Dictionary<string, string>(other.Names);
				return true;
			}
			return false;
		}

		// Token: 0x06002C91 RID: 11409 RVA: 0x000CB794 File Offset: 0x000C9994
		public override string ToString()
		{
			return string.Format("[User: Id={0}, Names={1}, PhotoPaths={2}, Links={3}, Info={4}, TempId={5}]", new object[]
			{
				this.Id,
				this.Name,
				this.PhotoPath,
				this.Links,
				this.Info,
				this.TempId
			});
		}

		// Token: 0x06002C92 RID: 11410 RVA: 0x000CB7EC File Offset: 0x000C99EC
		public static bool operator ==(User lu, User ru)
		{
			if (object.ReferenceEquals(lu, null))
			{
				return object.ReferenceEquals(ru, null);
			}
			if (object.ReferenceEquals(ru, null))
			{
				return false;
			}
			if (lu.AppInstalled && lu.Id == ru.Id)
			{
				return true;
			}
			foreach (UserMapping userMapping in lu.Links)
			{
				if (ru.HasLink(userMapping.Provider, userMapping.Id))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002C93 RID: 11411 RVA: 0x000CB884 File Offset: 0x000C9A84
		public static bool operator !=(User lu, User ru)
		{
			return !(lu == ru);
		}

		// Token: 0x04001F8B RID: 8075
		private Texture2D _photoTexture;
	}
}
