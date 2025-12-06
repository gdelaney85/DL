using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000671 RID: 1649
	[Tooltip("Plays a full-screen movie on a handheld device. Please consult the Unity docs for Handheld.PlayFullScreenMovie for proper usage.")]
	[ActionCategory(ActionCategory.Device)]
	public class DevicePlayFullScreenMovie : FsmStateAction
	{
		// Token: 0x06003592 RID: 13714 RVA: 0x000E94B0 File Offset: 0x000E76B0
		public override void Reset()
		{
			this.moviePath = string.Empty;
			this.fadeColor = Color.black;
			this.movieControlMode = FullScreenMovieControlMode.Full;
			this.movieScalingMode = FullScreenMovieScalingMode.AspectFit;
		}

		// Token: 0x06003593 RID: 13715 RVA: 0x000E94EC File Offset: 0x000E76EC
		public override void OnEnter()
		{
			Handheld.PlayFullScreenMovie(this.moviePath.Value, this.fadeColor.Value, this.movieControlMode, this.movieScalingMode);
		}

		// Token: 0x0400268E RID: 9870
		[RequiredField]
		[Tooltip("Note that player will stream movie directly from the iPhone disc, therefore you have to provide movie as a separate files and not as an usual asset.\nYou will have to create a folder named StreamingAssets inside your Unity project (inside your Assets folder). Store your movies inside that folder. Unity will automatically copy contents of that folder into the iPhone application bundle.")]
		public FsmString moviePath;

		// Token: 0x0400268F RID: 9871
		[RequiredField]
		[Tooltip("This action will initiate a transition that fades the screen from your current content to the designated background color of the player. When playback finishes, the player uses another fade effect to transition back to your content.")]
		public FsmColor fadeColor;

		// Token: 0x04002690 RID: 9872
		[Tooltip("Options for displaying movie playback controls. See Unity docs.")]
		public FullScreenMovieControlMode movieControlMode;

		// Token: 0x04002691 RID: 9873
		[Tooltip("Scaling modes for displaying movies.. See Unity docs.")]
		public FullScreenMovieScalingMode movieScalingMode;
	}
}
