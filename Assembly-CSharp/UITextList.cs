using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x02000346 RID: 838
[AddComponentMenu("NGUI/UI/Text List")]
public class UITextList : MonoBehaviour
{
	// Token: 0x170003F4 RID: 1012
	// (get) Token: 0x06001C20 RID: 7200 RVA: 0x000833EC File Offset: 0x000815EC
	protected BetterList<UITextList.Paragraph> paragraphs
	{
		get
		{
			if (this.mParagraphs == null && !UITextList.mHistory.TryGetValue(base.name, out this.mParagraphs))
			{
				this.mParagraphs = new BetterList<UITextList.Paragraph>();
				UITextList.mHistory.Add(base.name, this.mParagraphs);
			}
			return this.mParagraphs;
		}
	}

	// Token: 0x170003F5 RID: 1013
	// (get) Token: 0x06001C21 RID: 7201 RVA: 0x00083448 File Offset: 0x00081648
	public bool isValid
	{
		get
		{
			return this.textLabel != null && this.textLabel.ambigiousFont != null;
		}
	}

	// Token: 0x170003F6 RID: 1014
	// (get) Token: 0x06001C22 RID: 7202 RVA: 0x00083470 File Offset: 0x00081670
	// (set) Token: 0x06001C23 RID: 7203 RVA: 0x00083478 File Offset: 0x00081678
	public float scrollValue
	{
		get
		{
			return this.mScroll;
		}
		set
		{
			value = Mathf.Clamp01(value);
			if (this.isValid && this.mScroll != value)
			{
				if (this.scrollBar != null)
				{
					this.scrollBar.value = value;
				}
				else
				{
					this.mScroll = value;
					this.UpdateVisibleText();
				}
			}
		}
	}

	// Token: 0x170003F7 RID: 1015
	// (get) Token: 0x06001C24 RID: 7204 RVA: 0x000834D4 File Offset: 0x000816D4
	protected float lineHeight
	{
		get
		{
			return (!(this.textLabel != null)) ? 20f : ((float)this.textLabel.fontSize + this.textLabel.effectiveSpacingY);
		}
	}

	// Token: 0x170003F8 RID: 1016
	// (get) Token: 0x06001C25 RID: 7205 RVA: 0x0008350C File Offset: 0x0008170C
	protected int scrollHeight
	{
		get
		{
			if (!this.isValid)
			{
				return 0;
			}
			int num = Mathf.FloorToInt((float)this.textLabel.height / this.lineHeight);
			return Mathf.Max(0, this.mTotalLines - num);
		}
	}

	// Token: 0x06001C26 RID: 7206 RVA: 0x00083550 File Offset: 0x00081750
	public void Clear()
	{
		this.paragraphs.Clear();
		this.UpdateVisibleText();
	}

	// Token: 0x06001C27 RID: 7207 RVA: 0x00083564 File Offset: 0x00081764
	private void Start()
	{
		if (this.textLabel == null)
		{
			this.textLabel = base.GetComponentInChildren<UILabel>();
		}
		if (this.scrollBar != null)
		{
			EventDelegate.Add(this.scrollBar.onChange, new EventDelegate.Callback(this.OnScrollBar));
		}
		this.textLabel.overflowMethod = UILabel.Overflow.ClampContent;
		if (this.style == UITextList.Style.Chat)
		{
			this.textLabel.pivot = UIWidget.Pivot.BottomLeft;
			this.scrollValue = 1f;
		}
		else
		{
			this.textLabel.pivot = UIWidget.Pivot.TopLeft;
			this.scrollValue = 0f;
		}
	}

	// Token: 0x06001C28 RID: 7208 RVA: 0x00083608 File Offset: 0x00081808
	private void Update()
	{
		if (this.isValid && (this.textLabel.width != this.mLastWidth || this.textLabel.height != this.mLastHeight))
		{
			this.Rebuild();
		}
	}

	// Token: 0x06001C29 RID: 7209 RVA: 0x00083654 File Offset: 0x00081854
	public void OnScroll(float val)
	{
		int scrollHeight = this.scrollHeight;
		if (scrollHeight != 0)
		{
			val *= this.lineHeight;
			this.scrollValue = this.mScroll - val / (float)scrollHeight;
		}
	}

	// Token: 0x06001C2A RID: 7210 RVA: 0x0008368C File Offset: 0x0008188C
	public void OnDrag(Vector2 delta)
	{
		int scrollHeight = this.scrollHeight;
		if (scrollHeight != 0)
		{
			float num = delta.y / this.lineHeight;
			this.scrollValue = this.mScroll + num / (float)scrollHeight;
		}
	}

	// Token: 0x06001C2B RID: 7211 RVA: 0x000836C8 File Offset: 0x000818C8
	private void OnScrollBar()
	{
		this.mScroll = UIProgressBar.current.value;
		this.UpdateVisibleText();
	}

