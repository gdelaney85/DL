using System;
using UnityEngine;

// Token: 0x02000056 RID: 86
public class NcTransformTool
{
	// Token: 0x060003FE RID: 1022 RVA: 0x000186D0 File Offset: 0x000168D0
	public NcTransformTool()
	{
		this.m_vecPos = default(Vector3);
		this.m_vecRot = default(Quaternion);
		this.m_vecRotHint = default(Vector3);
		this.m_vecScale = new Vector3(1f, 1f, 1f);
	}

	// Token: 0x060003FF RID: 1023 RVA: 0x0001872C File Offset: 0x0001692C
	public NcTransformTool(Transform val)
	{
		this.SetLocalTransform(val);
	}

	// Token: 0x06000400 RID: 1024 RVA: 0x0001873C File Offset: 0x0001693C
	public static Vector3 GetZeroVector()
	{
		return Vector3.zero;
	}

	// Token: 0x06000401 RID: 1025 RVA: 0x00018744 File Offset: 0x00016944
	public static Vector3 GetUnitVector()
	{
		return new Vector3(1f, 1f, 1f);
	}

	// Token: 0x06000402 RID: 1026 RVA: 0x0001875C File Offset: 0x0001695C
	public static Quaternion GetIdenQuaternion()
	{
		return Quaternion.identity;
	}

	// Token: 0x06000403 RID: 1027 RVA: 0x00018764 File Offset: 0x00016964
	public static void InitLocalTransform(Transform dst)
	{
		dst.localPosition = NcTransformTool.GetZeroVector();
		dst.localRotation = NcTransformTool.GetIdenQuaternion();
		dst.localScale = NcTransformTool.GetUnitVector();
	}

	// Token: 0x06000404 RID: 1028 RVA: 0x00018794 File Offset: 0x00016994
	public static void InitWorldTransform(Transform dst)
	{
		dst.position = NcTransformTool.GetZeroVector();
		dst.rotation = NcTransformTool.GetIdenQuaternion();
		NcTransformTool.InitWorldScale(dst);
	}

	// Token: 0x06000405 RID: 1029 RVA: 0x000187B4 File Offset: 0x000169B4
	public static void InitWorldScale(Transform dst)
	{
		dst.localScale = NcTransformTool.GetUnitVector();
		dst.localScale = new Vector3((dst.lossyScale.x != 0f) ? (1f / dst.lossyScale.x) : 1f, (dst.lossyScale.y != 0f) ? (1f / dst.lossyScale.y) : 1f, (dst.lossyScale.z != 0f) ? (1f / dst.lossyScale.z) : 1f);
	}

	// Token: 0x06000406 RID: 1030 RVA: 0x0001887C File Offset: 0x00016A7C
	public static void CopyLocalTransform(Transform src, Transform dst)
	{
		dst.localPosition = src.localPosition;
		dst.localRotation = src.localRotation;
		dst.localScale = src.localScale;
	}

	// Token: 0x06000407 RID: 1031 RVA: 0x000188B0 File Offset: 0x00016AB0
	public static void CopyLossyToLocalScale(Vector3 srcLossyScale, Transform dst)
	{
		dst.localScale = NcTransformTool.GetUnitVector();
		dst.localScale = new Vector3((dst.lossyScale.x != 0f) ? (srcLossyScale.x / dst.lossyScale.x) : srcLossyScale.x, (dst.lossyScale.y != 0f) ? (srcLossyScale.y / dst.lossyScale.y) : srcLossyScale.y, (dst.lossyScale.z != 0f) ? (srcLossyScale.z / dst.lossyScale.z) : srcLossyScale.z);
	}

	// Token: 0x06000408 RID: 1032 RVA: 0x00018984 File Offset: 0x00016B84
	public void CopyToLocalTransform(Transform dst)
	{
		dst.localPosition = this.m_vecPos;
		dst.localRotation = this.m_vecRot;
		dst.localScale = this.m_vecScale;
	}

