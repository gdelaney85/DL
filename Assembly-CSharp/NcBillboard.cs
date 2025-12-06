using System;
using UnityEngine;

// Token: 0x02000030 RID: 48
public class NcBillboard : NcEffectBehaviour
{
	// Token: 0x060002D1 RID: 721 RVA: 0x0001025C File Offset: 0x0000E45C
	private void Awake()
	{
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x00010260 File Offset: 0x0000E460
	private void OnEnable()
	{
		this.UpdateBillboard();
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x00010268 File Offset: 0x0000E468
	public void UpdateBillboard()
	{
		this.m_fRndValue = UnityEngine.Random.Range(0f, 360f);
		if (base.enabled)
		{
			this.Update();
		}
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x0001029C File Offset: 0x0000E49C
	private void Start()
	{
		this.m_qOiginal = base.transform.rotation;
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x000102B0 File Offset: 0x0000E4B0
	private void Update()
	{
		if (Camera.main == null)
		{
			return;
		}
		Vector3 worldUp;
		if (this.m_bFixedObjectUp)
		{
			worldUp = base.transform.up;
		}
		else
		{
			worldUp = Camera.main.transform.rotation * Vector3.up;
		}
		if (this.m_bCameraLookAt)
		{
			base.transform.LookAt(Camera.main.transform, worldUp);
		}
		else
		{
			base.transform.LookAt(base.transform.position + Camera.main.transform.rotation * Vector3.back, worldUp);
		}
		switch (this.m_FrontAxis)
		{
		case NcBillboard.AXIS_TYPE.AXIS_BACK:
			base.transform.Rotate(base.transform.up, 180f, Space.World);
			break;
		case NcBillboard.AXIS_TYPE.AXIS_RIGHT:
			base.transform.Rotate(base.transform.up, 270f, Space.World);
			break;
		case NcBillboard.AXIS_TYPE.AXIS_LEFT:
			base.transform.Rotate(base.transform.up, 90f, Space.World);
			break;
		case NcBillboard.AXIS_TYPE.AXIS_UP:
			base.transform.Rotate(base.transform.right, 90f, Space.World);
			break;
		case NcBillboard.AXIS_TYPE.AXIS_DOWN:
			base.transform.Rotate(base.transform.right, 270f, Space.World);
			break;
		}
		if (this.m_bFixedStand)
		{
			base.transform.rotation = Quaternion.Euler(new Vector3(0f, base.transform.rotation.eulerAngles.y, base.transform.rotation.eulerAngles.z));
		}
		if (this.m_RatationMode == NcBillboard.ROTATION.RND)
		{
			base.transform.localRotation *= Quaternion.Euler((this.m_RatationAxis != NcBillboard.AXIS.X) ? 0f : this.m_fRndValue, (this.m_RatationAxis != NcBillboard.AXIS.Y) ? 0f : this.m_fRndValue, (this.m_RatationAxis != NcBillboard.AXIS.Z) ? 0f : this.m_fRndValue);
		}
		if (this.m_RatationMode == NcBillboard.ROTATION.ROTATE)
		{
			float num = NcEffectBehaviour.GetEngineDeltaTime() * this.m_fRotationValue;
			base.transform.Rotate((this.m_RatationAxis != NcBillboard.AXIS.X) ? 0f : num, (this.m_RatationAxis != NcBillboard.AXIS.Y) ? 0f : num, (this.m_RatationAxis != NcBillboard.AXIS.Z) ? 0f : num, Space.Self);
		}
	}

	// Token: 0x0400039C RID: 924
	public bool m_bCameraLookAt;

	// Token: 0x0400039D RID: 925
	public bool m_bFixedObjectUp;

	// Token: 0x0400039E RID: 926
	public bool m_bFixedStand;

	// Token: 0x0400039F RID: 927
	public NcBillboard.AXIS_TYPE m_FrontAxis;

	// Token: 0x040003A0 RID: 928
	public NcBillboard.ROTATION m_RatationMode;

	// Token: 0x040003A1 RID: 929
	public NcBillboard.AXIS m_RatationAxis = NcBillboard.AXIS.Z;

	// Token: 0x040003A2 RID: 930
	public float m_fRotationValue = 180f;

	// Token: 0x040003A3 RID: 931
	protected float m_fRndValue;

	// Token: 0x040003A4 RID: 932
	protected float m_fTotalRotationValue;

	// Token: 0x040003A5 RID: 933
	protected Quaternion m_qOiginal;

	// Token: 0x02000031 RID: 49
	public enum AXIS_TYPE
	{
		// Token: 0x040003A7 RID: 935
		AXIS_FORWARD,
		// Token: 0x040003A8 RID: 936
		AXIS_BACK,
		// Token: 0x040003A9 RID: 937
		AXIS_RIGHT,
		// Token: 0x040003AA RID: 938
		AXIS_LEFT,
		// Token: 0x040003AB RID: 939
		AXIS_UP,
		// Token: 0x040003AC RID: 940
		AXIS_DOWN
	}

	// Token: 0x02000032 RID: 50
	public enum ROTATION
	{
		// Token: 0x040003AE RID: 942
		NONE,
		// Token: 0x040003AF RID: 943
		RND,
		// Token: 0x040003B0 RID: 944
		ROTATE
	}

	// Token: 0x02000033 RID: 51
	public enum AXIS
	{
		// Token: 0x040003B2 RID: 946
		X,
		// Token: 0x040003B3 RID: 947
		Y,
		// Token: 0x040003B4 RID: 948
		Z
	}
}
