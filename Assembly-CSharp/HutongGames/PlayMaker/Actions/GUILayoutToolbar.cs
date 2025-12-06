using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006BF RID: 1727
	[Tooltip("GUILayout Toolbar. NOTE: Arrays must be the same length as NumButtons or empty.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutToolbar : GUILayoutAction
	{
		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x060036AC RID: 13996 RVA: 0x000ED200 File Offset: 0x000EB400
		public GUIContent[] Contents
		{
			get
			{
				if (this.contents == null)
				{
					this.SetButtonsContent();
				}
				return this.contents;
			}
		}

		// Token: 0x060036AD RID: 13997 RVA: 0x000ED21C File Offset: 0x000EB41C
		private void SetButtonsContent()
		{
			if (this.contents == null)
			{
				this.contents = new GUIContent[this.numButtons.Value];
			}
			for (int i = 0; i < this.numButtons.Value; i++)
			{
				this.contents[i] = new GUIContent();
			}
			for (int j = 0; j < this.imagesArray.Length; j++)
			{
				this.contents[j].image = this.imagesArray[j].Value;
			}
			for (int k = 0; k < this.textsArray.Length; k++)
			{
				this.contents[k].text = this.textsArray[k].Value;
			}
			for (int l = 0; l < this.tooltipsArray.Length; l++)
			{
				this.contents[l].tooltip = this.tooltipsArray[l].Value;
			}
		}

		// Token: 0x060036AE RID: 13998 RVA: 0x000ED30C File Offset: 0x000EB50C
		public override void Reset()
		{
			base.Reset();
			this.numButtons = 0;
			this.selectedButton = null;
			this.buttonEventsArray = new FsmEvent[0];
			this.imagesArray = new FsmTexture[0];
			this.tooltipsArray = new FsmString[0];
			this.style = "Button";
			this.everyFrame = false;
		}

		// Token: 0x060036AF RID: 13999 RVA: 0x000ED370 File Offset: 0x000EB570
		public override void OnEnter()
		{
			string text = this.ErrorCheck();
			if (!string.IsNullOrEmpty(text))
			{
				this.LogError(text);
				base.Finish();
			}
		}

		// Token: 0x060036B0 RID: 14000 RVA: 0x000ED39C File Offset: 0x000EB59C
		public override void OnGUI()
		{
			if (this.everyFrame)
			{
				this.SetButtonsContent();
			}
			bool changed = GUI.changed;
			GUI.changed = false;
			this.selectedButton.Value = GUILayout.Toolbar(this.selectedButton.Value, this.Contents, this.style.Value, base.LayoutOptions);
			if (GUI.changed)
			{
				if (this.selectedButton.Value < this.buttonEventsArray.Length)
				{
					base.Fsm.Event(this.buttonEventsArray[this.selectedButton.Value]);
					GUIUtility.ExitGUI();
				}
			}
			else
			{
				GUI.changed = changed;
			}
		}

		// Token: 0x060036B1 RID: 14001 RVA: 0x000ED44C File Offset: 0x000EB64C
		public override string ErrorCheck()
		{
			string text = string.Empty;
			if (this.imagesArray.Length > 0 && this.imagesArray.Length != this.numButtons.Value)
			{
				text += "Images array doesn't match NumButtons.\n";
			}
			if (this.textsArray.Length > 0 && this.textsArray.Length != this.numButtons.Value)
			{
				text += "Texts array doesn't match NumButtons.\n";
			}
			if (this.tooltipsArray.Length > 0 && this.tooltipsArray.Length != this.numButtons.Value)
			{
				text += "Tooltips array doesn't match NumButtons.\n";
			}
			return text;
		}

		// Token: 0x040027C4 RID: 10180
		[Tooltip("The number of buttons in the toolbar")]
		public FsmInt numButtons;

		// Token: 0x040027C5 RID: 10181
		[Tooltip("Store the index of the selected button in an Integer Variable")]
		[UIHint(UIHint.Variable)]
		public FsmInt selectedButton;

		// Token: 0x040027C6 RID: 10182
		[Tooltip("Event to send when each button is pressed.")]
		public FsmEvent[] buttonEventsArray;

		// Token: 0x040027C7 RID: 10183
		[Tooltip("Image to use on each button.")]
		public FsmTexture[] imagesArray;

		// Token: 0x040027C8 RID: 10184
		[Tooltip("Text to use on each button.")]
		public FsmString[] textsArray;

		// Token: 0x040027C9 RID: 10185
		[Tooltip("Tooltip to use for each button.")]
		public FsmString[] tooltipsArray;

		// Token: 0x040027CA RID: 10186
		[Tooltip("A named GUIStyle to use for the toolbar buttons. Default is Button.")]
		public FsmString style;

		// Token: 0x040027CB RID: 10187
		[Tooltip("Update the content of the buttons every frame. Useful if the buttons are using variables that change.")]
		public bool everyFrame;

		// Token: 0x040027CC RID: 10188
		private GUIContent[] contents;
	}
}
