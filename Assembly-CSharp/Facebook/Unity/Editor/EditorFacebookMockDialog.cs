using System;
using System.Collections.Generic;
using Facebook.MiniJSON;
using UnityEngine;

namespace Facebook.Unity.Editor
{
	// Token: 0x020000A2 RID: 162
	internal abstract class EditorFacebookMockDialog : MonoBehaviour
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0001F914 File Offset: 0x0001DB14
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x0001F91C File Offset: 0x0001DB1C
		public EditorFacebookMockDialog.OnComplete Callback { protected get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x0001F928 File Offset: 0x0001DB28
		// (set) Token: 0x06000685 RID: 1669 RVA: 0x0001F930 File Offset: 0x0001DB30
		public string CallbackID { protected get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000686 RID: 1670
		protected abstract string DialogTitle { get; }

		// Token: 0x06000687 RID: 1671 RVA: 0x0001F93C File Offset: 0x0001DB3C
		public void Start()
		{
			this.modalRect = new Rect(10f, 10f, (float)(Screen.width - 20), (float)(Screen.height - 20));
			Texture2D texture2D = new Texture2D(1, 1);
			texture2D.SetPixel(0, 0, new Color(0.2f, 0.2f, 0.2f, 1f));
			texture2D.Apply();
			this.modalStyle = new GUIStyle();
			this.modalStyle.normal.background = texture2D;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0001F9BC File Offset: 0x0001DBBC
		public void OnGUI()
		{
			GUI.ModalWindow(this.GetHashCode(), this.modalRect, new GUI.WindowFunction(this.OnGUIDialog), this.DialogTitle, this.modalStyle);
		}

		// Token: 0x06000689 RID: 1673
		protected abstract void DoGui();

		// Token: 0x0600068A RID: 1674
		protected abstract void SendSuccessResult();

		// Token: 0x0600068B RID: 1675 RVA: 0x0001F9F4 File Offset: 0x0001DBF4
		protected virtual void SendCancelResult()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["cancelled"] = true;
			if (!string.IsNullOrEmpty(this.CallbackID))
			{
				dictionary["callback_id"] = this.CallbackID;
			}
			this.Callback(Json.Serialize(dictionary));
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0001FA4C File Offset: 0x0001DC4C
		protected virtual void SendErrorResult(string errorMessage)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["error"] = errorMessage;
			if (!string.IsNullOrEmpty(this.CallbackID))
			{
				dictionary["callback_id"] = this.CallbackID;
			}
			this.Callback(Json.Serialize(dictionary));
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0001FAA0 File Offset: 0x0001DCA0
		private void OnGUIDialog(int windowId)
		{
			GUILayout.Space(10f);
			GUILayout.BeginVertical(new GUILayoutOption[0]);
			GUILayout.Label("Warning! Mock dialog responses will NOT match production dialogs", new GUILayoutOption[0]);
			GUILayout.Label("Test your app on one of the supported platforms", new GUILayoutOption[0]);
			this.DoGui();
			GUILayout.EndVertical();
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUILayout.FlexibleSpace();
			GUIContent content = new GUIContent("Send Success");
			Rect rect = GUILayoutUtility.GetRect(content, GUI.skin.button);
			if (GUI.Button(rect, content))
			{
				this.SendSuccessResult();
				UnityEngine.Object.Destroy(this);
			}
			GUIContent content2 = new GUIContent("Send Cancel");
			Rect rect2 = GUILayoutUtility.GetRect(content2, GUI.skin.button);
			if (GUI.Button(rect2, content2, GUI.skin.button))
			{
				this.SendCancelResult();
				UnityEngine.Object.Destroy(this);
			}
			GUIContent content3 = new GUIContent("Send Error");
			Rect rect3 = GUILayoutUtility.GetRect(content2, GUI.skin.button);
			if (GUI.Button(rect3, content3, GUI.skin.button))
			{
				this.SendErrorResult("Error: Error button pressed");
				UnityEngine.Object.Destroy(this);
			}
			GUILayout.EndHorizontal();
		}

		// Token: 0x04000603 RID: 1539
		private Rect modalRect;

		// Token: 0x04000604 RID: 1540
		private GUIStyle modalStyle;

		// Token: 0x02000DDA RID: 3546
		// (Invoke) Token: 0x06006D26 RID: 27942
		public delegate void OnComplete(string result);
	}
}
