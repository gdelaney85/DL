using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002CC RID: 716
[AddComponentMenu("NGUI/Interaction/Popup List")]
[ExecuteInEditMode]
public class UIPopupList : UIWidgetContainer
{
	// Token: 0x1700029E RID: 670
	// (get) Token: 0x06001689 RID: 5769 RVA: 0x00055B04 File Offset: 0x00053D04
	// (set) Token: 0x0600168A RID: 5770 RVA: 0x00055B48 File Offset: 0x00053D48
	public UnityEngine.Object ambigiousFont
	{
		get
		{
			if (this.trueTypeFont != null)
			{
				return this.trueTypeFont;
			}
			if (this.bitmapFont != null)
			{
				return this.bitmapFont;
			}
			return this.font;
		}
		set
		{
			if (value is Font)
			{
				this.trueTypeFont = (value as Font);
				this.bitmapFont = null;
				this.font = null;
			}
			else if (value is UIFont)
			{
				this.bitmapFont = (value as UIFont);
				this.trueTypeFont = null;
				this.font = null;
			}
		}
	}

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x0600168B RID: 5771 RVA: 0x00055BA4 File Offset: 0x00053DA4
	// (set) Token: 0x0600168C RID: 5772 RVA: 0x00055BAC File Offset: 0x00053DAC
	[Obsolete("Use EventDelegate.Add(popup.onChange, YourCallback) instead, and UIPopupList.current.value to determine the state")]
	public UIPopupList.LegacyEvent onSelectionChange
	{
		get
		{
			return this.mLegacyEvent;
		}
		set
		{
			this.mLegacyEvent = value;
		}
	}

	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x0600168D RID: 5773 RVA: 0x00055BB8 File Offset: 0x00053DB8
	public static bool isOpen
	{
		get
		{
			return UIPopupList.current != null && (UIPopupList.mChild != null || UIPopupList.mFadeOutComplete > Time.unscaledTime);
		}
	}

	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x0600168E RID: 5774 RVA: 0x00055BF8 File Offset: 0x00053DF8
	// (set) Token: 0x0600168F RID: 5775 RVA: 0x00055C00 File Offset: 0x00053E00
	public virtual string value
	{
		get
		{
			return this.mSelectedItem;
		}
		set
		{
			this.mSelectedItem = value;
			if (this.mSelectedItem == null)
			{
				return;
			}
			if (this.mSelectedItem != null)
			{
				this.TriggerCallbacks();
			}
		}
	}

	// Token: 0x170002A2 RID: 674
	// (get) Token: 0x06001690 RID: 5776 RVA: 0x00055C34 File Offset: 0x00053E34
	public virtual object data
	{
		get
		{
			int num = this.items.IndexOf(this.mSelectedItem);
			return (num <= -1 || num >= this.itemData.Count) ? null : this.itemData[num];
		}
	}

	// Token: 0x170002A3 RID: 675
	// (get) Token: 0x06001691 RID: 5777 RVA: 0x00055C80 File Offset: 0x00053E80
	public bool isColliderEnabled
	{
		get
		{
			Collider component = base.GetComponent<Collider>();
			if (component != null)
			{
				return component.enabled;
			}
			Collider2D component2 = base.GetComponent<Collider2D>();
			return component2 != null && component2.enabled;
		}
	}

	// Token: 0x170002A4 RID: 676
	// (get) Token: 0x06001692 RID: 5778 RVA: 0x00055CC4 File Offset: 0x00053EC4
	// (set) Token: 0x06001693 RID: 5779 RVA: 0x00055CCC File Offset: 0x00053ECC
	[Obsolete("Use 'value' instead")]
	public string selection
	{
		get
		{
			return this.value;
		}
		set
		{
			this.value = value;
		}
	}

	// Token: 0x170002A5 RID: 677
	// (get) Token: 0x06001694 RID: 5780 RVA: 0x00055CD8 File Offset: 0x00053ED8
	private bool isValid
	{
		get
		{
			return this.bitmapFont != null || this.trueTypeFont != null;
		}
	}

	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x06001695 RID: 5781 RVA: 0x00055D08 File Offset: 0x00053F08
	private int activeFontSize
	{
		get
		{
			return (!(this.trueTypeFont != null) && !(this.bitmapFont == null)) ? this.bitmapFont.defaultSize : this.fontSize;
		}
	}

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x06001696 RID: 5782 RVA: 0x00055D50 File Offset: 0x00053F50
	private float activeFontScale
	{
		get
		{
			return (!(this.trueTypeFont != null) && !(this.bitmapFont == null)) ? ((float)this.fontSize / (float)this.bitmapFont.defaultSize) : 1f;
		}
	}