	// Token: 0x06001C2C RID: 7212 RVA: 0x000836E0 File Offset: 0x000818E0
	public void Add(string text)
	{
		this.Add(text, true);
	}

	// Token: 0x06001C2D RID: 7213 RVA: 0x000836EC File Offset: 0x000818EC
	protected void Add(string text, bool updateVisible)
	{
		UITextList.Paragraph paragraph;
		if (this.paragraphs.size < this.paragraphHistory)
		{
			paragraph = new UITextList.Paragraph();
		}
		else
		{
			paragraph = this.mParagraphs[0];
			this.mParagraphs.RemoveAt(0);
		}
		paragraph.text = text;
		this.mParagraphs.Add(paragraph);
		this.Rebuild();
	}

	// Token: 0x06001C2E RID: 7214 RVA: 0x00083750 File Offset: 0x00081950
	protected void Rebuild()
	{
		if (this.isValid)
		{
			this.mLastWidth = this.textLabel.width;
			this.mLastHeight = this.textLabel.height;
			this.textLabel.UpdateNGUIText();
			NGUIText.rectHeight = 1000000;
			NGUIText.regionHeight = 1000000;
			this.mTotalLines = 0;
			for (int i = 0; i < this.paragraphs.size; i++)
			{
				UITextList.Paragraph paragraph = this.mParagraphs.buffer[i];
				string text;
				int num;
				NGUIText.WrapText(paragraph.text, out text, out num, false, true, false);
				paragraph.lines = text.Split(new char[]
				{
					'\n'
				});
				this.mTotalLines += paragraph.lines.Length;
			}
			this.mTotalLines = 0;
			int j = 0;
			int size = this.mParagraphs.size;
			while (j < size)
			{
				this.mTotalLines += this.mParagraphs.buffer[j].lines.Length;
				j++;
			}
			if (this.scrollBar != null)
			{
				UIScrollBar uiscrollBar = this.scrollBar as UIScrollBar;
				if (uiscrollBar != null)
				{
					uiscrollBar.barSize = ((this.mTotalLines != 0) ? (1f - (float)this.scrollHeight / (float)this.mTotalLines) : 1f);
				}
			}
			this.UpdateVisibleText();
		}
	}

	// Token: 0x06001C2F RID: 7215 RVA: 0x000838C8 File Offset: 0x00081AC8
	protected void UpdateVisibleText()
	{
		if (this.isValid)
		{
			if (this.mTotalLines == 0)
			{
				this.textLabel.text = string.Empty;
				return;
			}
			int num = Mathf.FloorToInt((float)this.textLabel.height / this.lineHeight);
			int num2 = Mathf.Max(0, this.mTotalLines - num);
			int num3 = Mathf.RoundToInt(this.mScroll * (float)num2);
			if (num3 < 0)
			{
				num3 = 0;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num4 = 0;
			int size = this.paragraphs.size;
			while (num > 0 && num4 < size)
			{
				UITextList.Paragraph paragraph = this.mParagraphs.buffer[num4];
				int num5 = 0;
				int num6 = paragraph.lines.Length;
				while (num > 0 && num5 < num6)
				{
					string value = paragraph.lines[num5];
					if (num3 > 0)
					{
						num3--;
					}
					else
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append("\n");
						}
						stringBuilder.Append(value);
						num--;
					}
					num5++;
				}
				num4++;
			}
			this.textLabel.text = stringBuilder.ToString();
		}
	}

	// Token: 0x040014DF RID: 5343
	public UILabel textLabel;

	// Token: 0x040014E0 RID: 5344
	public UIProgressBar scrollBar;

	// Token: 0x040014E1 RID: 5345
	public UITextList.Style style;

	// Token: 0x040014E2 RID: 5346
	public int paragraphHistory = 100;

	// Token: 0x040014E3 RID: 5347
	protected char[] mSeparator = new char[]
	{
		'\n'
	};

	// Token: 0x040014E4 RID: 5348
	protected float mScroll;

	// Token: 0x040014E5 RID: 5349
	protected int mTotalLines;

	// Token: 0x040014E6 RID: 5350
	protected int mLastWidth;

	// Token: 0x040014E7 RID: 5351
	protected int mLastHeight;

	// Token: 0x040014E8 RID: 5352
	private BetterList<UITextList.Paragraph> mParagraphs;

	// Token: 0x040014E9 RID: 5353
	private static Dictionary<string, BetterList<UITextList.Paragraph>> mHistory = new Dictionary<string, BetterList<UITextList.Paragraph>>();

	// Token: 0x02000347 RID: 839
	public enum Style
	{
		// Token: 0x040014EB RID: 5355
		Text,
		// Token: 0x040014EC RID: 5356
		Chat
	}

	// Token: 0x02000348 RID: 840
	protected class Paragraph
	{
		// Token: 0x040014ED RID: 5357
		public string text;

		// Token: 0x040014EE RID: 5358
		public string[] lines;
	}
}
