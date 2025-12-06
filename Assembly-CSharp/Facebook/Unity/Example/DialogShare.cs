using System;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x02000065 RID: 101
	internal class DialogShare : MenuBase
	{
		// Token: 0x06000474 RID: 1140 RVA: 0x0001B718 File Offset: 0x00019918
		protected override bool ShowDialogModeSelector()
		{
			return true;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0001B71C File Offset: 0x0001991C
		protected override void GetGui()
		{
			bool enabled = GUI.enabled;
			if (base.Button("Share - Link"))
			{
				FacebookDelegate<IShareResult> callback = new FacebookDelegate<IShareResult>(base.HandleResult);
				FB.ShareLink(new Uri("https://developers.facebook.com/"), string.Empty, string.Empty, null, callback);
			}
			if (base.Button("Share - Link Photo"))
			{
				FB.ShareLink(new Uri("https://developers.facebook.com/"), "Link Share", "Look I'm sharing a link", new Uri("http://i.imgur.com/j4M7vCO.jpg"), new FacebookDelegate<IShareResult>(base.HandleResult));
			}
			base.LabelAndTextField("Link", ref this.shareLink);
			base.LabelAndTextField("Title", ref this.shareTitle);
			base.LabelAndTextField("Description", ref this.shareDescription);
			base.LabelAndTextField("Image", ref this.shareImage);
			if (base.Button("Share - Custom"))
			{
				FB.ShareLink(new Uri(this.shareLink), this.shareTitle, this.shareDescription, new Uri(this.shareImage), new FacebookDelegate<IShareResult>(base.HandleResult));
			}
			GUI.enabled = (enabled && (!Constants.IsEditor || (Constants.IsEditor && FB.IsLoggedIn)));
			if (base.Button("Feed Share - No To"))
			{
				FB.FeedShare(string.Empty, new Uri("https://developers.facebook.com/"), "Test Title", "Test caption", "Test Description", new Uri("http://i.imgur.com/zkYlB.jpg"), string.Empty, new FacebookDelegate<IShareResult>(base.HandleResult));
			}
			base.LabelAndTextField("To", ref this.feedTo);
			base.LabelAndTextField("Link", ref this.feedLink);
			base.LabelAndTextField("Title", ref this.feedTitle);
			base.LabelAndTextField("Caption", ref this.feedCaption);
			base.LabelAndTextField("Description", ref this.feedDescription);
			base.LabelAndTextField("Image", ref this.feedImage);
			base.LabelAndTextField("Media Source", ref this.feedMediaSource);
			if (base.Button("Feed Share - Custom"))
			{
				FB.FeedShare(this.feedTo, (!string.IsNullOrEmpty(this.feedLink)) ? new Uri(this.feedLink) : null, this.feedTitle, this.feedCaption, this.feedDescription, (!string.IsNullOrEmpty(this.feedImage)) ? new Uri(this.feedImage) : null, this.feedMediaSource, new FacebookDelegate<IShareResult>(base.HandleResult));
			}
			GUI.enabled = enabled;
		}

		// Token: 0x04000561 RID: 1377
		private string shareLink = "https://developers.facebook.com/";

		// Token: 0x04000562 RID: 1378
		private string shareTitle = "Link Title";

		// Token: 0x04000563 RID: 1379
		private string shareDescription = "Link Description";

		// Token: 0x04000564 RID: 1380
		private string shareImage = "http://i.imgur.com/j4M7vCO.jpg";

		// Token: 0x04000565 RID: 1381
		private string feedTo = string.Empty;

		// Token: 0x04000566 RID: 1382
		private string feedLink = "https://developers.facebook.com/";

		// Token: 0x04000567 RID: 1383
		private string feedTitle = "Test Title";

		// Token: 0x04000568 RID: 1384
		private string feedCaption = "Test Caption";

		// Token: 0x04000569 RID: 1385
		private string feedDescription = "Test Description";

		// Token: 0x0400056A RID: 1386
		private string feedImage = "http://i.imgur.com/zkYlB.jpg";

		// Token: 0x0400056B RID: 1387
		private string feedMediaSource = string.Empty;
	}
}
