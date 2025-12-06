using System;
using UnityEngine;

// Token: 0x02000A28 RID: 2600
public class DialogEffectText : MonoBehaviour
{
	// Token: 0x06004D0A RID: 19722 RVA: 0x00159F80 File Offset: 0x00158180
	public void EnableTopPeack()
	{
		this.DisableAllPeack();
		if (this.PeackTop)
		{
			this.PeackTop.alpha = 1f;
		}
	}

	// Token: 0x06004D0B RID: 19723 RVA: 0x00159FB4 File Offset: 0x001581B4
	public void DisableAllPeack()
	{
		if (this.PeackTop)
		{
			this.PeackTop.alpha = 0f;
		}
		if (this.PeackBottom)
		{
			this.PeackBottom.alpha = 0f;
		}
	}

	// Token: 0x06004D0C RID: 19724 RVA: 0x0015A004 File Offset: 0x00158204
	public void EnableBottomPeack()
	{
		this.DisableAllPeack();
		if (this.PeackBottom)
		{
			this.PeackBottom.alpha = 1f;
		}
	}

	// Token: 0x06004D0D RID: 19725 RVA: 0x0015A038 File Offset: 0x00158238
	public void InitEffectText(string text)
	{
		this._isHD = (RenderData.FixedStepMult == 1f);
		this._end = false;
		this._allText = text;
		this._started = true;
		this._maxChars = 0;
		this.Text.Clear();
		if (this.TextSize)
		{
			this.TextSize.SetText(text, false);
			this.TextSize.alpha = 0f;
		}
	}

	// Token: 0x06004D0E RID: 19726 RVA: 0x0015A0AC File Offset: 0x001582AC
	public void InitEffectKeyText(string text)
	{
		this._started = true;
		this._end = false;
		this._maxChars = 0;
		this.Text.Clear();
		if (this.TextSize)
		{
			this.TextSize.SetKey(text, false);
			this.TextSize.alpha = 0f;
		}
		this._allText = this.TextSize.text;
	}

	// Token: 0x06004D0F RID: 19727 RVA: 0x0015A118 File Offset: 0x00158318
	private void Update()
	{
		if (this._end)
		{
			return;
		}
		if (this._started && this._maxChars != this._allText.Length)
		{
			this._deltaTime += Time.deltaTime;
			if (this._deltaTime >= 0.0075f)
			{
				this._deltaTime = 0f;
				if (this._isHD)
				{
					this._maxChars++;
				}
				else
				{
					this._maxChars += 2;
				}
				this._maxChars = Mathf.Min(this._maxChars, this._allText.Length);
			}
			this._currentText = string.Empty;
			for (int i = 0; i < this._allText.Length; i++)
			{
				if (i < this._maxChars)
				{
					this._currentText += this._allText[i];
				}
				else if (this._allText[i] == '\n')
				{
					this._currentText += "\n";
				}
				else
				{
					this._currentText += " ";
				}
			}
			this.Text.SetText(this._currentText, false);
		}
		else if (this._started && this._maxChars == this._allText.Length)
		{
			if (this._maxChars == this._allText.Length)
			{
				this._started = false;
			}
			this.Text.SetText(this._allText, false);
			this._end = true;
			if (this.EndCallback != null)
			{
				this.EndCallback();
				this.EndCallback = null;
			}
		}
	}

	// Token: 0x04003C5C RID: 15452
	private const float kTimeText = 0.0075f;

	// Token: 0x04003C5D RID: 15453
	public UISprite PeackTop;

	// Token: 0x04003C5E RID: 15454
	public UISprite PeackBottom;

	// Token: 0x04003C5F RID: 15455
	public UILabel Text;

	// Token: 0x04003C60 RID: 15456
	public UILabel TextSize;

	// Token: 0x04003C61 RID: 15457
	public Action EndCallback;

	// Token: 0x04003C62 RID: 15458
	private string _allText = string.Empty;

	// Token: 0x04003C63 RID: 15459
	private string _currentText = string.Empty;

	// Token: 0x04003C64 RID: 15460
	private int _maxChars;

	// Token: 0x04003C65 RID: 15461
	private bool _started;

	// Token: 0x04003C66 RID: 15462
	private float _deltaTime;

	// Token: 0x04003C67 RID: 15463
	private bool _end;

	// Token: 0x04003C68 RID: 15464
	private bool _isHD = true;
}
