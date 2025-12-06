using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C70 RID: 3184
public class FireCrossTrap : MonoBehaviour
{
	// Token: 0x06005F28 RID: 24360 RVA: 0x001B7170 File Offset: 0x001B5370
	private void Start()
	{
		this._lines = new List<GameObject>();
		for (int i = 0; i < this.Lines; i++)
		{
			GameObject gameObject = new GameObject();
			gameObject.name = "Line_" + i;
			gameObject.transform.parent = base.transform;
			gameObject.transform.localPosition = base.transform.up * 0.4f;
			this._lines.Add(gameObject);
			for (int j = 0; j < this.BallsPerLine; j++)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("CrossFireBall", ResourcesFolderPathHelper.TRAPS))) as GameObject;
				gameObject2.name = "FireBall";
				gameObject2.transform.parent = gameObject.transform;
				gameObject2.transform.localPosition = Vector3.forward * 0.5f + Vector3.forward * this.FireBallDistance * (float)j + Vector3.forward * 0.75f * (float)(j + 1);
			}
			gameObject.transform.localScale = Vector3.one;
		}
	}

	// Token: 0x06005F29 RID: 24361 RVA: 0x001B72B0 File Offset: 0x001B54B0
	private void Update()
	{
		this._timeCounter += Time.deltaTime;
		for (int i = 0; i < this.Lines; i++)
		{
			this._lines[i].transform.localRotation = Quaternion.Euler(Vector3.up * (360f / (float)this.Lines) * (float)i + Vector3.up * (this._timeCounter - this.Delay) * this.AngularSpeed);
		}
	}

	// Token: 0x04004FDD RID: 20445
	private const float kDiameter = 0.75f;

	// Token: 0x04004FDE RID: 20446
	public int Lines = 1;

	// Token: 0x04004FDF RID: 20447
	public int BallsPerLine = 3;

	// Token: 0x04004FE0 RID: 20448
	public float FireBallDistance = 0.25f;

	// Token: 0x04004FE1 RID: 20449
	public float AngularSpeed = 30f;

	// Token: 0x04004FE2 RID: 20450
	public float Delay;

	// Token: 0x04004FE3 RID: 20451
	private List<GameObject> _lines;

	// Token: 0x04004FE4 RID: 20452
	private float _timeCounter;
}
