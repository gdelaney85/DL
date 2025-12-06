using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200064B RID: 1611
	public abstract class ComponentAction<T> : FsmStateAction where T : Component
	{
		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x060034FA RID: 13562 RVA: 0x000E78FC File Offset: 0x000E5AFC
		protected Rigidbody rigidbody
		{
			get
			{
				return this.component as Rigidbody;
			}
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x060034FB RID: 13563 RVA: 0x000E7910 File Offset: 0x000E5B10
		protected Rigidbody2D rigidbody2d
		{
			get
			{
				return this.component as Rigidbody2D;
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060034FC RID: 13564 RVA: 0x000E7924 File Offset: 0x000E5B24
		protected Renderer renderer
		{
			get
			{
				return this.component as Renderer;
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x060034FD RID: 13565 RVA: 0x000E7938 File Offset: 0x000E5B38
		protected Animation animation
		{
			get
			{
				return this.component as Animation;
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x060034FE RID: 13566 RVA: 0x000E794C File Offset: 0x000E5B4C
		protected AudioSource audio
		{
			get
			{
				return this.component as AudioSource;
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x060034FF RID: 13567 RVA: 0x000E7960 File Offset: 0x000E5B60
		protected Camera camera
		{
			get
			{
				return this.component as Camera;
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06003500 RID: 13568 RVA: 0x000E7974 File Offset: 0x000E5B74
		protected GUIText guiText
		{
			get
			{
				return this.component as GUIText;
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06003501 RID: 13569 RVA: 0x000E7988 File Offset: 0x000E5B88
		protected GUITexture guiTexture
		{
			get
			{
				return this.component as GUITexture;
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06003502 RID: 13570 RVA: 0x000E799C File Offset: 0x000E5B9C
		protected Light light
		{
			get
			{
				return this.component as Light;
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06003503 RID: 13571 RVA: 0x000E79B0 File Offset: 0x000E5BB0
		protected NetworkView networkView
		{
			get
			{
				return this.component as NetworkView;
			}
		}

		// Token: 0x06003504 RID: 13572 RVA: 0x000E79C4 File Offset: 0x000E5BC4
		protected bool UpdateCache(GameObject go)
		{
			if (go == null)
			{
				return false;
			}
			if (this.component == null || this.cachedGameObject != go)
			{
				this.component = go.GetComponent<T>();
				this.cachedGameObject = go;
				if (this.component == null)
				{
					this.LogWarning("Missing component: " + typeof(T).FullName + " on: " + go.name);
				}
			}
			return this.component != null;
		}

		// Token: 0x04002601 RID: 9729
		private GameObject cachedGameObject;

		// Token: 0x04002602 RID: 9730
		private T component;
	}
}
