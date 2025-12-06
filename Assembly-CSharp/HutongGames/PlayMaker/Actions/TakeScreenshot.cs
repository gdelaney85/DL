using System;
using System.IO;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000846 RID: 2118
	[Tooltip("Saves a Screenshot to the users MyPictures folder. TIP: Can be useful for automated testing and debugging.")]
	[ActionCategory(ActionCategory.Application)]
	public class TakeScreenshot : FsmStateAction
	{
		// Token: 0x06003D6F RID: 15727 RVA: 0x00104E10 File Offset: 0x00103010
		public override void Reset()
		{
			this.filename = string.Empty;
			this.autoNumber = false;
		}

		// Token: 0x06003D70 RID: 15728 RVA: 0x00104E2C File Offset: 0x0010302C
		public override void OnEnter()
		{
			if (string.IsNullOrEmpty(this.filename.Value))
			{
				return;
			}
			string text = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures) + "/";
			string path = text + this.filename.Value + ".png";
			if (this.autoNumber)
			{
				while (File.Exists(path))
				{
					this.screenshotCount++;
					path = string.Concat(new object[]
					{
						text,
						this.filename.Value,
						this.screenshotCount,
						".png"
					});
				}
			}
			Application.CaptureScreenshot(path);
			base.Finish();
		}

		// Token: 0x04002F14 RID: 12052
		[RequiredField]
		public FsmString filename;

		// Token: 0x04002F15 RID: 12053
		public bool autoNumber;

		// Token: 0x04002F16 RID: 12054
		private int screenshotCount;
	}
}
