using System;
using UnityEngine;

// Token: 0x0200090C RID: 2316
public class FPSRegulator : MonoBehaviour
{
	// Token: 0x06004136 RID: 16694 RVA: 0x0011CC28 File Offset: 0x0011AE28
	public void Init(float frequency, float minThreshold, int minFPS)
	{
		this._frequency = frequency;
		this._minThreshold = minThreshold;
		this._minFPS = minFPS;
	}

	// Token: 0x06004137 RID: 16695 RVA: 0x0011CC40 File Offset: 0x0011AE40
	private void Awake()
	{
		this.Reset();
	}

	// Token: 0x06004138 RID: 16696 RVA: 0x0011CC48 File Offset: 0x0011AE48
	private void Start()
	{
		this.Reset();
	}

	// Token: 0x06004139 RID: 16697 RVA: 0x0011CC50 File Offset: 0x0011AE50
	private void Update()
	{
		this._frames++;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup > this._previousTime + this._frequency)
		{
			float num = (float)this._frames / (realtimeSinceStartup - this._previousTime);
			this._frames = 0;
			this._previousTime = realtimeSinceStartup;
			if (num < this._minThreshold)
			{
				Application.targetFrameRate = this._minFPS;
				UnityEngine.Object.Destroy(this);
			}
		}
	}

	// Token: 0x0600413A RID: 16698 RVA: 0x0011CCC0 File Offset: 0x0011AEC0
	private void OnApplicationPause(bool paused)
	{
		this.Reset();
	}

	// Token: 0x0600413B RID: 16699 RVA: 0x0011CCC8 File Offset: 0x0011AEC8
	private void Reset()
	{
		this._frames = 0;
		this._previousTime = Time.realtimeSinceStartup;
	}

	// Token: 0x04003409 RID: 13321
	private float _frequency;

	// Token: 0x0400340A RID: 13322
	private float _previousTime;

	// Token: 0x0400340B RID: 13323
	private int _frames;

	// Token: 0x0400340C RID: 13324
	private float _minThreshold;

	// Token: 0x0400340D RID: 13325
	private int _minFPS;
}
