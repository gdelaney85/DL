using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000034 RID: 52
public class NcCurveAnimation : NcEffectAniBehaviour
{
	// Token: 0x060002D7 RID: 727 RVA: 0x00010590 File Offset: 0x0000E790
	public override int GetAnimationState()
	{
		if (!base.enabled || !NcEffectBehaviour.IsActive(base.gameObject))
		{
			return -1;
		}
		if (0f < this.m_fDurationTime && (this.m_fStartTime == 0f || !base.IsEndAnimation()))
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x000105E8 File Offset: 0x0000E7E8
	public override void ResetAnimation()
	{
		this.m_NcTansform.CopyToLocalTransform(base.transform);
		this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
		this.m_Transform = null;
		this.m_ChildRenderers = null;
		this.m_ChildColorNames = null;
		base.ResetAnimation();
		if (0f < this.m_fDelayTime)
		{
			this.m_Timer = null;
		}
		this.InitAnimation();
		this.UpdateAnimation(0f);
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x00010654 File Offset: 0x0000E854
	public float GetRepeatedRate()
	{
		return this.m_fElapsedRate;
	}

	// Token: 0x060002DA RID: 730 RVA: 0x0001065C File Offset: 0x0000E85C
	private void Awake()
	{
		this.m_NcTansform = new NcTransformTool(base.transform);
	}

	// Token: 0x060002DB RID: 731 RVA: 0x00010670 File Offset: 0x0000E870
	private void Start()
	{
		this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
		this.InitAnimation();
		if (0f < this.m_fDelayTime)
		{
			if (base.GetComponent<Renderer>())
			{
				base.GetComponent<Renderer>().enabled = false;
			}
		}
		else
		{
			base.InitAnimationTimer();
			this.UpdateAnimation(0f);
		}
	}

	// Token: 0x060002DC RID: 732 RVA: 0x000106D0 File Offset: 0x0000E8D0
	private void LateUpdate()
	{
		if (this.m_fStartTime == 0f)
		{
			return;
		}
		if (!base.IsStartAnimation() && this.m_fDelayTime != 0f)
		{
			if (NcEffectBehaviour.GetEngineTime() < this.m_fStartTime + this.m_fDelayTime)
			{
				return;
			}
			base.InitAnimationTimer();
			if (base.GetComponent<Renderer>())
			{
				base.GetComponent<Renderer>().enabled = true;
			}
		}
		float time = this.m_Timer.GetTime();
		float fElapsedRate = time;
		if (this.m_fDurationTime != 0f)
		{
			fElapsedRate = time / this.m_fDurationTime;
		}
		this.UpdateAnimation(fElapsedRate);
	}

	// Token: 0x060002DD RID: 733 RVA: 0x00010774 File Offset: 0x0000E974
	private void InitAnimation()
	{
		if (this.m_Transform != null)
		{
			return;
		}
		this.m_fElapsedRate = 0f;
		this.m_Transform = base.transform;
		foreach (NcCurveAnimation.NcInfoCurve ncInfoCurve in this.m_CurveInfoList)
		{
			if (ncInfoCurve.m_bEnabled)
			{
				switch (ncInfoCurve.m_ApplyType)
				{
				case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.POSITION:
					ncInfoCurve.m_OriginalValue = Vector4.zero;
					ncInfoCurve.m_BeforeValue = ncInfoCurve.m_OriginalValue;
					break;
				case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.ROTATION:
					ncInfoCurve.m_OriginalValue = Vector4.zero;
					ncInfoCurve.m_BeforeValue = ncInfoCurve.m_OriginalValue;
					break;
				case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.SCALE:
					ncInfoCurve.m_OriginalValue = this.m_Transform.localScale;
					ncInfoCurve.m_BeforeValue = ncInfoCurve.m_OriginalValue;
					break;
				case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.MATERIAL_COLOR:
					if (ncInfoCurve.m_bRecursively)
					{
						if (this.m_ChildRenderers == null)
						{
							this.m_ChildRenderers = base.transform.GetComponentsInChildren<Renderer>(true);
							this.m_ChildColorNames = new string[this.m_ChildRenderers.Length];
						}
						ncInfoCurve.m_ChildOriginalColorValues = new Vector4[this.m_ChildRenderers.Length];
						ncInfoCurve.m_ChildBeforeColorValues = new Vector4[this.m_ChildRenderers.Length];
						for (int i = 0; i < this.m_ChildRenderers.Length; i++)
						{
							Renderer renderer = this.m_ChildRenderers[i];
							this.m_ChildColorNames[i] = NcCurveAnimation.Ng_GetMaterialColorName(renderer.sharedMaterial);
							if (this.m_ChildColorNames[i] != null)
							{
								if (!this.m_bSavedOriginalValue)
								{
									ncInfoCurve.m_ChildOriginalColorValues[i] = renderer.material.GetColor(this.m_ChildColorNames[i]);
								}
								else
								{
									renderer.material.SetColor(this.m_ChildColorNames[i], ncInfoCurve.m_ChildOriginalColorValues[i]);
								}
							}
							ncInfoCurve.m_ChildBeforeColorValues[i] = Vector4.zero;
						}
					}
					else if (base.GetComponent<Renderer>() != null)
					{
						this.m_ColorName = NcCurveAnimation.Ng_GetMaterialColorName(base.GetComponent<Renderer>().sharedMaterial);
						if (this.m_ColorName != null)
						{
							if (!this.m_bSavedOriginalValue)
							{
								ncInfoCurve.m_OriginalValue = base.GetComponent<Renderer>().material.GetColor(this.m_ColorName);
							}
							else
							{
								base.GetComponent<Renderer>().material.SetColor(this.m_ColorName, ncInfoCurve.m_OriginalValue);
							}
						}
						ncInfoCurve.m_BeforeValue = Vector4.zero;
					}
					break;
				case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.TEXTUREUV:
					if (this.m_NcUvAnimation == null)
					{
						this.m_NcUvAnimation = base.GetComponent<NcUvAnimation>();
					}
					if (this.m_NcUvAnimation != null)
					{
						if (!this.m_bSavedOriginalValue)
						{
							ncInfoCurve.m_OriginalValue = new Vector4(this.m_NcUvAnimation.m_fScrollSpeedX, this.m_NcUvAnimation.m_fScrollSpeedY, 0f, 0f);
						}
						else
						{
							this.m_NcUvAnimation.m_fScrollSpeedX = ncInfoCurve.m_OriginalValue.x;
							this.m_NcUvAnimation.m_fScrollSpeedY = ncInfoCurve.m_OriginalValue.y;
						}
					}
					ncInfoCurve.m_BeforeValue = ncInfoCurve.m_OriginalValue;
					break;
				case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.MESH_COLOR:
				{
					float t = ncInfoCurve.m_AniCurve.Evaluate(0f);
					Color tarColor = Color.Lerp(ncInfoCurve.m_FromColor, ncInfoCurve.m_ToColor, t);
					if (ncInfoCurve.m_bRecursively)
					{
						this.m_ChildMeshFilters = base.transform.GetComponentsInChildren<MeshFilter>(true);
						if (this.m_ChildMeshFilters != null && this.m_ChildMeshFilters.Length >= 0)
						{
							for (int j = 0; j < this.m_ChildMeshFilters.Length; j++)
							{
								this.ChangeMeshColor(this.m_ChildMeshFilters[j], tarColor);
							}
						}
					}
					else
					{
						this.m_MainMeshFilter = base.GetComponent<MeshFilter>();
						this.ChangeMeshColor(this.m_MainMeshFilter, tarColor);
					}
					break;
				}
				}
			}
		}
		this.m_bSavedOriginalValue = true;
	}

	// Token: 0x060002DE RID: 734 RVA: 0x00010BC0 File Offset: 0x0000EDC0
	private void UpdateAnimation(float fElapsedRate)
	{
		this.m_fElapsedRate = fElapsedRate;
		foreach (NcCurveAnimation.NcInfoCurve ncInfoCurve in this.m_CurveInfoList)
		{
			if (ncInfoCurve.m_bEnabled)
			{
				float num = ncInfoCurve.m_AniCurve.Evaluate(this.m_fElapsedRate);
				if (ncInfoCurve.m_ApplyType != NcCurveAnimation.NcInfoCurve.APPLY_TYPE.MATERIAL_COLOR && ncInfoCurve.m_ApplyType != NcCurveAnimation.NcInfoCurve.APPLY_TYPE.MESH_COLOR)
				{
					num *= ncInfoCurve.m_fValueScale;
				}
				switch (ncInfoCurve.m_ApplyType)
				{
				case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.POSITION:
					if (ncInfoCurve.m_bApplyOption[3])
					{
						this.m_Transform.position += new Vector3(this.GetNextValue(ncInfoCurve, 0, num), this.GetNextValue(ncInfoCurve, 1, num), this.GetNextValue(ncInfoCurve, 2, num));
					}
					else
					{
						this.m_Transform.localPosition += new Vector3(this.GetNextValue(ncInfoCurve, 0, num), this.GetNextValue(ncInfoCurve, 1, num), this.GetNextValue(ncInfoCurve, 2, num));
					}
					break;
				case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.ROTATION:
					if (ncInfoCurve.m_bApplyOption[3])
					{
						this.m_Transform.rotation *= Quaternion.Euler(this.GetNextValue(ncInfoCurve, 0, num), this.GetNextValue(ncInfoCurve, 1, num), this.GetNextValue(ncInfoCurve, 2, num));
					}
					else
					{
						this.m_Transform.localRotation *= Quaternion.Euler(this.GetNextValue(ncInfoCurve, 0, num), this.GetNextValue(ncInfoCurve, 1, num), this.GetNextValue(ncInfoCurve, 2, num));
					}
					break;
				case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.SCALE:
					this.m_Transform.localScale += new Vector3(this.GetNextScale(ncInfoCurve, 0, num), this.GetNextScale(ncInfoCurve, 1, num), this.GetNextScale(ncInfoCurve, 2, num));
					break;
				case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.MATERIAL_COLOR:
					if (ncInfoCurve.m_bRecursively)
					{
						if (this.m_ChildColorNames != null && this.m_ChildColorNames.Length >= 0)
						{
							for (int i = 0; i < this.m_ChildColorNames.Length; i++)
							{
								if (this.m_ChildColorNames[i] != null && this.m_ChildRenderers[i] != null)
								{
									this.SetChildMaterialColor(ncInfoCurve, num, i);
								}
							}
						}
					}
					else if (base.GetComponent<Renderer>() != null && this.m_ColorName != null)
					{
						if (this.m_MainMaterial == null)
						{
							this.m_MainMaterial = base.GetComponent<Renderer>().material;
							base.AddRuntimeMaterial(this.m_MainMaterial);
						}
						Color color = ncInfoCurve.m_ToColor - ncInfoCurve.m_OriginalValue;
						Color color2 = this.m_MainMaterial.GetColor(this.m_ColorName);
						for (int j = 0; j < 4; j++)
						{
							ref Color ptr = ref color2;
							int index2;
							int index = index2 = j;
							float num2 = ptr[index2];
							color2[index] = num2 + this.GetNextValue(ncInfoCurve, j, color[j] * num);
						}
						this.m_MainMaterial.SetColor(this.m_ColorName, color2);
					}
					break;
				case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.TEXTUREUV:
					if (this.m_NcUvAnimation)
					{
						this.m_NcUvAnimation.m_fScrollSpeedX += this.GetNextValue(ncInfoCurve, 0, num);
						this.m_NcUvAnimation.m_fScrollSpeedY += this.GetNextValue(ncInfoCurve, 1, num);
					}
					break;
				case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.MESH_COLOR:
				{
					Color tarColor = Color.Lerp(ncInfoCurve.m_FromColor, ncInfoCurve.m_ToColor, num);
					if (ncInfoCurve.m_bRecursively)
					{
						if (this.m_ChildMeshFilters != null && this.m_ChildMeshFilters.Length >= 0)
						{
							for (int k = 0; k < this.m_ChildMeshFilters.Length; k++)
							{
								this.ChangeMeshColor(this.m_ChildMeshFilters[k], tarColor);
							}
						}
					}
					else
					{
						this.ChangeMeshColor(this.m_MainMeshFilter, tarColor);
					}
					break;
				}
				}
			}
		}
		if (this.m_fDurationTime != 0f && 1f < this.m_fElapsedRate)
		{
			if (!base.IsEndAnimation())
			{
				base.OnEndAnimation();
			}
			if (this.m_bAutoDestruct)
			{
				UnityEngine.Object.DestroyObject(base.gameObject);
			}
		}
	}

	// Token: 0x060002DF RID: 735 RVA: 0x00011044 File Offset: 0x0000F244
	private void ChangeMeshColor(MeshFilter mFilter, Color tarColor)
	{
		if (mFilter == null || mFilter.mesh == null)
		{
			return;
		}
		Color[] array = mFilter.mesh.colors;
		if (array.Length == 0)
		{
			array = new Color[mFilter.mesh.vertices.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Color.white;
			}
		}
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = tarColor;
		}
		mFilter.mesh.colors = array;
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x000110E8 File Offset: 0x0000F2E8
	private void SetChildMaterialColor(NcCurveAnimation.NcInfoCurve curveInfo, float fValue, int arrayIndex)
	{
		Color color = curveInfo.m_ToColor - curveInfo.m_ChildOriginalColorValues[arrayIndex];
		Color color2 = this.m_ChildRenderers[arrayIndex].material.GetColor(this.m_ChildColorNames[arrayIndex]);
		for (int i = 0; i < 4; i++)
		{
			ref Color ptr = ref color2;
			int index2;
			int index = index2 = i;
			float num = ptr[index2];
			color2[index] = num + this.GetChildNextColorValue(curveInfo, i, color[i] * fValue, arrayIndex);
		}
		this.m_ChildRenderers[arrayIndex].material.SetColor(this.m_ChildColorNames[arrayIndex], color2);
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x0001118C File Offset: 0x0000F38C
	private float GetChildNextColorValue(NcCurveAnimation.NcInfoCurve curveInfo, int nIndex, float fValue, int arrayIndex)
	{
		if (curveInfo.m_bApplyOption[nIndex])
		{
			float result = fValue - curveInfo.m_ChildBeforeColorValues[arrayIndex][nIndex];
			curveInfo.m_ChildBeforeColorValues[arrayIndex][nIndex] = fValue;
			return result;
		}
		return 0f;
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x000111D8 File Offset: 0x0000F3D8
	private float GetNextValue(NcCurveAnimation.NcInfoCurve curveInfo, int nIndex, float fValue)
	{
		if (curveInfo.m_bApplyOption[nIndex])
		{
			float result = fValue - curveInfo.m_BeforeValue[nIndex];
			curveInfo.m_BeforeValue[nIndex] = fValue;
			return result;
		}
		return 0f;
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x00011218 File Offset: 0x0000F418
	private float GetNextScale(NcCurveAnimation.NcInfoCurve curveInfo, int nIndex, float fValue)
	{
		if (curveInfo.m_bApplyOption[nIndex])
		{
			float num = curveInfo.m_OriginalValue[nIndex] * (1f + fValue);
			float result = num - curveInfo.m_BeforeValue[nIndex];
			curveInfo.m_BeforeValue[nIndex] = num;
			return result;
		}
		return 0f;
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x0001126C File Offset: 0x0000F46C
	public float GetElapsedRate()
	{
		return this.m_fElapsedRate;
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x00011274 File Offset: 0x0000F474
	public void CopyTo(NcCurveAnimation target, bool bCurveOnly)
	{
		target.m_CurveInfoList = new List<NcCurveAnimation.NcInfoCurve>();
		foreach (NcCurveAnimation.NcInfoCurve ncInfoCurve in this.m_CurveInfoList)
		{
			target.m_CurveInfoList.Add(ncInfoCurve.GetClone());
		}
		if (!bCurveOnly)
		{
			target.m_fDelayTime = this.m_fDelayTime;
			target.m_fDurationTime = this.m_fDurationTime;
		}
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x00011310 File Offset: 0x0000F510
	public void AppendTo(NcCurveAnimation target, bool bCurveOnly)
	{
		if (target.m_CurveInfoList == null)
		{
			target.m_CurveInfoList = new List<NcCurveAnimation.NcInfoCurve>();
		}
		foreach (NcCurveAnimation.NcInfoCurve ncInfoCurve in this.m_CurveInfoList)
		{
			target.m_CurveInfoList.Add(ncInfoCurve.GetClone());
		}
		if (!bCurveOnly)
		{
			target.m_fDelayTime = this.m_fDelayTime;
			target.m_fDurationTime = this.m_fDurationTime;
		}
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x000113B4 File Offset: 0x0000F5B4
	public NcCurveAnimation.NcInfoCurve GetCurveInfo(int nIndex)
	{
		if (this.m_CurveInfoList == null || nIndex < 0 || this.m_CurveInfoList.Count <= nIndex)
		{
			return null;
		}
		return this.m_CurveInfoList[nIndex];
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x000113E8 File Offset: 0x0000F5E8
	public NcCurveAnimation.NcInfoCurve GetCurveInfo(string curveName)
	{
		if (this.m_CurveInfoList == null)
		{
			return null;
		}
		foreach (NcCurveAnimation.NcInfoCurve ncInfoCurve in this.m_CurveInfoList)
		{
			if (ncInfoCurve.m_CurveName == curveName)
			{
				return ncInfoCurve;
			}
		}
		return null;
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x00011470 File Offset: 0x0000F670
	public NcCurveAnimation.NcInfoCurve SetCurveInfo(int nIndex, NcCurveAnimation.NcInfoCurve newInfo)
	{
		if (this.m_CurveInfoList == null || nIndex < 0 || this.m_CurveInfoList.Count <= nIndex)
		{
			return null;
		}
		NcCurveAnimation.NcInfoCurve result = this.m_CurveInfoList[nIndex];
		this.m_CurveInfoList[nIndex] = newInfo;
		return result;
	}

	// Token: 0x060002EA RID: 746 RVA: 0x000114C0 File Offset: 0x0000F6C0
	public int AddCurveInfo()
	{
		NcCurveAnimation.NcInfoCurve ncInfoCurve = new NcCurveAnimation.NcInfoCurve();
		ncInfoCurve.m_AniCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
		ncInfoCurve.m_ToColor = Color.white;
		ncInfoCurve.m_ToColor.w = 0f;
		if (this.m_CurveInfoList == null)
		{
			this.m_CurveInfoList = new List<NcCurveAnimation.NcInfoCurve>();
		}
		this.m_CurveInfoList.Add(ncInfoCurve);
		return this.m_CurveInfoList.Count - 1;
	}

	// Token: 0x060002EB RID: 747 RVA: 0x00011544 File Offset: 0x0000F744
	public int AddCurveInfo(NcCurveAnimation.NcInfoCurve addCurveInfo)
	{
		if (this.m_CurveInfoList == null)
		{
			this.m_CurveInfoList = new List<NcCurveAnimation.NcInfoCurve>();
		}
		this.m_CurveInfoList.Add(addCurveInfo.GetClone());
		return this.m_CurveInfoList.Count - 1;
	}

	// Token: 0x060002EC RID: 748 RVA: 0x00011588 File Offset: 0x0000F788
	public void DeleteCurveInfo(int nIndex)
	{
		if (this.m_CurveInfoList == null || nIndex < 0 || this.m_CurveInfoList.Count <= nIndex)
		{
			return;
		}
		this.m_CurveInfoList.Remove(this.m_CurveInfoList[nIndex]);
	}

	// Token: 0x060002ED RID: 749 RVA: 0x000115D4 File Offset: 0x0000F7D4
	public void ClearAllCurveInfo()
	{
		if (this.m_CurveInfoList == null)
		{
			return;
		}
		this.m_CurveInfoList.Clear();
	}

	// Token: 0x060002EE RID: 750 RVA: 0x000115F0 File Offset: 0x0000F7F0
	public int GetCurveInfoCount()
	{
		if (this.m_CurveInfoList == null)
		{
			return 0;
		}
		return this.m_CurveInfoList.Count;
	}

	// Token: 0x060002EF RID: 751 RVA: 0x0001160C File Offset: 0x0000F80C
	public void SortCurveInfo()
	{
		if (this.m_CurveInfoList == null)
		{
			return;
		}
		this.m_CurveInfoList.Sort(new NcCurveAnimation.NcComparerCurve());
		foreach (NcCurveAnimation.NcInfoCurve ncInfoCurve in this.m_CurveInfoList)
		{
			ncInfoCurve.m_nSortGroup = NcCurveAnimation.NcComparerCurve.GetSortGroup(ncInfoCurve);
		}
	}

	// Token: 0x060002F0 RID: 752 RVA: 0x00011694 File Offset: 0x0000F894
	public bool CheckInvalidOption()
	{
		bool result = false;
		for (int i = 0; i < this.m_CurveInfoList.Count; i++)
		{
			if (this.CheckInvalidOption(i))
			{
				result = true;
			}
		}
		return result;
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x000116D0 File Offset: 0x0000F8D0
	public bool CheckInvalidOption(int nSrcIndex)
	{
		NcCurveAnimation.NcInfoCurve curveInfo = this.GetCurveInfo(nSrcIndex);
		return curveInfo != null && (curveInfo.m_ApplyType != NcCurveAnimation.NcInfoCurve.APPLY_TYPE.MATERIAL_COLOR && curveInfo.m_ApplyType != NcCurveAnimation.NcInfoCurve.APPLY_TYPE.SCALE && curveInfo.m_ApplyType != NcCurveAnimation.NcInfoCurve.APPLY_TYPE.TEXTUREUV) && false;
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x00011718 File Offset: 0x0000F918
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
		this.m_fDelayTime /= fSpeedRate;
		this.m_fDurationTime /= fSpeedRate;
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x00011738 File Offset: 0x0000F938
	public override void OnSetReplayState()
	{
		base.OnSetReplayState();
		this.m_bAutoDestruct = false;
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x00011748 File Offset: 0x0000F948
	public override void OnResetReplayStage(bool bClearOldParticle)
	{
		base.OnResetReplayStage(bClearOldParticle);
		this.ResetAnimation();
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x00011758 File Offset: 0x0000F958
	public static string Ng_GetMaterialColorName(Material mat)
	{
		string[] array = new string[]
		{
			"_Color",
			"_TintColor",
			"_EmisColor"
		};
		if (mat != null)
		{
			foreach (string text in array)
			{
				if (mat.HasProperty(text))
				{
					return text;
				}
			}
		}
		return null;
	}

	// Token: 0x040003B5 RID: 949
	[SerializeField]
	public List<NcCurveAnimation.NcInfoCurve> m_CurveInfoList;

	// Token: 0x040003B6 RID: 950
	public float m_fDelayTime;

	// Token: 0x040003B7 RID: 951
	public float m_fDurationTime = 0.6f;

	// Token: 0x040003B8 RID: 952
	public bool m_bAutoDestruct = true;

	// Token: 0x040003B9 RID: 953
	protected float m_fStartTime;

	// Token: 0x040003BA RID: 954
	protected float m_fElapsedRate;

	// Token: 0x040003BB RID: 955
	protected Transform m_Transform;

	// Token: 0x040003BC RID: 956
	protected string m_ColorName;

	// Token: 0x040003BD RID: 957
	protected Material m_MainMaterial;

	// Token: 0x040003BE RID: 958
	protected string[] m_ChildColorNames;

	// Token: 0x040003BF RID: 959
	protected Renderer[] m_ChildRenderers;

	// Token: 0x040003C0 RID: 960
	protected MeshFilter m_MainMeshFilter;

	// Token: 0x040003C1 RID: 961
	protected MeshFilter[] m_ChildMeshFilters;

	// Token: 0x040003C2 RID: 962
	protected NcUvAnimation m_NcUvAnimation;

	// Token: 0x040003C3 RID: 963
	protected NcTransformTool m_NcTansform;

	// Token: 0x040003C4 RID: 964
	protected bool m_bSavedOriginalValue;

	// Token: 0x02000035 RID: 53
	private class NcComparerCurve : IComparer<NcCurveAnimation.NcInfoCurve>
	{
		// Token: 0x060002F8 RID: 760 RVA: 0x000117DC File Offset: 0x0000F9DC
		public int Compare(NcCurveAnimation.NcInfoCurve a, NcCurveAnimation.NcInfoCurve b)
		{
			float num = a.m_AniCurve.Evaluate(NcCurveAnimation.NcComparerCurve.m_fEqualRange / NcCurveAnimation.NcComparerCurve.m_fHDiv) - b.m_AniCurve.Evaluate(NcCurveAnimation.NcComparerCurve.m_fEqualRange / NcCurveAnimation.NcComparerCurve.m_fHDiv);
			if (Mathf.Abs(num) < NcCurveAnimation.NcComparerCurve.m_fEqualRange)
			{
				num = b.m_AniCurve.Evaluate(1f - NcCurveAnimation.NcComparerCurve.m_fEqualRange / NcCurveAnimation.NcComparerCurve.m_fHDiv) - a.m_AniCurve.Evaluate(1f - NcCurveAnimation.NcComparerCurve.m_fEqualRange / NcCurveAnimation.NcComparerCurve.m_fHDiv);
				if (Mathf.Abs(num) < NcCurveAnimation.NcComparerCurve.m_fEqualRange)
				{
					return 0;
				}
			}
			return (int)(num * 1000f);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0001187C File Offset: 0x0000FA7C
		public static int GetSortGroup(NcCurveAnimation.NcInfoCurve info)
		{
			float num = info.m_AniCurve.Evaluate(NcCurveAnimation.NcComparerCurve.m_fEqualRange / NcCurveAnimation.NcComparerCurve.m_fHDiv);
			if (num < -NcCurveAnimation.NcComparerCurve.m_fEqualRange)
			{
				return 1;
			}
			if (NcCurveAnimation.NcComparerCurve.m_fEqualRange < num)
			{
				return 3;
			}
			return 2;
		}

		// Token: 0x040003C5 RID: 965
		protected static float m_fEqualRange = 0.03f;

		// Token: 0x040003C6 RID: 966
		protected static float m_fHDiv = 5f;
	}

	// Token: 0x02000036 RID: 54
	[Serializable]
	public class NcInfoCurve
	{
		// Token: 0x060002FA RID: 762 RVA: 0x000118BC File Offset: 0x0000FABC
		public NcInfoCurve()
		{
			bool[] array = new bool[4];
			array[1] = true;
			this.m_bApplyOption = array;
			this.m_fValueScale = 1f;
			this.m_FromColor = Color.white;
			this.m_ToColor = Color.white;
			base..ctor();
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00011980 File Offset: 0x0000FB80
		public bool IsEnabled()
		{
			return this.m_bEnabled;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00011988 File Offset: 0x0000FB88
		public void SetEnabled(bool bEnable)
		{
			this.m_bEnabled = bEnable;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00011994 File Offset: 0x0000FB94
		public string GetCurveName()
		{
			return this.m_CurveName;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0001199C File Offset: 0x0000FB9C
		public NcCurveAnimation.NcInfoCurve GetClone()
		{
			NcCurveAnimation.NcInfoCurve ncInfoCurve = new NcCurveAnimation.NcInfoCurve();
			ncInfoCurve.m_AniCurve = new AnimationCurve(this.m_AniCurve.keys);
			ncInfoCurve.m_AniCurve.postWrapMode = this.m_AniCurve.postWrapMode;
			ncInfoCurve.m_AniCurve.preWrapMode = this.m_AniCurve.preWrapMode;
			ncInfoCurve.m_bEnabled = this.m_bEnabled;
			ncInfoCurve.m_CurveName = this.m_CurveName;
			ncInfoCurve.m_ApplyType = this.m_ApplyType;
			Array.Copy(this.m_bApplyOption, ncInfoCurve.m_bApplyOption, this.m_bApplyOption.Length);
			ncInfoCurve.m_fValueScale = this.m_fValueScale;
			ncInfoCurve.m_bRecursively = this.m_bRecursively;
			ncInfoCurve.m_FromColor = this.m_FromColor;
			ncInfoCurve.m_ToColor = this.m_ToColor;
			ncInfoCurve.m_nTag = this.m_nTag;
			ncInfoCurve.m_nSortGroup = this.m_nSortGroup;
			return ncInfoCurve;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00011A78 File Offset: 0x0000FC78
		public void CopyTo(NcCurveAnimation.NcInfoCurve target)
		{
			target.m_AniCurve = new AnimationCurve(this.m_AniCurve.keys);
			target.m_AniCurve.postWrapMode = this.m_AniCurve.postWrapMode;
			target.m_AniCurve.preWrapMode = this.m_AniCurve.preWrapMode;
			target.m_bEnabled = this.m_bEnabled;
			target.m_ApplyType = this.m_ApplyType;
			Array.Copy(this.m_bApplyOption, target.m_bApplyOption, this.m_bApplyOption.Length);
			target.m_fValueScale = this.m_fValueScale;
			target.m_bRecursively = this.m_bRecursively;
			target.m_FromColor = this.m_FromColor;
			target.m_ToColor = this.m_ToColor;
			target.m_nTag = this.m_nTag;
			target.m_nSortGroup = this.m_nSortGroup;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00011B40 File Offset: 0x0000FD40
		public int GetValueCount()
		{
			switch (this.m_ApplyType)
			{
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.POSITION:
				return 4;
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.ROTATION:
				return 4;
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.SCALE:
				return 3;
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.MATERIAL_COLOR:
				return 4;
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.TEXTUREUV:
				return 2;
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.MESH_COLOR:
				return 4;
			}
			return 0;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00011B88 File Offset: 0x0000FD88
		public string GetValueName(int nIndex)
		{
			string[] array;
			switch (this.m_ApplyType)
			{
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.POSITION:
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.ROTATION:
				array = new string[]
				{
					"X",
					"Y",
					"Z",
					"World"
				};
				goto IL_136;
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.SCALE:
				array = new string[]
				{
					"X",
					"Y",
					"Z",
					string.Empty
				};
				goto IL_136;
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.MATERIAL_COLOR:
				array = new string[]
				{
					"R",
					"G",
					"B",
					"A"
				};
				goto IL_136;
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.TEXTUREUV:
				array = new string[]
				{
					"X",
					"Y",
					string.Empty,
					string.Empty
				};
				goto IL_136;
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.MESH_COLOR:
				array = new string[]
				{
					"R",
					"G",
					"B",
					"A"
				};
				goto IL_136;
			}
			array = new string[]
			{
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty
			};
			IL_136:
			return array[nIndex];
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00011CD0 File Offset: 0x0000FED0
		public void SetDefaultValueScale()
		{
			switch (this.m_ApplyType)
			{
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.POSITION:
				this.m_fValueScale = 1f;
				break;
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.ROTATION:
				this.m_fValueScale = 360f;
				break;
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.SCALE:
				this.m_fValueScale = 1f;
				break;
			case NcCurveAnimation.NcInfoCurve.APPLY_TYPE.TEXTUREUV:
				this.m_fValueScale = 10f;
				break;
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00011D5C File Offset: 0x0000FF5C
		public Rect GetFixedDrawRange()
		{
			return new Rect(-0.2f, -1.2f, 1.4f, 2.4f);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00011D78 File Offset: 0x0000FF78
		public Rect GetVariableDrawRange()
		{
			Rect result = default(Rect);
			for (int i = 0; i < this.m_AniCurve.keys.Length; i++)
			{
				result.yMin = Mathf.Min(result.yMin, this.m_AniCurve[i].value);
				result.yMax = Mathf.Max(result.yMax, this.m_AniCurve[i].value);
			}
			int num = 20;
			for (int j = 0; j < num; j++)
			{
				float b = this.m_AniCurve.Evaluate((float)j / (float)num);
				result.yMin = Mathf.Min(result.yMin, b);
				result.yMax = Mathf.Max(result.yMax, b);
			}
			result.xMin = 0f;
			result.xMax = 1f;
			result.xMin -= result.width * 0.2f;
			result.xMax += result.width * 0.2f;
			result.yMin -= result.height * 0.2f;
			result.yMax += result.height * 0.2f;
			return result;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00011ED4 File Offset: 0x000100D4
		public Rect GetEditRange()
		{
			return new Rect(0f, -1f, 1f, 2f);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00011EF0 File Offset: 0x000100F0
		public void NormalizeCurveTime()
		{
			int i = 0;
			while (i < this.m_AniCurve.keys.Length)
			{
				Keyframe keyframe = this.m_AniCurve[i];
				float a = Mathf.Max(0f, keyframe.time);
				float num = Mathf.Min(1f, Mathf.Max(a, keyframe.time));
				if (num != keyframe.time)
				{
					Keyframe key = new Keyframe(num, keyframe.value, keyframe.inTangent, keyframe.outTangent);
					this.m_AniCurve.RemoveKey(i);
					i = 0;
					this.m_AniCurve.AddKey(key);
				}
				else
				{
					i++;
				}
			}
		}

		// Token: 0x040003C7 RID: 967
		protected const float m_fOverDraw = 0.2f;

		// Token: 0x040003C8 RID: 968
		public bool m_bEnabled = true;

		// Token: 0x040003C9 RID: 969
		public string m_CurveName = string.Empty;

		// Token: 0x040003CA RID: 970
		public AnimationCurve m_AniCurve = new AnimationCurve();

		// Token: 0x040003CB RID: 971
		public static string[] m_TypeName = new string[]
		{
			"None",
			"Position",
			"Rotation",
			"Scale",
			"MaterialColor",
			"TextureUV",
			"MeshColor"
		};

		// Token: 0x040003CC RID: 972
		public NcCurveAnimation.NcInfoCurve.APPLY_TYPE m_ApplyType = NcCurveAnimation.NcInfoCurve.APPLY_TYPE.POSITION;

		// Token: 0x040003CD RID: 973
		public bool[] m_bApplyOption;

		// Token: 0x040003CE RID: 974
		public bool m_bRecursively;

		// Token: 0x040003CF RID: 975
		public float m_fValueScale;

		// Token: 0x040003D0 RID: 976
		public Vector4 m_FromColor;

		// Token: 0x040003D1 RID: 977
		public Vector4 m_ToColor;

		// Token: 0x040003D2 RID: 978
		public int m_nTag;

		// Token: 0x040003D3 RID: 979
		public int m_nSortGroup;

		// Token: 0x040003D4 RID: 980
		public Vector4 m_OriginalValue;

		// Token: 0x040003D5 RID: 981
		public Vector4 m_BeforeValue;

		// Token: 0x040003D6 RID: 982
		public Vector4[] m_ChildOriginalColorValues;

		// Token: 0x040003D7 RID: 983
		public Vector4[] m_ChildBeforeColorValues;

		// Token: 0x02000037 RID: 55
		public enum APPLY_TYPE
		{
			// Token: 0x040003D9 RID: 985
			NONE,
			// Token: 0x040003DA RID: 986
			POSITION,
			// Token: 0x040003DB RID: 987
			ROTATION,
			// Token: 0x040003DC RID: 988
			SCALE,
			// Token: 0x040003DD RID: 989
			MATERIAL_COLOR,
			// Token: 0x040003DE RID: 990
			TEXTUREUV,
			// Token: 0x040003DF RID: 991
			MESH_COLOR
		}
	}
}