	// Token: 0x06001697 RID: 5783 RVA: 0x00055DA0 File Offset: 0x00053FA0
	public virtual void Clear()
	{
		this.items.Clear();
		this.itemData.Clear();
	}

	// Token: 0x06001698 RID: 5784 RVA: 0x00055DB8 File Offset: 0x00053FB8
	public virtual void AddItem(string text)
	{
		this.items.Add(text);
		this.itemData.Add(null);
	}

	// Token: 0x06001699 RID: 5785 RVA: 0x00055DD4 File Offset: 0x00053FD4
	public virtual void AddItem(string text, object data)
	{
		this.items.Add(text);
		this.itemData.Add(data);
	}

	// Token: 0x0600169A RID: 5786 RVA: 0x00055DF0 File Offset: 0x00053FF0
	public virtual void RemoveItem(string text)
	{
		int num = this.items.IndexOf(text);
		if (num != -1)
		{
			this.items.RemoveAt(num);
			this.itemData.RemoveAt(num);
		}
	}

	// Token: 0x0600169B RID: 5787 RVA: 0x00055E2C File Offset: 0x0005402C
	public virtual void RemoveItemByData(object data)
	{
		int num = this.itemData.IndexOf(data);
		if (num != -1)
		{
			this.items.RemoveAt(num);
			this.itemData.RemoveAt(num);
		}
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x00055E68 File Offset: 0x00054068
	protected void TriggerCallbacks()
	{
		if (!this.mExecuting)
		{
			this.mExecuting = true;
			UIPopupList uipopupList = UIPopupList.current;
			UIPopupList.current = this;
			if (this.mLegacyEvent != null)
			{
				this.mLegacyEvent(this.mSelectedItem);
			}
			if (EventDelegate.IsValid(this.onChange))
			{
				EventDelegate.Execute(this.onChange);
			}
			else if (this.eventReceiver != null && !string.IsNullOrEmpty(this.functionName))
			{
				this.eventReceiver.SendMessage(this.functionName, this.mSelectedItem, SendMessageOptions.DontRequireReceiver);
			}
			UIPopupList.current = uipopupList;
			this.mExecuting = false;
		}
	}

	// Token: 0x0600169D RID: 5789 RVA: 0x00055F18 File Offset: 0x00054118
	protected virtual void OnEnable()
	{
		if (EventDelegate.IsValid(this.onChange))
		{
			this.eventReceiver = null;
			this.functionName = null;
		}
		if (this.font != null)
		{
			if (this.font.isDynamic)
			{
				this.trueTypeFont = this.font.dynamicFont;
				this.fontStyle = this.font.dynamicFontStyle;
				this.mUseDynamicFont = true;
			}
			else if (this.bitmapFont == null)
			{
				this.bitmapFont = this.font;
				this.mUseDynamicFont = false;
			}
			this.font = null;
		}
		if (this.textScale != 0f)
		{
			this.fontSize = ((!(this.bitmapFont != null)) ? 16 : Mathf.RoundToInt((float)this.bitmapFont.defaultSize * this.textScale));
			this.textScale = 0f;
		}
		if (this.trueTypeFont == null && this.bitmapFont != null && this.bitmapFont.isDynamic)
		{
			this.trueTypeFont = this.bitmapFont.dynamicFont;
			this.bitmapFont = null;
		}
	}

	// Token: 0x0600169E RID: 5790 RVA: 0x00056058 File Offset: 0x00054258
	protected virtual void OnValidate()
	{
		Font x = this.trueTypeFont;
		UIFont uifont = this.bitmapFont;
		this.bitmapFont = null;
		this.trueTypeFont = null;
		if (x != null && (uifont == null || !this.mUseDynamicFont))
		{
			this.bitmapFont = null;
			this.trueTypeFont = x;
			this.mUseDynamicFont = true;
		}
		else if (uifont != null)
		{
			if (uifont.isDynamic)
			{
				this.trueTypeFont = uifont.dynamicFont;
				this.fontStyle = uifont.dynamicFontStyle;
				this.fontSize = uifont.defaultSize;
				this.mUseDynamicFont = true;
			}
			else
			{
				this.bitmapFont = uifont;
				this.mUseDynamicFont = false;
			}
		}
		else
		{
			this.trueTypeFont = x;
			this.mUseDynamicFont = true;
		}
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x00056128 File Offset: 0x00054328
	protected virtual void Start()
	{
		if (this.textLabel != null)
		{
			EventDelegate.Add(this.onChange, new EventDelegate.Callback(this.textLabel.SetCurrentSelection));
			this.textLabel = null;
		}
		if (Application.isPlaying)
		{
			if (string.IsNullOrEmpty(this.mSelectedItem) && this.items.Count > 0)
			{
				this.mSelectedItem = this.items[0];
			}
			if (!string.IsNullOrEmpty(this.mSelectedItem))
			{
				this.TriggerCallbacks();
			}
		}
	}

	// Token: 0x060016A0 RID: 5792 RVA: 0x000561C0 File Offset: 0x000543C0
	protected virtual void OnLocalize()
	{
		if (this.isLocalized)
		{
			this.TriggerCallbacks();
		}
	}

	// Token: 0x060016A1 RID: 5793 RVA: 0x000561D4 File Offset: 0x000543D4
	protected virtual void Highlight(UILabel lbl, bool instant)
	{
		if (this.mHighlight != null)
		{
			this.mHighlightedLabel = lbl;
			if (this.mHighlight.GetAtlasSprite() == null)
			{
				return;
			}
			Vector3 highlightPosition = this.GetHighlightPosition();
			if (!instant && this.isAnimated)
			{
				TweenPosition.Begin(this.mHighlight.gameObject, 0.1f, highlightPosition).method = UITweener.Method.EaseOut;
				if (!this.mTweening)
				{
					this.mTweening = true;
					base.StartCoroutine("UpdateTweenPosition");
				}
			}
			else
			{
				this.mHighlight.cachedTransform.localPosition = highlightPosition;
			}
		}
	}

	// Token: 0x060016A2 RID: 5794 RVA: 0x00056274 File Offset: 0x00054474
	protected virtual Vector3 GetHighlightPosition()
	{
		if (this.mHighlightedLabel == null || this.mHighlight == null)
		{
			return Vector3.zero;
		}
		UISpriteData atlasSprite = this.mHighlight.GetAtlasSprite();
		if (atlasSprite == null)
		{
			return Vector3.zero;
		}
		float pixelSize = this.atlas.pixelSize;
		float num = (float)atlasSprite.borderLeft * pixelSize;
		float y = (float)atlasSprite.borderTop * pixelSize;
		return this.mHighlightedLabel.cachedTransform.localPosition + new Vector3(-num, y, 1f);
	}

	// Token: 0x060016A3 RID: 5795 RVA: 0x00056304 File Offset: 0x00054504
	protected virtual IEnumerator UpdateTweenPosition()
	{
		if (this.mHighlight != null && this.mHighlightedLabel != null)
		{
			TweenPosition tp = this.mHighlight.GetComponent<TweenPosition>();
			while (tp != null && tp.enabled)
			{
				tp.to = this.GetHighlightPosition();
				yield return null;
			}
		}
		this.mTweening = false;
		yield break;
	}

	// Token: 0x060016A4 RID: 5796 RVA: 0x00056320 File Offset: 0x00054520
	protected virtual void OnItemHover(GameObject go, bool isOver)
	{
		if (isOver)
		{
			UILabel component = go.GetComponent<UILabel>();
			this.Highlight(component, false);
		}
	}

	// Token: 0x060016A5 RID: 5797 RVA: 0x00056344 File Offset: 0x00054544
	protected virtual void OnItemPress(GameObject go, bool isPressed)
	{
		if (isPressed)
		{
			this.Select(go.GetComponent<UILabel>(), true);
			UIEventListener component = go.GetComponent<UIEventListener>();
			this.value = (component.parameter as string);
			UIPlaySound[] components = base.GetComponents<UIPlaySound>();
			int i = 0;
			int num = components.Length;
			while (i < num)
			{
				UIPlaySound uiplaySound = components[i];
				if (uiplaySound.trigger == UIPlaySound.Trigger.OnClick)
				{
					NGUITools.PlaySound(uiplaySound.audioClip, uiplaySound.volume, 1f);
				}
				i++;
			}
			this.CloseSelf();
		}
	}

	// Token: 0x060016A6 RID: 5798 RVA: 0x000563CC File Offset: 0x000545CC
	private void Select(UILabel lbl, bool instant)
	{
		this.Highlight(lbl, instant);
	}

	// Token: 0x060016A7 RID: 5799 RVA: 0x000563D8 File Offset: 0x000545D8
	protected virtual void OnNavigate(KeyCode key)
	{
		if (base.enabled && UIPopupList.current == this)
		{
			int num = this.mLabelList.IndexOf(this.mHighlightedLabel);
			if (num == -1)
			{
				num = 0;
			}
			if (key == KeyCode.UpArrow)
			{
				if (num > 0)
				{
					this.Select(this.mLabelList[num - 1], false);
				}
			}
			else if (key == KeyCode.DownArrow && num + 1 < this.mLabelList.Count)
			{
				this.Select(this.mLabelList[num + 1], false);
			}
		}
	}

	// Token: 0x060016A8 RID: 5800 RVA: 0x00056480 File Offset: 0x00054680
	protected virtual void OnKey(KeyCode key)
	{
		if (base.enabled && UIPopupList.current == this && (key == UICamera.current.cancelKey0 || key == UICamera.current.cancelKey1))
		{
			this.OnSelect(false);
		}
	}

	// Token: 0x060016A9 RID: 5801 RVA: 0x000564D0 File Offset: 0x000546D0
	protected virtual void OnDisable()
	{
		this.CloseSelf();
	}

	// Token: 0x060016AA RID: 5802 RVA: 0x000564D8 File Offset: 0x000546D8
	protected virtual void OnSelect(bool isSelected)
	{
		if (!isSelected)
		{
			this.CloseSelf();
		}
	}

	// Token: 0x060016AB RID: 5803 RVA: 0x000564E8 File Offset: 0x000546E8
	public static void Close()
	{
		if (UIPopupList.current != null)
		{
			UIPopupList.current.CloseSelf();
			UIPopupList.current = null;
		}
	}

	// Token: 0x060016AC RID: 5804 RVA: 0x00056518 File Offset: 0x00054718
	public virtual void CloseSelf()
	{
		if (UIPopupList.mChild != null && UIPopupList.current == this)
		{
			base.StopCoroutine("CloseIfUnselected");
			this.mSelection = null;
			this.mLabelList.Clear();
			if (this.isAnimated)
			{
				UIWidget[] componentsInChildren = UIPopupList.mChild.GetComponentsInChildren<UIWidget>();
				int i = 0;
				int num = componentsInChildren.Length;
				while (i < num)
				{
					UIWidget uiwidget = componentsInChildren[i];
					Color color = uiwidget.color;
					color.a = 0f;
					TweenColor.Begin(uiwidget.gameObject, 0.15f, color).method = UITweener.Method.EaseOut;
					i++;
				}
				Collider[] componentsInChildren2 = UIPopupList.mChild.GetComponentsInChildren<Collider>();
				int j = 0;
				int num2 = componentsInChildren2.Length;
				while (j < num2)
				{
					componentsInChildren2[j].enabled = false;
					j++;
				}
				UnityEngine.Object.Destroy(UIPopupList.mChild, 0.15f);
				UIPopupList.mFadeOutComplete = Time.unscaledTime + Mathf.Max(0.1f, 0.15f);
			}
			else
			{
				UnityEngine.Object.Destroy(UIPopupList.mChild);
				UIPopupList.mFadeOutComplete = Time.unscaledTime + 0.1f;
			}
			this.mBackground = null;
			this.mHighlight = null;
			UIPopupList.mChild = null;
			UIPopupList.current = null;
		}
	}

	// Token: 0x060016AD RID: 5805 RVA: 0x00056654 File Offset: 0x00054854
	protected virtual void AnimateColor(UIWidget widget)
	{
		Color color = widget.color;
		widget.color = new Color(color.r, color.g, color.b, 0f);
		TweenColor.Begin(widget.gameObject, 0.15f, color).method = UITweener.Method.EaseOut;
	}

	// Token: 0x060016AE RID: 5806 RVA: 0x000566A4 File Offset: 0x000548A4
	protected virtual void AnimatePosition(UIWidget widget, bool placeAbove, float bottom)
	{
		Vector3 localPosition = widget.cachedTransform.localPosition;
		Vector3 localPosition2 = (!placeAbove) ? new Vector3(localPosition.x, 0f, localPosition.z) : new Vector3(localPosition.x, bottom, localPosition.z);
		widget.cachedTransform.localPosition = localPosition2;
		GameObject gameObject = widget.gameObject;
		TweenPosition.Begin(gameObject, 0.15f, localPosition).method = UITweener.Method.EaseOut;
	}

	// Token: 0x060016AF RID: 5807 RVA: 0x0005671C File Offset: 0x0005491C
	protected virtual void AnimateScale(UIWidget widget, bool placeAbove, float bottom)
	{
		GameObject gameObject = widget.gameObject;
		Transform cachedTransform = widget.cachedTransform;
		float num = (float)this.activeFontSize * this.activeFontScale + this.mBgBorder * 2f;
		cachedTransform.localScale = new Vector3(1f, num / (float)widget.height, 1f);
		TweenScale.Begin(gameObject, 0.15f, Vector3.one).method = UITweener.Method.EaseOut;
		if (placeAbove)
		{
			Vector3 localPosition = cachedTransform.localPosition;
			cachedTransform.localPosition = new Vector3(localPosition.x, localPosition.y - (float)widget.height + num, localPosition.z);
			TweenPosition.Begin(gameObject, 0.15f, localPosition).method = UITweener.Method.EaseOut;
		}
	}

	// Token: 0x060016B0 RID: 5808 RVA: 0x000567D0 File Offset: 0x000549D0
	private void Animate(UIWidget widget, bool placeAbove, float bottom)
	{
		this.AnimateColor(widget);
		this.AnimatePosition(widget, placeAbove, bottom);
	}

	// Token: 0x060016B1 RID: 5809 RVA: 0x000567E4 File Offset: 0x000549E4
	protected virtual void OnClick()
	{
		if (this.mOpenFrame == Time.frameCount)
		{
			return;
		}
		if (UIPopupList.mChild == null)
		{
			if (this.openOn == UIPopupList.OpenOn.DoubleClick || this.openOn == UIPopupList.OpenOn.Manual)
			{
				return;
			}
			if (this.openOn == UIPopupList.OpenOn.RightClick && UICamera.currentTouchID != -2)
			{
				return;
			}
			this.Show();
		}
		else if (this.mHighlightedLabel != null)
		{
			this.OnItemPress(this.mHighlightedLabel.gameObject, true);
		}
	}

	// Token: 0x060016B2 RID: 5810 RVA: 0x00056874 File Offset: 0x00054A74
	protected virtual void OnDoubleClick()
	{
		if (this.openOn == UIPopupList.OpenOn.DoubleClick)
		{
			this.Show();
		}
	}

	// Token: 0x060016B3 RID: 5811 RVA: 0x00056888 File Offset: 0x00054A88
	private IEnumerator CloseIfUnselected()
	{
		do
		{
			yield return null;
		}
		while (!(UICamera.selectedObject != this.mSelection));
		this.CloseSelf();
		yield break;
	}

	// Token: 0x060016B4 RID: 5812 RVA: 0x000568A4 File Offset: 0x00054AA4
	public virtual void Show()
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && UIPopupList.mChild == null && this.atlas != null && this.isValid && this.items.Count > 0)
		{
			this.mLabelList.Clear();
			base.StopCoroutine("CloseIfUnselected");
			UICamera.selectedObject = (UICamera.hoveredObject ?? base.gameObject);
			this.mSelection = UICamera.selectedObject;
			this.source = UICamera.selectedObject;
			if (this.source == null)
			{
				Debug.LogError("Popup list needs a source object...");
				return;
			}
			this.mOpenFrame = Time.frameCount;
			if (this.mPanel == null)
			{
				this.mPanel = UIPanel.Find(base.transform);
				if (this.mPanel == null)
				{
					return;
				}
			}
			UIPopupList.mChild = new GameObject("Drop-down List");
			UIPopupList.mChild.layer = base.gameObject.layer;
			if (this.separatePanel)
			{
				if (base.GetComponent<Collider>() != null)
				{
					Rigidbody rigidbody = UIPopupList.mChild.AddComponent<Rigidbody>();
					rigidbody.isKinematic = true;
				}
				else if (base.GetComponent<Collider2D>() != null)
				{
					Rigidbody2D rigidbody2D = UIPopupList.mChild.AddComponent<Rigidbody2D>();
					rigidbody2D.isKinematic = true;
				}
				UIPopupList.mChild.AddComponent<UIPanel>().depth = 1000000;
			}
			UIPopupList.current = this;
			Transform transform = UIPopupList.mChild.transform;
			transform.parent = this.mPanel.cachedTransform;
			Vector3 localPosition;
			Vector3 vector;
			Vector3 v;
			if (this.openOn == UIPopupList.OpenOn.Manual && this.mSelection != base.gameObject)
			{
				localPosition = UICamera.lastEventPosition;
				vector = this.mPanel.cachedTransform.InverseTransformPoint(this.mPanel.anchorCamera.ScreenToWorldPoint(localPosition));
				v = vector;
				transform.localPosition = vector;
				localPosition = transform.position;
			}
			else
			{
				Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(this.mPanel.cachedTransform, base.transform, false, false);
				vector = bounds.min;
				v = bounds.max;
				transform.localPosition = vector;
				localPosition = transform.position;
			}
			base.StartCoroutine("CloseIfUnselected");
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			this.mBackground = NGUITools.AddSprite(UIPopupList.mChild, this.atlas, this.backgroundSprite, (!this.separatePanel) ? NGUITools.CalculateNextDepth(this.mPanel.gameObject) : 0);
			this.mBackground.pivot = UIWidget.Pivot.TopLeft;
			this.mBackground.color = this.backgroundColor;
			Vector4 border = this.mBackground.border;
			this.mBgBorder = border.y;
			this.mBackground.cachedTransform.localPosition = new Vector3(0f, border.y, 0f);
			this.mHighlight = NGUITools.AddSprite(UIPopupList.mChild, this.atlas, this.highlightSprite, this.mBackground.depth + 1);
			this.mHighlight.pivot = UIWidget.Pivot.TopLeft;
			this.mHighlight.color = this.highlightColor;
			UISpriteData atlasSprite = this.mHighlight.GetAtlasSprite();
			if (atlasSprite == null)
			{
				return;
			}
			float num = (float)atlasSprite.borderTop;
			float num2 = (float)this.activeFontSize;
			float activeFontScale = this.activeFontScale;
			float num3 = num2 * activeFontScale;
			float num4 = 0f;
			float num5 = -this.padding.y;
			List<UILabel> list = new List<UILabel>();
			if (!this.items.Contains(this.mSelectedItem))
			{
				this.mSelectedItem = null;
			}
			int i = 0;
			int count = this.items.Count;
			while (i < count)
			{
				string text = this.items[i];
				UILabel uilabel = NGUITools.AddWidget<UILabel>(UIPopupList.mChild, this.mBackground.depth + 2);
				uilabel.name = i.ToString();
				uilabel.pivot = UIWidget.Pivot.TopLeft;
				uilabel.bitmapFont = this.bitmapFont;
				uilabel.trueTypeFont = this.trueTypeFont;
				uilabel.fontSize = this.fontSize;
				uilabel.fontStyle = this.fontStyle;
				uilabel.text = ((!this.isLocalized) ? text : Localization.Get(text));
				uilabel.color = this.textColor;
				uilabel.cachedTransform.localPosition = new Vector3(border.x + this.padding.x - uilabel.pivotOffset.x, num5, -1f);
				uilabel.overflowMethod = UILabel.Overflow.ResizeFreely;
				uilabel.alignment = this.alignment;
				list.Add(uilabel);
				num5 -= num3;
				num5 -= this.padding.y;
				num4 = Mathf.Max(num4, uilabel.printedSize.x);
				UIEventListener uieventListener = UIEventListener.Get(uilabel.gameObject);
				uieventListener.onHover = new UIEventListener.BoolDelegate(this.OnItemHover);
				uieventListener.onPress = new UIEventListener.BoolDelegate(this.OnItemPress);
				uieventListener.parameter = text;
				if (this.mSelectedItem == text || (i == 0 && string.IsNullOrEmpty(this.mSelectedItem)))
				{
					this.Highlight(uilabel, true);
				}
				this.mLabelList.Add(uilabel);
				i++;
			}
			num4 = Mathf.Max(num4, v.x - vector.x - (border.x + this.padding.x) * 2f);
			float num6 = num4;
			Vector3 vector2 = new Vector3(num6 * 0.5f, -num3 * 0.5f, 0f);
			Vector3 vector3 = new Vector3(num6, num3 + this.padding.y, 1f);
			int j = 0;
			int count2 = list.Count;
			while (j < count2)
			{
				UILabel uilabel2 = list[j];
				NGUITools.AddWidgetCollider(uilabel2.gameObject);
				uilabel2.autoResizeBoxCollider = false;
				BoxCollider component = uilabel2.GetComponent<BoxCollider>();
				if (component != null)
				{
					vector2.z = component.center.z;
					component.center = vector2;
					component.size = vector3;
				}
				else
				{
					BoxCollider2D component2 = uilabel2.GetComponent<BoxCollider2D>();
					component2.offset = vector2;
					component2.size = vector3;
				}
				j++;
			}
			int width = Mathf.RoundToInt(num4);
			num4 += (border.x + this.padding.x) * 2f;
			num5 -= border.y;
			this.mBackground.width = Mathf.RoundToInt(num4);
			this.mBackground.height = Mathf.RoundToInt(-num5 + border.y);
			int k = 0;
			int count3 = list.Count;
			while (k < count3)
			{
				UILabel uilabel3 = list[k];
				uilabel3.overflowMethod = UILabel.Overflow.ShrinkContent;
				uilabel3.width = width;
				k++;
			}
			float num7 = 2f * this.atlas.pixelSize;
			float f = num4 - (border.x + this.padding.x) * 2f + (float)atlasSprite.borderLeft * num7;
			float f2 = num3 + num * num7;
			this.mHighlight.width = Mathf.RoundToInt(f);
			this.mHighlight.height = Mathf.RoundToInt(f2);
			bool flag = this.position == UIPopupList.Position.Above;
			if (this.position == UIPopupList.Position.Auto)
			{
				UICamera uicamera = UICamera.FindCameraForLayer(this.mSelection.layer);
				if (uicamera != null)
				{
					flag = (uicamera.cachedCamera.WorldToViewportPoint(localPosition).y < 0.5f);
				}
			}
			if (this.isAnimated)
			{
				this.AnimateColor(this.mBackground);
				if (Time.timeScale == 0f || Time.timeScale >= 0.1f)
				{
					float bottom = num5 + num3;
					this.Animate(this.mHighlight, flag, bottom);
					int l = 0;
					int count4 = list.Count;
					while (l < count4)
					{
						this.Animate(list[l], flag, bottom);
						l++;
					}
					this.AnimateScale(this.mBackground, flag, bottom);
				}
			}
			if (flag)
			{
				vector.y = v.y - border.y;
				v.y = vector.y + (float)this.mBackground.height;
				v.x = vector.x + (float)this.mBackground.width;
				transform.localPosition = new Vector3(vector.x, v.y - border.y, vector.z);
			}
			else
			{
				v.y = vector.y + border.y;
				vector.y = v.y - (float)this.mBackground.height;
				v.x = vector.x + (float)this.mBackground.width;
			}
			Transform parent = this.mPanel.cachedTransform.parent;
			if (parent != null)
			{
				vector = this.mPanel.cachedTransform.TransformPoint(vector);
				v = this.mPanel.cachedTransform.TransformPoint(v);
				vector = parent.InverseTransformPoint(vector);
				v = parent.InverseTransformPoint(v);
			}
			Vector3 b = (!this.mPanel.hasClipping) ? this.mPanel.CalculateConstrainOffset(vector, v) : Vector3.zero;
			localPosition = transform.localPosition + b;
			localPosition.x = Mathf.Round(localPosition.x);
			localPosition.y = Mathf.Round(localPosition.y);
			transform.localPosition = localPosition;
		}
		else
		{
			this.OnSelect(false);
		}
	}

