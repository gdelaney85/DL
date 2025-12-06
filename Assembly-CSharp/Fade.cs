using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A68 RID: 2664
public class Fade : MonoBehaviour
{
	// Token: 0x06004E5E RID: 20062 RVA: 0x0016194C File Offset: 0x0015FB4C
	private void Start()
	{
		this.widget = base.transform.GetComponent<UIWidget>();
		this._alpha = this.widget.alpha;
		this._currentFadePhase = Fade.PhaseFade.UP;
		this._phases.Add(Fade.PhaseFade.UP, new Fade.PhaseF(this.PhaseUp));
		this._phases.Add(Fade.PhaseFade.WAITING, new Fade.PhaseF(this.PhaseWait));
		this._phases.Add(Fade.PhaseFade.FADEOUT, new Fade.PhaseF(this.PhaseFadeOut));
	}

	// Token: 0x06004E5F RID: 20063 RVA: 0x001619CC File Offset: 0x0015FBCC
	private void PhaseUp()
	{
		if (this._deltaTime >= this.TimeBeforeFade)
		{
			this._deltaTime = 0f;
			this._currentFadePhase = Fade.PhaseFade.WAITING;
		}
		else
		{
			Vector3 localPosition = base.transform.localPosition;
			localPosition.y += Time.deltaTime * 0.5f;
			base.transform.localPosition = localPosition;
		}
	}

	// Token: 0x06004E60 RID: 20064 RVA: 0x00161A34 File Offset: 0x0015FC34
	private void PhaseWait()
	{
		if (this._deltaTime >= this.TimeWait)
		{
			this._deltaTime = 0f;
			this._currentFadePhase = Fade.PhaseFade.FADEOUT;
		}
	}

	// Token: 0x06004E61 RID: 20065 RVA: 0x00161A5C File Offset: 0x0015FC5C
	private void PhaseFadeOut()
	{
		if (this._deltaTime >= this.TimeFade)
		{
			this.widget.gameObject.SetActive(false);
			this.widget.alpha = 0f;
			UnityEngine.Object.Destroy(this);
		}
		else if (this.isFadeOut)
		{
			this.widget.alpha = Mathf.Lerp(this._alpha, 0f, this._deltaTime / this.TimeFade);
		}
		else
		{
			this.widget.alpha = Mathf.Lerp(this._alpha, 1f, this._deltaTime / this.TimeFade);
		}
	}

	// Token: 0x06004E62 RID: 20066 RVA: 0x00161B08 File Offset: 0x0015FD08
	private void Update()
	{
		this._deltaTime += Time.deltaTime;
		this._phases[this._currentFadePhase]();
	}

	// Token: 0x04003DCA RID: 15818
	public bool isFadeOut = true;

	// Token: 0x04003DCB RID: 15819
	public float TimeWait = 0.5f;

	// Token: 0x04003DCC RID: 15820
	public float TimeFade = 0.5f;

	// Token: 0x04003DCD RID: 15821
	public float TimeBeforeFade = 1f;

	// Token: 0x04003DCE RID: 15822
	private float _deltaTime;

	// Token: 0x04003DCF RID: 15823
	private float _alpha;

	// Token: 0x04003DD0 RID: 15824
	private UIWidget widget;

	// Token: 0x04003DD1 RID: 15825
	private Fade.PhaseFade _currentFadePhase = Fade.PhaseFade.NONE;

	// Token: 0x04003DD2 RID: 15826
	private Dictionary<Fade.PhaseFade, Fade.PhaseF> _phases = new Dictionary<Fade.PhaseFade, Fade.PhaseF>();

	// Token: 0x02000A69 RID: 2665
	private enum PhaseFade
	{
		// Token: 0x04003DD4 RID: 15828
		NONE = -1,
		// Token: 0x04003DD5 RID: 15829
		UP,
		// Token: 0x04003DD6 RID: 15830
		WAITING,
		// Token: 0x04003DD7 RID: 15831
		FADEOUT
	}

	// Token: 0x02000E8D RID: 3725
	// (Invoke) Token: 0x06006FF2 RID: 28658
	private delegate void PhaseF();
}
