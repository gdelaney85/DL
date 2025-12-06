using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;

namespace SocialPoint.Login
{
	// Token: 0x02000516 RID: 1302
	public abstract class ILink
	{
		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06002B8C RID: 11148
		public abstract string Name { get; }

		// Token: 0x06002B8D RID: 11149 RVA: 0x000C7920 File Offset: 0x000C5B20
		public virtual void OnNewLocalUser(LocalUser user)
		{
			this.UpdateLocalUser(user);
		}

		// Token: 0x06002B8E RID: 11150
		public abstract void AddStateChangeDelegate(StateChangeDelegate cbk);

		// Token: 0x06002B8F RID: 11151
		public abstract void Login(ErrorDelegate cbk);

		// Token: 0x06002B90 RID: 11152
		public abstract void Logout();

		// Token: 0x06002B91 RID: 11153
		public abstract void NotifyAppRequestRecipients(AppRequest req, ErrorDelegate cbk);

		// Token: 0x06002B92 RID: 11154
		public abstract void UpdateUser(User user);

		// Token: 0x06002B93 RID: 11155
		public abstract void UpdateLocalUser(LocalUser user);

		// Token: 0x06002B94 RID: 11156
		public abstract AttrDic GetLinkData();

		// Token: 0x06002B95 RID: 11157
		public abstract void GetFriendsData(ref List<UserMapping> mappings);

		// Token: 0x06002B96 RID: 11158
		public abstract void UpdateUserPhoto(User user, uint photoSize, ErrorDelegate cbk);

		// Token: 0x06002B97 RID: 11159
		public abstract bool IsFriend(User user);

		// Token: 0x06002B98 RID: 11160
		public abstract void SetSilent(bool silent);
	}
}
