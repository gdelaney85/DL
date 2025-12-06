using System;
using UnityEngine;

// Token: 0x02000AAD RID: 2733
public class MoveObjectToPoint : MonoBehaviour
{
	// Token: 0x060050DD RID: 20701 RVA: 0x00173818 File Offset: 0x00171A18
	private void Start()
	{
		this.RestartPosition();
		iTween.MoveTo(base.gameObject, iTween.Hash(new object[]
		{
			"position",
			this._startPosition + this._endPosition,
			"time",
			0.45f,
			"easetype",
			iTween.EaseType.easeOutCubic,
			"oncomplete",
			"OnRestart",
			"oncompletetarget",
			base.gameObject
		}));
	}

	// Token: 0x060050DE RID: 20702 RVA: 0x001738AC File Offset: 0x00171AAC
	private void RestartPosition()
	{
		float z = base.transform.position.z;
		base.transform.position = this.elementToPoint.transform.position;
		UIRoot uiroot = PrototypeHelper.GetUIRoot(base.transform);
		base.transform.localPosition += Vector3.right * this.offsetLocalPosition.x * (float)uiroot.manualWidth + Vector3.up * this.offsetLocalPosition.y * (float)uiroot.manualHeight;
		Vector3 position = base.transform.position;
		position.z = z;
		base.transform.position = position;
		this._startPosition = base.transform.position;
		this._endPosition = Vector3.up * 0.025f + Vector3.right * 0.05f;
	}

	// Token: 0x060050DF RID: 20703 RVA: 0x001739AC File Offset: 0x00171BAC
	private void OnRestart()
	{
		iTween.MoveTo(base.gameObject, iTween.Hash(new object[]
		{
			"position",
			this._startPosition,
			"time",
			0.45f,
			"easetype",
			iTween.EaseType.linear,
			"oncomplete",
			"OnStart",
			"oncompletetarget",
			base.gameObject
		}));
	}

	// Token: 0x060050E0 RID: 20704 RVA: 0x00173A30 File Offset: 0x00171C30
	private void OnStart()
	{
		this.RestartPosition();
		iTween.MoveTo(base.gameObject, iTween.Hash(new object[]
		{
			"position",
			this._startPosition + this._endPosition,
			"time",
			0.45f,
			"delay",
			0f,
			"easetype",
			iTween.EaseType.easeOutCubic,
			"oncomplete",
			"OnRestart",
			"oncompletetarget",
			base.gameObject
		}));
	}

	// Token: 0x04004114 RID: 16660
	private const float kTimeMovementArrow = 0.45f;

	// Token: 0x04004115 RID: 16661
	private const float kDelayMovementArrow = 0f;

	// Token: 0x04004116 RID: 16662
	public Vector3 offsetLocalPosition = Vector3.zero;

	// Token: 0x04004117 RID: 16663
	public GameObject elementToPoint;

	// Token: 0x04004118 RID: 16664
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x04004119 RID: 16665
	private Vector3 _endPosition = Vector3.zero;
}
