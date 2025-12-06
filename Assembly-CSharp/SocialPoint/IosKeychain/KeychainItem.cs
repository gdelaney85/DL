using System;

namespace SocialPoint.IosKeychain
{
	// Token: 0x02000506 RID: 1286
	public class KeychainItem
	{
		// Token: 0x06002AD1 RID: 10961 RVA: 0x000C510C File Offset: 0x000C330C
		public KeychainItem(string id, string accessGroup = null, string service = null)
		{
			string seedId = KeychainItem.SeedId;
			if (accessGroup == null)
			{
				accessGroup = KeychainItem.DefaultAccessGroup;
			}
			else if (seedId != null)
			{
				accessGroup = seedId + KeychainItem.kSeparator + accessGroup;
			}
			if (service == null)
			{
				service = accessGroup;
			}
			else if (seedId != null)
			{
				service = seedId + KeychainItem.kSeparator + service;
			}
			this.Id = id;
			this.AccessGroup = accessGroup;
			this.Service = service;
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06002AD3 RID: 10963 RVA: 0x000C5190 File Offset: 0x000C3390
		private KeychainBridge.ItemStruct BridgeItem
		{
			get
			{
				return new KeychainBridge.ItemStruct
				{
					Id = this.Id,
					Service = this.Service,
					AccessGroup = this.AccessGroup
				};
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06002AD4 RID: 10964 RVA: 0x000C51D0 File Offset: 0x000C33D0
		// (set) Token: 0x06002AD5 RID: 10965 RVA: 0x000C51E0 File Offset: 0x000C33E0
		public string Value
		{
			get
			{
				return KeychainBridge.SPUnityKeychainGet(this.BridgeItem);
			}
			set
			{
				int num = KeychainBridge.SPUnityKeychainSet(this.BridgeItem, value);
				if (num != 0)
				{
					throw new KeychainItemException(num);
				}
			}
		}

		// Token: 0x06002AD6 RID: 10966 RVA: 0x000C5208 File Offset: 0x000C3408
		public void Clear()
		{
			int num = KeychainBridge.SPUnityKeychainClear(this.BridgeItem);
			if (num != 0)
			{
				throw new KeychainItemException(num);
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06002AD7 RID: 10967 RVA: 0x000C5230 File Offset: 0x000C3430
		public static string DefaultAccessGroup
		{
			get
			{
				if (KeychainItem._defaultAccessGroup == null)
				{
					KeychainItem._defaultAccessGroup = KeychainBridge.SPUnityKeychainGetDefaultAccessGroup();
				}
				return KeychainItem._defaultAccessGroup;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06002AD8 RID: 10968 RVA: 0x000C524C File Offset: 0x000C344C
		public static string SeedId
		{
			get
			{
				string[] array = KeychainItem.DefaultAccessGroup.Split(new string[]
				{
					KeychainItem.kSeparator
				}, StringSplitOptions.None);
				if (array.Length > 0)
				{
					return array[0];
				}
				return null;
			}
		}

		// Token: 0x04001E36 RID: 7734
		public string Id;

		// Token: 0x04001E37 RID: 7735
		public string AccessGroup;

		// Token: 0x04001E38 RID: 7736
		public string Service;

		// Token: 0x04001E39 RID: 7737
		public static readonly string kSeparator = ".";

		// Token: 0x04001E3A RID: 7738
		private static string _defaultAccessGroup;
	}
}