	// Token: 0x06000409 RID: 1033 RVA: 0x000189B8 File Offset: 0x00016BB8
	public void CopyToTransform(Transform dst)
	{
		dst.position = this.m_vecPos;
		dst.rotation = this.m_vecRot;
		NcTransformTool.CopyLossyToLocalScale(this.m_vecScale, dst);
	}

	// Token: 0x0600040A RID: 1034 RVA: 0x000189EC File Offset: 0x00016BEC
	public void AddLocalTransform(Transform val)
	{
		this.m_vecPos += val.localPosition;
		this.m_vecRot = Quaternion.Euler(this.m_vecRot.eulerAngles + val.localRotation.eulerAngles);
		this.m_vecScale = Vector3.Scale(this.m_vecScale, val.localScale);
	}

	// Token: 0x0600040B RID: 1035 RVA: 0x00018A50 File Offset: 0x00016C50
	public void SetLocalTransform(Transform val)
	{
		this.m_vecPos = val.localPosition;
		this.m_vecRot = val.localRotation;
		this.m_vecScale = val.localScale;
	}

	// Token: 0x0600040C RID: 1036 RVA: 0x00018A84 File Offset: 0x00016C84
	public bool IsLocalEquals(Transform val)
	{
		return !(this.m_vecPos != val.localPosition) && !(this.m_vecRot != val.localRotation) && !(this.m_vecScale != val.localScale);
	}

	// Token: 0x0600040D RID: 1037 RVA: 0x00018ADC File Offset: 0x00016CDC
	public void AddTransform(Transform val)
	{
		this.m_vecPos += val.position;
		this.m_vecRot = Quaternion.Euler(this.m_vecRot.eulerAngles + val.rotation.eulerAngles);
		this.m_vecScale = Vector3.Scale(this.m_vecScale, val.lossyScale);
	}

	// Token: 0x0600040E RID: 1038 RVA: 0x00018B40 File Offset: 0x00016D40
	public void SetTransform(Transform val)
	{
		this.m_vecPos = val.position;
		this.m_vecRot = val.rotation;
		this.m_vecScale = val.lossyScale;
	}

	// Token: 0x0600040F RID: 1039 RVA: 0x00018B74 File Offset: 0x00016D74
	public bool IsEquals(Transform val)
	{
		return !(this.m_vecPos != val.position) && !(this.m_vecRot != val.rotation) && !(this.m_vecScale != val.lossyScale);
	}

	// Token: 0x06000410 RID: 1040 RVA: 0x00018BCC File Offset: 0x00016DCC
	public void SetTransform(NcTransformTool val)
	{
		this.m_vecPos = val.m_vecPos;
		this.m_vecRot = val.m_vecRot;
		this.m_vecScale = val.m_vecScale;
	}

	// Token: 0x06000411 RID: 1041 RVA: 0x00018C00 File Offset: 0x00016E00
	public static float GetTransformScaleMeanValue(Transform srcTrans)
	{
		return (srcTrans.lossyScale.x + srcTrans.lossyScale.y + srcTrans.lossyScale.z) / 3f;
	}

	// Token: 0x06000412 RID: 1042 RVA: 0x00018C40 File Offset: 0x00016E40
	public static Vector3 GetTransformScaleMeanVector(Transform srcTrans)
	{
		float transformScaleMeanValue = NcTransformTool.GetTransformScaleMeanValue(srcTrans);
		return new Vector3(transformScaleMeanValue, transformScaleMeanValue, transformScaleMeanValue);
	}

	// Token: 0x04000526 RID: 1318
	public Vector3 m_vecPos;

	// Token: 0x04000527 RID: 1319
	public Quaternion m_vecRot;

	// Token: 0x04000528 RID: 1320
	public Vector3 m_vecRotHint;

	// Token: 0x04000529 RID: 1321
	public Vector3 m_vecScale;
}
