using System;
using System.Text;
using UnityEngine;

// Token: 0x02000BF8 RID: 3064
public class LocalizeLabel : MonoBehaviour
{
	// Token: 0x17000B12 RID: 2834
	// (get) Token: 0x06005BED RID: 23533 RVA: 0x001A2168 File Offset: 0x001A0368
	// (set) Token: 0x06005BEE RID: 23534 RVA: 0x001A2170 File Offset: 0x001A0370
	public bool ChangeLocalization
	{
		get
		{
			return this._changeLocalization;
		}
		set
		{
			if (value)
			{
				this.RegisterChangeFont();
			}
			else
			{
				this.UnregisterChangeFont();
			}
			this._changeLocalization = value;
		}
	}

	// Token: 0x06005BEF RID: 23535 RVA: 0x001A2190 File Offset: 0x001A0390
	private void Awake()
	{
		this.RegisterChangeFont();
	}

	// Token: 0x06005BF0 RID: 23536 RVA: 0x001A2198 File Offset: 0x001A0398
	private void OnDestroy()
	{
		this.UnregisterChangeFont();
	}

	// Token: 0x06005BF1 RID: 23537 RVA: 0x001A21A0 File Offset: 0x001A03A0
	private void RegisterChangeFont()
	{
		if (this.ChangeLocalization && ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.LocalizationManager.LanguageChangedEvent += this.ChangeLanguage;
			this.ChangeLanguage();
		}
	}

	// Token: 0x06005BF2 RID: 23538 RVA: 0x001A21E4 File Offset: 0x001A03E4
	private void UnregisterChangeFont()
	{
		if (this.ChangeLocalization && ServiceLocator.IsValid && ServiceLocator.Instance.LocalizationManager != null)
		{
			ServiceLocator.Instance.LocalizationManager.LanguageChangedEvent -= this.ChangeLanguage;
		}
	}

	// Token: 0x06005BF3 RID: 23539 RVA: 0x001A2230 File Offset: 0x001A0430
	private void OnEnable()
	{
		this.FormatLabel();
	}

	// Token: 0x06005BF4 RID: 23540 RVA: 0x001A2238 File Offset: 0x001A0438
	private void SetLabel()
	{
		if (this._label == null)
		{
			this._label = base.GetComponent<UILabel>();
		}
	}

	// Token: 0x06005BF5 RID: 23541 RVA: 0x001A2258 File Offset: 0x001A0458
	public void SetText(string text, bool toUp)
	{
		this._toUp = toUp;
		this._text = text;
		this.key = string.Empty;
		this.FormatLabel();
	}

	// Token: 0x06005BF6 RID: 23542 RVA: 0x001A227C File Offset: 0x001A047C
	public void SetKey(string _key, bool toUp)
	{
		this._toUp = toUp;
		this.key = _key;
		this.FormatLabel();
	}

	// Token: 0x06005BF7 RID: 23543 RVA: 0x001A2294 File Offset: 0x001A0494
	public void SetKey(string _key, bool toUp, string[] _parameters)
	{
		this._toUp = toUp;
		this.key = _key;
		this.parameters = _parameters;
		this.FormatLabel();
	}

	// Token: 0x06005BF8 RID: 23544 RVA: 0x001A22B4 File Offset: 0x001A04B4
	public void SetKey(string[] _parameters)
	{
		this.parameters = _parameters;
		this.FormatLabel();
	}

	// Token: 0x06005BF9 RID: 23545 RVA: 0x001A22C4 File Offset: 0x001A04C4
	private void ChangeLanguage()
	{
		if (this == null)
		{
			return;
		}
		this.SetLabel();
		if (this.ChangeLocalization)
		{
			this._label.bitmapFont = ServiceLocator.Instance.LocalizationManager.CurrentNormalFontUsed;
		}
		this.FormatLabel();
	}

	// Token: 0x06005BFA RID: 23546 RVA: 0x001A2310 File Offset: 0x001A0510
	private void FormatLabel()
	{
		this.SetLabel();
		if (this._label != null)
		{
			string text = string.Empty;
			if (string.IsNullOrEmpty(this.key))
			{
				text = (string.IsNullOrEmpty(this._text) ? this._label.text : this._text);
			}
			else if (this.parameters != null && this.parameters.Length > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(ServiceLocator.Instance.LocalizationManager.GetWord(this.key, null), ServiceLocator.Instance.LocalizationManager.GetWord(this.parameters));
				text = stringBuilder.ToString();
			}
			else
			{
				text = ServiceLocator.Instance.LocalizationManager.GetWord(this.key, null);
			}
			this._label.text = ((!this._toUp) ? text : text.ToUpper());
		}
	}

	// Token: 0x06005BFB RID: 23547 RVA: 0x001A240C File Offset: 0x001A060C
	public void Clear()
	{
		this._text = string.Empty;
		this.key = string.Empty;
		this.SetLabel();
		if (this._label != null)
		{
			this._label.text = string.Empty;
		}
	}

	// Token: 0x04004C8C RID: 19596
	public string key;

	// Token: 0x04004C8D RID: 19597
	public string[] parameters;

	// Token: 0x04004C8E RID: 19598
	[SerializeField]
	private bool _changeLocalization = true;

	// Token: 0x04004C8F RID: 19599
	public bool _toUp;

	// Token: 0x04004C90 RID: 19600
	private UILabel _label;

	// Token: 0x04004C91 RID: 19601
	private string _text = string.Empty;
}