	// Token: 0x0400106C RID: 4204
	private const float animSpeed = 0.15f;

	// Token: 0x0400106D RID: 4205
	public static UIPopupList current;

	// Token: 0x0400106E RID: 4206
	private static GameObject mChild;

	// Token: 0x0400106F RID: 4207
	private static float mFadeOutComplete;

	// Token: 0x04001070 RID: 4208
	public UIAtlas atlas;

	// Token: 0x04001071 RID: 4209
	public UIFont bitmapFont;

	// Token: 0x04001072 RID: 4210
	public Font trueTypeFont;

	// Token: 0x04001073 RID: 4211
	public int fontSize = 16;

	// Token: 0x04001074 RID: 4212
	public FontStyle fontStyle;

	// Token: 0x04001075 RID: 4213
	public string backgroundSprite;

	// Token: 0x04001076 RID: 4214
	public string highlightSprite;

	// Token: 0x04001077 RID: 4215
	public UIPopupList.Position position;

	// Token: 0x04001078 RID: 4216
	public NGUIText.Alignment alignment = NGUIText.Alignment.Left;

	// Token: 0x04001079 RID: 4217
	public List<string> items = new List<string>();

	// Token: 0x0400107A RID: 4218
	public List<object> itemData = new List<object>();

	// Token: 0x0400107B RID: 4219
	public Vector2 padding = new Vector3(4f, 4f);

