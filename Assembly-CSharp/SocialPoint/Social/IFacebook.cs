using System;
using System.Collections.Generic;
using System.Linq;
using SocialPoint.Base;

namespace SocialPoint.Social
{
	// Token: 0x02000573 RID: 1395
	public abstract class IFacebook
	{
		// Token: 0x1400007F RID: 127
		// (add) Token: 0x06002FE3 RID: 12259 RVA: 0x000D4584 File Offset: 0x000D2784
		// (remove) Token: 0x06002FE4 RID: 12260 RVA: 0x000D45A0 File Offset: 0x000D27A0
		public event FacebookStateChangeDelegate StateChangeEvent;

		// Token: 0x14000080 RID: 128
		// (add) Token: 0x06002FE5 RID: 12261 RVA: 0x000D45BC File Offset: 0x000D27BC
		// (remove) Token: 0x06002FE6 RID: 12262 RVA: 0x000D45D8 File Offset: 0x000D27D8
		public event TrackEventDelegate TrackEvent;

		// Token: 0x06002FE7 RID: 12263 RVA: 0x000D45F4 File Offset: 0x000D27F4
		protected void NotifyStateChanged()
		{
			if (this.StateChangeEvent != null)
			{
				this.StateChangeEvent();
			}
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x000D460C File Offset: 0x000D280C
		protected void TrackLoginStartEvent(string uid)
		{
			SocialEventTracker.TrackLoginStartEvent(uid, "fb", this.TrackEvent);
		}

		// Token: 0x06002FE9 RID: 12265 RVA: 0x000D4620 File Offset: 0x000D2820
		protected void TrackLoginEndEvent(string uid, string result)
		{
			SocialEventTracker.TrackLoginEndEvent(uid, result, "fb", this.TrackEvent);
		}

		// Token: 0x06002FEA RID: 12266 RVA: 0x000D4634 File Offset: 0x000D2834
		protected void DoPostOnWall(FacebookWallPost post, Error err, FacebookWallPostDelegate cbk)
		{
			if (!Error.IsNullOrEmpty(err))
			{
				this.PostOnWallFinish(post, err, cbk);
				return;
			}
			FacebookGraphQuery facebookGraphQuery = new FacebookGraphQuery(post.To + "/feed", FacebookGraphQuery.MethodType.POST);
			facebookGraphQuery.AddParam("picture", post.Picture.AbsoluteUri);
			facebookGraphQuery.AddParam("link", post.Link.AbsoluteUri);
			facebookGraphQuery.AddParam("name", post.Name);
			facebookGraphQuery.AddParam("caption", post.Caption);
			facebookGraphQuery.AddParam("message", post.Message);
			facebookGraphQuery.AddParam("description", post.Description);
			facebookGraphQuery.AddParam("actions", post.GetActionsJson());
			this.QueryGraph(facebookGraphQuery, delegate(FacebookGraphQuery query, Error err2)
			{
				this.PostOnWallGraphQueryFinish(query, post, err2, cbk);
			});
		}

		// Token: 0x06002FEB RID: 12267 RVA: 0x000D4750 File Offset: 0x000D2950
		protected void PostOnWallGraphQueryFinish(FacebookGraphQuery query, FacebookWallPost post, Error err, FacebookWallPostDelegate cbk)
		{
			post.PostId = query.Params.GetValue("post_id").ToString();
			this.PostOnWallFinish(post, err, cbk);
		}

		// Token: 0x06002FEC RID: 12268 RVA: 0x000D4784 File Offset: 0x000D2984
		protected void PostOnWallFinish(FacebookWallPost post, Error err, FacebookWallPostDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(post, err);
			}
		}

		// Token: 0x06002FED RID: 12269 RVA: 0x000D4794 File Offset: 0x000D2994
		public string GetFriendsIds(FacebookFriendFilterDelegate includeFriend = null)
		{
			string[] value = (from user in this.Friends
			where includeFriend == null || includeFriend(user)
			select user.UserId).ToArray<string>();
			return string.Join(",", value);
		}

		// Token: 0x06002FEE RID: 12270
		public abstract void SendAppRequest(FacebookAppRequest req, FacebookAppRequestDelegate cbk = null);

		// Token: 0x06002FEF RID: 12271 RVA: 0x000D47F8 File Offset: 0x000D29F8
		public void PostOnWall(FacebookWallPost post, FacebookWallPostDelegate cbk = null)
		{
			this.AskForPermission("publish_actions", delegate(List<string> perms, Error err)
			{
				this.DoPostOnWall(post, err, cbk);
			});
		}

		// Token: 0x06002FF0 RID: 12272
		public abstract void GetLoginFriendsInfo(string path, ErrorDelegate cbk);

		// Token: 0x06002FF1 RID: 12273
		public abstract void PostOnWallWithDialog(FacebookWallPost pub, FacebookWallPostDelegate cbk = null);

		// Token: 0x06002FF2 RID: 12274
		public abstract void QueryGraph(FacebookGraphQuery req, FacebookGraphQueryDelegate cbk);

		// Token: 0x06002FF3 RID: 12275
		public abstract void Login(ErrorDelegate cbk, bool withUi = true);

		// Token: 0x06002FF4 RID: 12276
		public abstract void Logout(ErrorDelegate cbk);

		// Token: 0x06002FF5 RID: 12277
		public abstract void LoadPhoto(string userId, FacebookPhotoDelegate cbk);

		// Token: 0x06002FF6 RID: 12278 RVA: 0x000D4838 File Offset: 0x000D2A38
		public void AskForPermission(string permission, FacebookPermissionsDelegate cbk = null)
		{
			this.AskForPermissions(new List<string>
			{
				permission
			}, cbk);
		}

		// Token: 0x06002FF7 RID: 12279
		public abstract void AskForPermissions(List<string> permissions, FacebookPermissionsDelegate cbk = null);

		// Token: 0x06002FF8 RID: 12280 RVA: 0x000D485C File Offset: 0x000D2A5C
		public virtual bool CancelPending()
		{
			return false;
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06002FF9 RID: 12281
		public abstract bool IsConnected { get; }

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06002FFA RID: 12282
		public abstract bool IsConnecting { get; }

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06002FFB RID: 12283
		public abstract bool HasError { get; }

		// Token: 0x170007BD RID: 1981
		// (set) Token: 0x06002FFC RID: 12284
		public abstract string AppId { set; }

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06002FFD RID: 12285
		public abstract FacebookUser User { get; }

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06002FFE RID: 12286
		public abstract List<FacebookUser> Friends { get; }

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06002FFF RID: 12287
		public abstract List<string> LoginPermissions { get; }

		// Token: 0x040021D8 RID: 8664
		public static readonly int ErrorLoginNeedsUI = 100;

		// Token: 0x040021D9 RID: 8665
		public static readonly int ErrorDialogCancelled = 101;

		// Token: 0x040021DA RID: 8666
		public static readonly int ErrorDialogButtonCancelled = 4201;

		// Token: 0x040021DB RID: 8667
		public uint UserPhotoSize = 100U;
	}
}
