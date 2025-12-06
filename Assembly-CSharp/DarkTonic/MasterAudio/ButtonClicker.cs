using System;
using System.Collections.Generic;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x0200020D RID: 525
	[AddComponentMenu("Dark Tonic/Master Audio/Button Clicker")]
	public class ButtonClicker : MonoBehaviour
	{
		// Token: 0x060010DB RID: 4315 RVA: 0x00034CD0 File Offset: 0x00032ED0
		private void Awake()
		{
			this._trans = base.transform;
			this._originalSize = this._trans.localScale;
			this._smallerSize = this._originalSize * 0.9f;
			this._largerSize = this._originalSize * 1.1f;
			Transform parent = this._trans.parent;
			if (this.resizeOnClick && this.resizeClickAllSiblings && parent != null)
			{
				for (int i = 0; i < parent.transform.childCount; i++)
				{
					Transform child = parent.transform.GetChild(i);
					this._siblingClickScaleByTransform.Add(child, child.localScale);
				}
			}
			if (!this.resizeOnHover || !this.resizeHoverAllSiblings || parent == null)
			{
				return;
			}
			for (int j = 0; j < parent.transform.childCount; j++)
			{
				Transform child2 = parent.transform.GetChild(j);
				this._siblingHoverScaleByTransform.Add(child2, child2.localScale);
			}
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x00034DF0 File Offset: 0x00032FF0
		private void OnPress(bool isDown)
		{
			if (isDown)
			{
				if (!base.enabled)
				{
					return;
				}
				MasterAudio.PlaySoundAndForget(this.mouseDownSound, 1f, null, 0f, null);
				if (!this.resizeOnClick)
				{
					return;
				}
				this._trans.localScale = this._smallerSize;
				foreach (KeyValuePair<Transform, Vector3> keyValuePair in this._siblingClickScaleByTransform)
				{
					Transform key = keyValuePair.Key;
					Dictionary<Transform, Vector3>.Enumerator enumerator;
					KeyValuePair<Transform, Vector3> keyValuePair2 = enumerator.Current;
					key.localScale = keyValuePair2.Value * 0.9f;
				}
			}
			else
			{
				if (base.enabled)
				{
					MasterAudio.PlaySoundAndForget(this.mouseUpSound, 1f, null, 0f, null);
				}
				if (!this.resizeOnClick)
				{
					return;
				}
				this._trans.localScale = this._originalSize;
				foreach (KeyValuePair<Transform, Vector3> keyValuePair3 in this._siblingClickScaleByTransform)
				{
					Transform key2 = keyValuePair3.Key;
					Dictionary<Transform, Vector3>.Enumerator enumerator2;
					KeyValuePair<Transform, Vector3> keyValuePair4 = enumerator2.Current;
					key2.localScale = keyValuePair4.Value;
				}
			}
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x00034F28 File Offset: 0x00033128
		private void OnClick()
		{
			if (base.enabled)
			{
				MasterAudio.PlaySoundAndForget(this.mouseClickSound, 1f, null, 0f, null);
			}
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x00034F60 File Offset: 0x00033160
		private void OnHover(bool isOver)
		{
			if (isOver)
			{
				if (!base.enabled)
				{
					return;
				}
				MasterAudio.PlaySoundAndForget(this.mouseOverSound, 1f, null, 0f, null);
				if (!this.resizeOnHover)
				{
					return;
				}
				this._trans.localScale = this._largerSize;
				foreach (KeyValuePair<Transform, Vector3> keyValuePair in this._siblingHoverScaleByTransform)
				{
					Transform key = keyValuePair.Key;
					Dictionary<Transform, Vector3>.Enumerator enumerator;
					KeyValuePair<Transform, Vector3> keyValuePair2 = enumerator.Current;
					key.localScale = keyValuePair2.Value * 1.1f;
				}
			}
			else
			{
				if (base.enabled)
				{
					MasterAudio.PlaySoundAndForget(this.mouseOutSound, 1f, null, 0f, null);
				}
				if (!this.resizeOnHover)
				{
					return;
				}
				this._trans.localScale = this._originalSize;
				foreach (KeyValuePair<Transform, Vector3> keyValuePair3 in this._siblingHoverScaleByTransform)
				{
					Transform key2 = keyValuePair3.Key;
					Dictionary<Transform, Vector3>.Enumerator enumerator2;
					KeyValuePair<Transform, Vector3> keyValuePair4 = enumerator2.Current;
					key2.localScale = keyValuePair4.Value;
				}
			}
		}

		// Token: 0x040009CB RID: 2507
		public const float SmallSizeMultiplier = 0.9f;

		// Token: 0x040009CC RID: 2508
		public const float LargeSizeMultiplier = 1.1f;

		// Token: 0x040009CD RID: 2509
		public bool resizeOnClick = true;

		// Token: 0x040009CE RID: 2510
		public bool resizeClickAllSiblings;

		// Token: 0x040009CF RID: 2511
		public bool resizeOnHover;

		// Token: 0x040009D0 RID: 2512
		public bool resizeHoverAllSiblings;

		// Token: 0x040009D1 RID: 2513
		public string mouseDownSound = string.Empty;

		// Token: 0x040009D2 RID: 2514
		public string mouseUpSound = string.Empty;

		// Token: 0x040009D3 RID: 2515
		public string mouseClickSound = string.Empty;

		// Token: 0x040009D4 RID: 2516
		public string mouseOverSound = string.Empty;

		// Token: 0x040009D5 RID: 2517
		public string mouseOutSound = string.Empty;

		// Token: 0x040009D6 RID: 2518
		private Vector3 _originalSize;

		// Token: 0x040009D7 RID: 2519
		private Vector3 _smallerSize;

		// Token: 0x040009D8 RID: 2520
		private Vector3 _largerSize;

		// Token: 0x040009D9 RID: 2521
		private Transform _trans;

		// Token: 0x040009DA RID: 2522
		private readonly Dictionary<Transform, Vector3> _siblingClickScaleByTransform = new Dictionary<Transform, Vector3>();

		// Token: 0x040009DB RID: 2523
		private readonly Dictionary<Transform, Vector3> _siblingHoverScaleByTransform = new Dictionary<Transform, Vector3>();
	}
}
