using System;
using SocialPoint.Attributes;
using SocialPoint.Utils;

namespace SocialPoint.Social
{
	// Token: 0x0200058E RID: 1422
	public static class SocialEventTracker
	{
		// Token: 0x06003123 RID: 12579 RVA: 0x000D7158 File Offset: 0x000D5358
		public static string CreateLoginSessionUID()
		{
			return RandomUtils.GetUuid("N");
		}

		// Token: 0x06003124 RID: 12580 RVA: 0x000D7164 File Offset: 0x000D5364
		public static void TrackLoginStartEvent(string uid, string platform, TrackEventDelegate del)
		{
			if (del != null)
			{
				AttrDic attrDic = new AttrDic(null);
				attrDic.SetValue("uid", uid);
				attrDic.SetValue("platform", platform);
				AttrDic attrDic2 = new AttrDic(null);
				attrDic2.Set("link", attrDic);
				del("link.start_linking", attrDic2, null);
			}
		}

		// Token: 0x06003125 RID: 12581 RVA: 0x000D71BC File Offset: 0x000D53BC
		public static void TrackLoginEndEvent(string uid, string result, string platform, TrackEventDelegate del)
		{
			if (del != null)
			{
				AttrDic attrDic = new AttrDic(null);
				attrDic.SetValue("uid", uid);
				attrDic.SetValue("result", result);
				attrDic.SetValue("platform", platform);
				AttrDic attrDic2 = new AttrDic(null);
				attrDic2.Set("link", attrDic);
				del("link.finish_linking", attrDic2, null);
			}
		}

		// Token: 0x04002264 RID: 8804
		public const string LoginStartEventName = "link.start_linking";

		// Token: 0x04002265 RID: 8805
		public const string LoginEndEventName = "link.finish_linking";

		// Token: 0x04002266 RID: 8806
		public const string AttrKeyLink = "link";

		// Token: 0x04002267 RID: 8807
		public const string AttrKeyUID = "uid";

		// Token: 0x04002268 RID: 8808
		public const string AttrKeyPlatform = "platform";

		// Token: 0x04002269 RID: 8809
		public const string AttrKeyResult = "result";

		// Token: 0x0400226A RID: 8810
		public const string PlatformFBLink = "fb";

		// Token: 0x0400226B RID: 8811
		public const string PlatformGCLink = "gc";

		// Token: 0x0400226C RID: 8812
		public const string PlatformGPLink = "gp";
	}
}
