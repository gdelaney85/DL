using System;
using UnityEngine;

// Token: 0x02000AF1 RID: 2801
public class ZoomRotateObject : MonoBehaviour
{
	// Token: 0x060052D5 RID: 21205 RVA: 0x0017E40C File Offset: 0x0017C60C
	private void Start()
	{
		if (this.cam == null)
		{
			this.cam = Camera.main;
		}
		this._localScale = base.transform.localScale;
		this._endScale = this._localScale.x;
	}

	// Token: 0x060052D6 RID: 21206 RVA: 0x0017E458 File Offset: 0x0017C658
	private void Update()
	{
		if (TutorialManager.Instance && !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL) && !this.LockCamera)
		{
			if (this.HaveToRotate)
			{
				this.Rotate();
			}
			if (Input.touchCount == 2)
			{
				this.Zoom();
			}
			base.transform.localScale = Vector3.one * Mathf.Lerp(base.transform.localScale.x, this._endScale, 0.9f);
		}
	}

	// Token: 0x060052D7 RID: 21207 RVA: 0x0017E4EC File Offset: 0x0017C6EC
	private bool CheckPositionOnUI(Vector3 pos)
	{
		Ray ray = this.cam.ScreenPointToRay(pos);
		RaycastHit raycastHit;
		return Physics.Raycast(ray, out raycastHit) && raycastHit.collider.gameObject.layer == LayerMask.NameToLayer("GUILevel3");
	}

	// Token: 0x060052D8 RID: 21208 RVA: 0x0017E538 File Offset: 0x0017C738
	private void Rotate()
	{
		if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Moved)
		{
			if (this.CheckPositionOnUI(Input.GetTouch(0).position))
			{
				return;
			}
			base.transform.RotateY(-Input.GetTouch(0).deltaPosition.x * Time.deltaTime * this.VelocityRotation);
		}
	}

	// Token: 0x060052D9 RID: 21209 RVA: 0x0017E5B4 File Offset: 0x0017C7B4
	private void Zoom()
	{
		Touch touch = Input.GetTouch(0);
		Touch touch2 = Input.GetTouch(1);
		if (touch.phase == TouchPhase.Moved || touch2.phase == TouchPhase.Moved)
		{
			Vector2 a = touch.position - touch.deltaPosition;
			Vector2 b = touch2.position - touch2.deltaPosition;
			float magnitude = (a - b).magnitude;
			float magnitude2 = (touch.position - touch2.position).magnitude;
			float num = magnitude - magnitude2;
			this._endScale += -num * this._localScale.x * Time.deltaTime * this.VelocityScale;
			this._endScale = Mathf.Max(this.MinScale * this._localScale.x, Mathf.Min(this.MaxScale * this._localScale.x, this._endScale));
		}
	}

	// Token: 0x04004380 RID: 17280
	private const float kElasticity = 0.9f;

	// Token: 0x04004381 RID: 17281
	public float MaxScale = 1.2f;

	// Token: 0x04004382 RID: 17282
	public float MinScale = 0.8f;

	// Token: 0x04004383 RID: 17283
	public float MaxValue = 0.2f;

	// Token: 0x04004384 RID: 17284
	public float VelocityRotation = 45f;

	// Token: 0x04004385 RID: 17285
	public float VelocityScale = 0.5f;

	// Token: 0x04004386 RID: 17286
	public bool HaveToRotate = true;

	// Token: 0x04004387 RID: 17287
	private float _endScale;

	// Token: 0x04004388 RID: 17288
	private Vector3 _localScale;

	// Token: 0x04004389 RID: 17289
	public Camera cam;

	// Token: 0x0400438A RID: 17290
	public bool LockCamera;
}
