using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200067E RID: 1662
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Enables/Disables the PlayMakerGUI component in the scene. Note, you need a PlayMakerGUI component in the scene to see OnGUI actions. However, OnGUI can be very expensive on mobile devices. This action lets you turn OnGUI on/off (e.g., turn it on for a menu, and off during gameplay).")]
	public class EnableGUI : FsmStateAction
	{
		// Token: 0x060035C1 RID: 13761 RVA: 0x000E9EDC File Offset: 0x000E80DC
		public override void Reset()
		{
			this.enableGUI = true;
		}

		// Token: 0x060035C2 RID: 13762 RVA: 0x000E9EEC File Offset: 0x000E80EC
		public override void OnEnter()
		{
			PlayMakerGUI.Instance.enabled = this.enableGUI.Value;
			base.Finish();
		}

		// Token: 0x040026BD RID: 9917
		[Tooltip("Set to True to enable, False to disable.")]
		public FsmBool enableGUI;
	}
}
