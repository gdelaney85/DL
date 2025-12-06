using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x0200005D RID: 93
	internal class ConsoleBase : MonoBehaviour
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x0001A7AC File Offset: 0x000189AC
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x0001A7B4 File Offset: 0x000189B4
		protected static Stack<string> MenuStack
		{
			get
			{
				return ConsoleBase.menuStack;
			}
			set
			{
				ConsoleBase.menuStack = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x0001A7BC File Offset: 0x000189BC
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x0001A7C4 File Offset: 0x000189C4
		protected string Status
		{
			get
			{
				return this.status;
			}
			set
			{
				this.status = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x0001A7D0 File Offset: 0x000189D0
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x0001A7D8 File Offset: 0x000189D8
		protected Texture2D LastResponseTexture { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x0001A7E4 File Offset: 0x000189E4
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x0001A7EC File Offset: 0x000189EC
		protected string LastResponse
		{
			get
			{
				return this.lastResponse;
			}
			set
			{
				this.lastResponse = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0001A7F8 File Offset: 0x000189F8
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x0001A800 File Offset: 0x00018A00
		protected Vector2 ScrollPosition
		{
			get
			{
				return this.scrollPosition;
			}
			set
			{
				this.scrollPosition = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0001A80C File Offset: 0x00018A0C
		protected float ScaleFactor
		{
			get
			{
				if (this.scaleFactor == null)
				{
					this.scaleFactor = new float?(Screen.dpi / 160f);
				}
				return this.scaleFactor.Value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0001A840 File Offset: 0x00018A40
		protected int FontSize
		{
			get
			{
				return (int)Math.Round((double)(this.ScaleFactor * 16f));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x0001A858 File Offset: 0x00018A58
		protected GUIStyle TextStyle
		{
			get
			{
				if (this.textStyle == null)
				{
					this.textStyle = new GUIStyle(GUI.skin.textArea);
					this.textStyle.alignment = TextAnchor.UpperLeft;
					this.textStyle.wordWrap = true;
					this.textStyle.padding = new RectOffset(10, 10, 10, 10);
					this.textStyle.stretchHeight = true;
					this.textStyle.stretchWidth = false;
					this.textStyle.fontSize = this.FontSize;
				}
				return this.textStyle;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0001A8E4 File Offset: 0x00018AE4
		protected GUIStyle ButtonStyle
		{
			get
			{
				if (this.buttonStyle == null)
				{
					this.buttonStyle = new GUIStyle(GUI.skin.button);
					this.buttonStyle.fontSize = this.FontSize;
				}
				return this.buttonStyle;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x0001A928 File Offset: 0x00018B28
		protected GUIStyle TextInputStyle
		{
			get
			{
				if (this.textInputStyle == null)
				{
					this.textInputStyle = new GUIStyle(GUI.skin.textField);
					this.textInputStyle.fontSize = this.FontSize;
				}
				return this.textInputStyle;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0001A96C File Offset: 0x00018B6C
		protected GUIStyle LabelStyle
		{
			get
			{
				if (this.labelStyle == null)
				{
					this.labelStyle = new GUIStyle(GUI.skin.label);
					this.labelStyle.fontSize = this.FontSize;
				}
				return this.labelStyle;
			}
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0001A9B0 File Offset: 0x00018BB0
		protected virtual void Awake()
		{
			Application.targetFrameRate = 60;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0001A9BC File Offset: 0x00018BBC
		protected bool Button(string label)
		{
			return GUILayout.Button(label, this.ButtonStyle, new GUILayoutOption[]
			{
				GUILayout.MinHeight((float)ConsoleBase.ButtonHeight * this.ScaleFactor),
				GUILayout.MaxWidth((float)ConsoleBase.MainWindowWidth)
			});
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0001AA00 File Offset: 0x00018C00
		protected void LabelAndTextField(string label, ref string text)
		{
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUILayout.Label(label, this.LabelStyle, new GUILayoutOption[]
			{
				GUILayout.MaxWidth(200f * this.ScaleFactor)
			});
			text = GUILayout.TextField(text, this.TextInputStyle, new GUILayoutOption[]
			{
				GUILayout.MaxWidth((float)(ConsoleBase.MainWindowWidth - 150))
			});
			GUILayout.EndHorizontal();
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0001AA6C File Offset: 0x00018C6C
		protected bool IsHorizontalLayout()
		{
			return Screen.orientation == ScreenOrientation.LandscapeLeft;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0001AA78 File Offset: 0x00018C78
		protected void SwitchMenu(Type menuClass)
		{
			ConsoleBase.menuStack.Push(base.GetType().Name);
			Application.LoadLevel(menuClass.Name);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0001AAA8 File Offset: 0x00018CA8
		protected void GoBack()
		{
			if (ConsoleBase.menuStack.Any<string>())
			{
				Application.LoadLevel(ConsoleBase.menuStack.Pop());
			}
		}

		// Token: 0x04000545 RID: 1349
		private const int DpiScalingFactor = 160;

		// Token: 0x04000546 RID: 1350
		protected static int ButtonHeight = (!Constants.IsMobile) ? 24 : 60;

		// Token: 0x04000547 RID: 1351
		protected static int MainWindowWidth = (!Constants.IsMobile) ? 700 : (Screen.width - 30);

		// Token: 0x04000548 RID: 1352
		protected static int MainWindowFullWidth = (!Constants.IsMobile) ? 760 : Screen.width;

		// Token: 0x04000549 RID: 1353
		protected static int MarginFix = (!Constants.IsMobile) ? 48 : 0;

		// Token: 0x0400054A RID: 1354
		private static Stack<string> menuStack = new Stack<string>();

		// Token: 0x0400054B RID: 1355
		private string status = "Ready";

		// Token: 0x0400054C RID: 1356
		private string lastResponse = string.Empty;

		// Token: 0x0400054D RID: 1357
		private Vector2 scrollPosition = Vector2.zero;

		// Token: 0x0400054E RID: 1358
		private float? scaleFactor;

		// Token: 0x0400054F RID: 1359
		private GUIStyle textStyle;

		// Token: 0x04000550 RID: 1360
		private GUIStyle buttonStyle;

		// Token: 0x04000551 RID: 1361
		private GUIStyle textInputStyle;

		// Token: 0x04000552 RID: 1362
		private GUIStyle labelStyle;
	}
}
