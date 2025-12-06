using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006A2 RID: 1698
	[Tooltip("GUILayout base action - don't use!")]
	public abstract class GUILayoutAction : FsmStateAction
	{
		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06003655 RID: 13909 RVA: 0x000EBD04 File Offset: 0x000E9F04
		public GUILayoutOption[] LayoutOptions
		{
			get
			{
				if (this.options == null)
				{
					this.options = new GUILayoutOption[this.layoutOptions.Length];
					for (int i = 0; i < this.layoutOptions.Length; i++)
					{
						this.options[i] = this.layoutOptions[i].GetGUILayoutOption();
					}
				}
				return this.options;
			}
		}

		// Token: 0x06003656 RID: 13910 RVA: 0x000EBD64 File Offset: 0x000E9F64
		public override void Reset()
		{
			this.layoutOptions = new LayoutOption[0];
		}

		// Token: 0x04002762 RID: 10082
		public LayoutOption[] layoutOptions;

		// Token: 0x04002763 RID: 10083
		private GUILayoutOption[] options;
	}
}