	// Token: 0x0400107C RID: 4220
	public Color textColor = Color.white;

	// Token: 0x0400107D RID: 4221
	public Color backgroundColor = Color.white;

	// Token: 0x0400107E RID: 4222
	public Color highlightColor = new Color(0.88235295f, 0.78431374f, 0.5882353f, 1f);

	// Token: 0x0400107F RID: 4223
	public bool isAnimated = true;

	// Token: 0x04001080 RID: 4224
	public bool isLocalized;

	// Token: 0x04001081 RID: 4225
	public bool separatePanel = true;

	// Token: 0x04001082 RID: 4226
	public UIPopupList.OpenOn openOn;

	// Token: 0x04001083 RID: 4227
	public List<EventDelegate> onChange = new List<EventDelegate>();

	// Token: 0x04001084 RID: 4228
	[HideInInspector]
	[SerializeField]
	protected string mSelectedItem;

	// Token: 0x04001085 RID: 4229
	[HideInInspector]
	[SerializeField]
	protected UIPanel mPanel;

	// Token: 0x04001086 RID: 4230
	[HideInInspector]
	[SerializeField]
	protected UISprite mBackground;

	// Token: 0x04001087 RID: 4231
	[HideInInspector]
	[SerializeField]
	protected UISprite mHighlight;

