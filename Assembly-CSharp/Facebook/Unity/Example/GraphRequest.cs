using System;
using System.Collections;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x02000067 RID: 103
	internal class GraphRequest : MenuBase
	{
		// Token: 0x06000480 RID: 1152 RVA: 0x0001BD00 File Offset: 0x00019F00
		protected override void GetGui()
		{
			bool enabled = GUI.enabled;
			GUI.enabled = (enabled && FB.IsLoggedIn);
			if (base.Button("Basic Request - Me"))
			{
				FB.API("/me", HttpMethod.GET, new FacebookDelegate<IGraphResult>(base.HandleResult), null);
			}
			if (base.Button("Retrieve Profile Photo"))
			{
				FB.API("/me/picture", HttpMethod.GET, new FacebookDelegate<IGraphResult>(this.ProfilePhotoCallback), null);
			}
			if (base.Button("Take and Upload screenshot"))
			{
				base.StartCoroutine(this.TakeScreenshot());
			}
			base.LabelAndTextField("Request", ref this.apiQuery);
			if (base.Button("Custom Request"))
			{
				FB.API(this.apiQuery, HttpMethod.GET, new FacebookDelegate<IGraphResult>(base.HandleResult), null);
			}
			if (this.profilePic != null)
			{
				GUILayout.Box(this.profilePic, new GUILayoutOption[0]);
			}
			GUI.enabled = enabled;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0001BDF8 File Offset: 0x00019FF8
		private void ProfilePhotoCallback(IGraphResult result)
		{
			if (string.IsNullOrEmpty(result.Error) && result.Texture != null)
			{
				this.profilePic = result.Texture;
			}
			base.HandleResult(result);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0001BE3C File Offset: 0x0001A03C
		private IEnumerator TakeScreenshot()
		{
			yield return new WaitForEndOfFrame();
			int width = Screen.width;
			int height = Screen.height;
			Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
			tex.ReadPixels(new Rect(0f, 0f, (float)width, (float)height), 0, 0);
			tex.Apply();
			byte[] screenshot = tex.EncodeToPNG();
			WWWForm wwwForm = new WWWForm();
			wwwForm.AddBinaryData("image", screenshot, "InteractiveConsole.png");
			wwwForm.AddField("message", "herp derp.  I did a thing!  Did I do this right?");
			FB.API("me/photos", HttpMethod.POST, new FacebookDelegate<IGraphResult>(base.HandleResult), wwwForm);
			yield break;
		}

		// Token: 0x04000570 RID: 1392
		private string apiQuery = string.Empty;

		// Token: 0x04000571 RID: 1393
		private Texture2D profilePic;
	}
}