	// Token: 0x04001088 RID: 4232
	[SerializeField]
	[HideInInspector]
	protected UILabel mHighlightedLabel;

	// Token: 0x04001089 RID: 4233
	[HideInInspector]
	[SerializeField]
	protected List<UILabel> mLabelList = new List<UILabel>();

	// Token: 0x0400108A RID: 4234
	[SerializeField]
	[HideInInspector]
	protected float mBgBorder;

	// Token: 0x0400108B RID: 4235
	[NonSerialized]
	protected GameObject mSelection;

	// Token: 0x0400108C RID: 4236
	[NonSerialized]
	protected int mOpenFrame;

	// Token: 0x0400108D RID: 4237
	[SerializeField]
	[HideInInspector]
	private GameObject eventReceiver;

	// Token: 0x0400108E RID: 4238
	[HideInInspector]
	[SerializeField]
	private string functionName = "OnSelectionChange";

	// Token: 0x0400108F RID: 4239
	[HideInInspector]
	[SerializeField]
	private float textScale;

	// Token: 0x04001090 RID: 4240
	[SerializeField]
	[HideInInspector]
	private UIFont font;

	// Token: 0x04001091 RID: 4241
	[HideInInspector]
	[SerializeField]
	private UILabel textLabel;

	// Token: 0x04001092 RID: 4242
	private UIPopupList.LegacyEvent mLegacyEvent;

	// Token: 0x04001093 RID: 4243
	[NonSerialized]
	protected bool mExecuting;

	// Token: 0x04001094 RID: 4244
	protected bool mUseDynamicFont;

	// Token: 0x04001095 RID: 4245
	protected bool mTweening;

	// Token: 0x04001096 RID: 4246
	public GameObject source;

	// Token: 0x020002CD RID: 717
	public enum Position
	{
		// Token: 0x04001098 RID: 4248
		Auto,
		// Token: 0x04001099 RID: 4249
		Above,
		// Token: 0x0400109A RID: 4250
		Below
	}

	// Token: 0x020002CE RID: 718
	public enum OpenOn
	{
		// Token: 0x0400109C RID: 4252
		ClickOrTap,
		// Token: 0x0400109D RID: 4253
		RightClick,
		// Token: 0x0400109E RID: 4254
		DoubleClick,
		// Token: 0x0400109F RID: 4255
		Manual
	}

	// Token: 0x02000E28 RID: 3624
	// (Invoke) Token: 0x06006E5E RID: 28254
	public delegate void LegacyEvent(string val);
}
