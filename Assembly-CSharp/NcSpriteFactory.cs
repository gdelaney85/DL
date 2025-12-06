using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200004C RID: 76
public class NcSpriteFactory : NcEffectBehaviour
{
	// Token: 0x060003B9 RID: 953 RVA: 0x00016A04 File Offset: 0x00014C04
	public bool IsUnused(int nNodeIndex)
	{
		return this.m_SpriteList[nNodeIndex].IsUnused() || nNodeIndex < this.m_nBuildStartIndex;
	}

	// Token: 0x060003BA RID: 954 RVA: 0x00016A34 File Offset: 0x00014C34
	public NcSpriteFactory.NcSpriteNode GetSpriteNode(int nIndex)
	{
		if (this.m_SpriteList == null || nIndex < 0 || this.m_SpriteList.Count <= nIndex)
		{
			return null;
		}
		return this.m_SpriteList[nIndex];
	}

	// Token: 0x060003BB RID: 955 RVA: 0x00016A68 File Offset: 0x00014C68
	public NcSpriteFactory.NcSpriteNode GetSpriteNode(string spriteName)
	{
		if (this.m_SpriteList == null)
		{
			return null;
		}
		foreach (NcSpriteFactory.NcSpriteNode ncSpriteNode in this.m_SpriteList)
		{
			if (ncSpriteNode.m_SpriteName == spriteName)
			{
				return ncSpriteNode;
			}
		}
		return null;
	}

	// Token: 0x060003BC RID: 956 RVA: 0x00016AF0 File Offset: 0x00014CF0
	public int GetSpriteNodeIndex(string spriteName)
	{
		if (this.m_SpriteList == null)
		{
			return -1;
		}
		for (int i = 0; i < this.m_SpriteList.Count; i++)
		{
			if (this.m_SpriteList[i].m_SpriteName == spriteName)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060003BD RID: 957 RVA: 0x00016B48 File Offset: 0x00014D48
	public NcSpriteFactory.NcSpriteNode SetSpriteNode(int nIndex, NcSpriteFactory.NcSpriteNode newInfo)
	{
		if (this.m_SpriteList == null || nIndex < 0 || this.m_SpriteList.Count <= nIndex)
		{
			return null;
		}
		NcSpriteFactory.NcSpriteNode result = this.m_SpriteList[nIndex];
		this.m_SpriteList[nIndex] = newInfo;
		return result;
	}

	// Token: 0x060003BE RID: 958 RVA: 0x00016B98 File Offset: 0x00014D98
	public int AddSpriteNode()
	{
		NcSpriteFactory.NcSpriteNode item = new NcSpriteFactory.NcSpriteNode();
		if (this.m_SpriteList == null)
		{
			this.m_SpriteList = new List<NcSpriteFactory.NcSpriteNode>();
		}
		this.m_SpriteList.Add(item);
		return this.m_SpriteList.Count - 1;
	}

	// Token: 0x060003BF RID: 959 RVA: 0x00016BDC File Offset: 0x00014DDC
	public int AddSpriteNode(NcSpriteFactory.NcSpriteNode addSpriteNode)
	{
		if (this.m_SpriteList == null)
		{
			this.m_SpriteList = new List<NcSpriteFactory.NcSpriteNode>();
		}
		this.m_SpriteList.Add(addSpriteNode.GetClone());
		this.m_bNeedRebuild = true;
		return this.m_SpriteList.Count - 1;
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x00016C24 File Offset: 0x00014E24
	public void DeleteSpriteNode(int nIndex)
	{
		if (this.m_SpriteList == null || nIndex < 0 || this.m_SpriteList.Count <= nIndex)
		{
			return;
		}
		this.m_bNeedRebuild = true;
		this.m_SpriteList.Remove(this.m_SpriteList[nIndex]);
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x00016C74 File Offset: 0x00014E74
	public void MoveSpriteNode(int nSrcIndex, int nTarIndex)
	{
		NcSpriteFactory.NcSpriteNode item = this.m_SpriteList[nSrcIndex];
		this.m_SpriteList.Remove(item);
		this.m_SpriteList.Insert(nTarIndex, item);
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x00016CA8 File Offset: 0x00014EA8
	public void ClearAllSpriteNode()
	{
		if (this.m_SpriteList == null)
		{
			return;
		}
		this.m_bNeedRebuild = true;
		this.m_SpriteList.Clear();
	}

	// Token: 0x060003C3 RID: 963 RVA: 0x00016CC8 File Offset: 0x00014EC8
	public int GetSpriteNodeCount()
	{
		if (this.m_SpriteList == null)
		{
			return 0;
		}
		return this.m_SpriteList.Count;
	}

	// Token: 0x060003C4 RID: 964 RVA: 0x00016CE4 File Offset: 0x00014EE4
	public NcSpriteFactory.NcSpriteNode GetCurrentSpriteNode()
	{
		if (this.m_SpriteList == null || this.m_SpriteList.Count <= this.m_nCurrentIndex)
		{
			return null;
		}
		return this.m_SpriteList[this.m_nCurrentIndex];
	}

	// Token: 0x060003C5 RID: 965 RVA: 0x00016D28 File Offset: 0x00014F28
	public Rect GetSpriteUvRect(int nStriteIndex, int nFrameIndex)
	{
		if (this.m_SpriteList.Count <= nStriteIndex || this.m_SpriteList[nStriteIndex].m_FrameInfos == null || this.m_SpriteList[nStriteIndex].m_FrameInfos.Length <= nFrameIndex)
		{
			return new Rect(0f, 0f, 0f, 0f);
		}
		return this.m_SpriteList[nStriteIndex].m_FrameInfos[nFrameIndex].m_TextureUvOffset;
	}

	// Token: 0x060003C6 RID: 966 RVA: 0x00016DA8 File Offset: 0x00014FA8
	public bool IsValidFactory()
	{
		return !this.m_bNeedRebuild;
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x00016DB8 File Offset: 0x00014FB8
	private void Awake()
	{
		this.m_bbInstance = true;
	}

	// Token: 0x060003C8 RID: 968 RVA: 0x00016DC4 File Offset: 0x00014FC4
	public NcEffectBehaviour SetSprite(int nNodeIndex)
	{
		return this.SetSprite(nNodeIndex, true);
	}

	// Token: 0x060003C9 RID: 969 RVA: 0x00016DD0 File Offset: 0x00014FD0
	public NcEffectBehaviour SetSprite(string spriteName)
	{
		if (this.m_SpriteList == null)
		{
			return null;
		}
		int num = 0;
		foreach (NcSpriteFactory.NcSpriteNode ncSpriteNode in this.m_SpriteList)
		{
			if (ncSpriteNode.m_SpriteName == spriteName)
			{
				return this.SetSprite(num, true);
			}
			num++;
		}
		return null;
	}

	// Token: 0x060003CA RID: 970 RVA: 0x00016E64 File Offset: 0x00015064
	public NcEffectBehaviour SetSprite(int nNodeIndex, bool bRunImmediate)
	{
		if (this.m_SpriteList == null || nNodeIndex < 0 || this.m_SpriteList.Count <= nNodeIndex)
		{
			return null;
		}
		if (bRunImmediate)
		{
			this.OnChangingSprite(this.m_nCurrentIndex, nNodeIndex);
		}
		this.m_nCurrentIndex = nNodeIndex;
		NcSpriteAnimation component = base.GetComponent<NcSpriteAnimation>();
		if (component != null)
		{
			component.SetSpriteFactoryIndex(nNodeIndex, false);
			if (bRunImmediate)
			{
				component.ResetAnimation();
			}
		}
		NcSpriteTexture component2 = base.GetComponent<NcSpriteTexture>();
		if (component2 != null)
		{
			component2.SetSpriteFactoryIndex(nNodeIndex, -1, false);
			if (bRunImmediate)
			{
				this.CreateEffectObject();
			}
		}
		if (component != null)
		{
			return component;
		}
		if (component != null)
		{
			return component2;
		}
		return null;
	}

	// Token: 0x060003CB RID: 971 RVA: 0x00016F1C File Offset: 0x0001511C
	public int GetCurrentSpriteIndex()
	{
		return this.m_nCurrentIndex;
	}

	// Token: 0x060003CC RID: 972 RVA: 0x00016F24 File Offset: 0x00015124
	public bool IsEndSprite()
	{
		return this.m_SpriteList == null || this.m_nCurrentIndex < 0 || this.m_SpriteList.Count <= this.m_nCurrentIndex || (this.IsUnused(this.m_nCurrentIndex) || this.m_SpriteList[this.m_nCurrentIndex].IsEmptyTexture()) || this.m_bEndSprite;
	}

	// Token: 0x060003CD RID: 973 RVA: 0x00016F94 File Offset: 0x00015194
	private void CreateEffectObject()
	{
		if (!this.m_bbInstance)
		{
			return;
		}
		if (!this.m_bShowEffect)
		{
			return;
		}
		this.DestroyEffectObject();
		if (base.transform.parent != null)
		{
			base.transform.parent.SendMessage("OnSpriteListEffectFrame", this.m_SpriteList[this.m_nCurrentIndex], SendMessageOptions.DontRequireReceiver);
		}
		if (this.m_SpriteList[this.m_nCurrentIndex].m_bEffectInstantiate)
		{
			this.m_CurrentEffect = this.CreateSpriteEffect(this.m_nCurrentIndex, base.transform);
			if (base.transform.parent != null)
			{
				base.transform.parent.SendMessage("OnSpriteListEffectInstance", this.m_CurrentEffect, SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	// Token: 0x060003CE RID: 974 RVA: 0x00017064 File Offset: 0x00015264
	public GameObject CreateSpriteEffect(int nSrcSpriteIndex, Transform parentTrans)
	{
		GameObject gameObject = null;
		if (this.m_SpriteList[nSrcSpriteIndex].m_EffectPrefab != null)
		{
			gameObject = base.CreateGameObject("Effect_" + this.m_SpriteList[nSrcSpriteIndex].m_EffectPrefab.name);
			if (gameObject == null)
			{
				return null;
			}
			base.ChangeParent(parentTrans, gameObject.transform, true, null);
			NcAttachPrefab ncAttachPrefab = gameObject.AddComponent<NcAttachPrefab>();
			ncAttachPrefab.m_AttachPrefab = this.m_SpriteList[nSrcSpriteIndex].m_EffectPrefab;
			ncAttachPrefab.m_fPrefabSpeed = this.m_SpriteList[nSrcSpriteIndex].m_fEffectSpeed;
			ncAttachPrefab.m_bDetachParent = this.m_SpriteList[nSrcSpriteIndex].m_bEffectDetach;
			ncAttachPrefab.UpdateImmediately();
			gameObject.transform.localScale *= this.m_SpriteList[nSrcSpriteIndex].m_fEffectScale;
			gameObject.transform.localPosition += this.m_SpriteList[nSrcSpriteIndex].m_EffectPos;
			gameObject.transform.localRotation *= Quaternion.Euler(this.m_SpriteList[nSrcSpriteIndex].m_EffectRot);
		}
		return gameObject;
	}

	// Token: 0x060003CF RID: 975 RVA: 0x000171A0 File Offset: 0x000153A0
	private void DestroyEffectObject()
	{
		if (this.m_CurrentEffect != null)
		{
			UnityEngine.Object.Destroy(this.m_CurrentEffect);
		}
		this.m_CurrentEffect = null;
	}

	// Token: 0x060003D0 RID: 976 RVA: 0x000171C8 File Offset: 0x000153C8
	private void CreateSoundObject(NcSpriteFactory.NcSpriteNode ncSpriteNode)
	{
		if (!this.m_bShowEffect)
		{
			return;
		}
		if (ncSpriteNode.m_AudioClip != null)
		{
			if (this.m_CurrentSound == null)
			{
				this.m_CurrentSound = base.gameObject.AddComponent<NcAttachSound>();
			}
			this.m_CurrentSound.m_AudioClip = ncSpriteNode.m_AudioClip;
			this.m_CurrentSound.m_bLoop = ncSpriteNode.m_bSoundLoop;
			this.m_CurrentSound.m_fVolume = ncSpriteNode.m_fSoundVolume;
			this.m_CurrentSound.m_fPitch = ncSpriteNode.m_fSoundPitch;
			this.m_CurrentSound.enabled = true;
			this.m_CurrentSound.Replay();
		}
	}

	// Token: 0x060003D1 RID: 977 RVA: 0x00017270 File Offset: 0x00015470
	public void OnChangingSprite(int nOldNodeIndex, int nNewNodeIndex)
	{
		this.m_bEndSprite = false;
		this.DestroyEffectObject();
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x00017280 File Offset: 0x00015480
	public void OnAnimationStartFrame(NcSpriteAnimation spriteCom)
	{
	}

	// Token: 0x060003D3 RID: 979 RVA: 0x00017284 File Offset: 0x00015484
	public void OnAnimationChangingFrame(NcSpriteAnimation spriteCom, int nOldIndex, int nNewIndex, int nLoopCount)
	{
		if (this.m_SpriteList.Count <= this.m_nCurrentIndex)
		{
			return;
		}
		if (this.m_SpriteList[this.m_nCurrentIndex].m_EffectPrefab != null && (nOldIndex < this.m_SpriteList[this.m_nCurrentIndex].m_nEffectFrame || nNewIndex <= nOldIndex) && this.m_SpriteList[this.m_nCurrentIndex].m_nEffectFrame <= nNewIndex && (nLoopCount == 0 || !this.m_SpriteList[this.m_nCurrentIndex].m_bEffectOnlyFirst))
		{
			this.CreateEffectObject();
		}
		if (this.m_SpriteList[this.m_nCurrentIndex].m_AudioClip != null && (nOldIndex < this.m_SpriteList[this.m_nCurrentIndex].m_nSoundFrame || nNewIndex <= nOldIndex) && this.m_SpriteList[this.m_nCurrentIndex].m_nSoundFrame <= nNewIndex && (nLoopCount == 0 || !this.m_SpriteList[this.m_nCurrentIndex].m_bSoundOnlyFirst))
		{
			this.CreateSoundObject(this.m_SpriteList[this.m_nCurrentIndex]);
		}
	}

	// Token: 0x060003D4 RID: 980 RVA: 0x000173CC File Offset: 0x000155CC
	public bool OnAnimationLastFrame(NcSpriteAnimation spriteCom, int nLoopCount)
	{
		if (this.m_SpriteList.Count <= this.m_nCurrentIndex)
		{
			return false;
		}
		this.m_bEndSprite = true;
		if (this.m_bSequenceMode)
		{
			if (this.m_nCurrentIndex < this.GetSpriteNodeCount() - 1)
			{
				if (((!this.m_SpriteList[this.m_nCurrentIndex].m_bLoop) ? 1 : 3) == nLoopCount)
				{
					this.SetSprite(this.m_nCurrentIndex + 1);
					return true;
				}
			}
			else
			{
				this.SetSprite(0);
			}
		}
		else
		{
			NcSpriteAnimation ncSpriteAnimation = this.SetSprite(this.m_SpriteList[this.m_nCurrentIndex].m_nNextSpriteIndex) as NcSpriteAnimation;
			if (ncSpriteAnimation != null)
			{
				ncSpriteAnimation.ResetAnimation();
				return true;
			}
		}
		return false;
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x00017498 File Offset: 0x00015698
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x0001749C File Offset: 0x0001569C
	public static void CreatePlane(MeshFilter meshFilter, float fUvScale, NcSpriteFactory.NcFrameInfo ncSpriteFrameInfo, bool bTrimCenterAlign, NcSpriteFactory.ALIGN_TYPE alignType, NcSpriteFactory.MESH_TYPE m_MeshType, float fHShowRate)
	{
		Vector2 vector = new Vector2(fUvScale * ncSpriteFrameInfo.m_FrameScale.x, fUvScale * ncSpriteFrameInfo.m_FrameScale.y);
		float num = (alignType != NcSpriteFactory.ALIGN_TYPE.BOTTOM) ? ((alignType != NcSpriteFactory.ALIGN_TYPE.TOP) ? 0f : (-1f * vector.y)) : (1f * vector.y);
		float num2 = (alignType != NcSpriteFactory.ALIGN_TYPE.LEFTCENTER) ? ((alignType != NcSpriteFactory.ALIGN_TYPE.RIGHTCENTER) ? 0f : (-1f * vector.x)) : (1f * vector.x);
		Rect frameUvOffset = ncSpriteFrameInfo.m_FrameUvOffset;
		if (bTrimCenterAlign)
		{
			frameUvOffset.center = Vector2.zero;
		}
		Vector3[] array = new Vector3[4];
		if (alignType == NcSpriteFactory.ALIGN_TYPE.LEFTCENTER && 0f < fHShowRate)
		{
			array[0] = new Vector3(frameUvOffset.xMax * vector.x * fHShowRate + num2 * fHShowRate, frameUvOffset.yMax * vector.y + num);
			array[1] = new Vector3(frameUvOffset.xMax * vector.x * fHShowRate + num2 * fHShowRate, frameUvOffset.yMin * vector.y + num);
		}
		else
		{
			array[0] = new Vector3(frameUvOffset.xMax * vector.x + num2, frameUvOffset.yMax * vector.y + num);
			array[1] = new Vector3(frameUvOffset.xMax * vector.x + num2, frameUvOffset.yMin * vector.y + num);
		}
		array[2] = new Vector3(frameUvOffset.xMin * vector.x + num2, frameUvOffset.yMin * vector.y + num);
		array[3] = new Vector3(frameUvOffset.xMin * vector.x + num2, frameUvOffset.yMax * vector.y + num);
		Color[] colors = new Color[]
		{
			Color.white,
			Color.white,
			Color.white,
			Color.white
		};
		Vector3[] normals = new Vector3[]
		{
			new Vector3(0f, 0f, -1f),
			new Vector3(0f, 0f, -1f),
			new Vector3(0f, 0f, -1f),
			new Vector3(0f, 0f, -1f)
		};
		Vector4[] tangents = new Vector4[]
		{
			new Vector4(1f, 0f, 0f, -1f),
			new Vector4(1f, 0f, 0f, -1f),
			new Vector4(1f, 0f, 0f, -1f),
			new Vector4(1f, 0f, 0f, -1f)
		};
		int[] triangles;
		if (m_MeshType == NcSpriteFactory.MESH_TYPE.BuiltIn_Plane)
		{
			triangles = new int[]
			{
				1,
				2,
				0,
				0,
				2,
				3
			};
		}
		else
		{
			triangles = new int[]
			{
				1,
				2,
				0,
				0,
				2,
				3,
				1,
				0,
				3,
				3,
				2,
				1
			};
		}
		Vector2[] array2 = new Vector2[4];
		float x = 1f;
		if (alignType == NcSpriteFactory.ALIGN_TYPE.LEFTCENTER && 0f < fHShowRate)
		{
			x = fHShowRate;
		}
		array2[0] = new Vector2(x, 1f);
		array2[1] = new Vector2(x, 0f);
		array2[2] = new Vector2(0f, 0f);
		array2[3] = new Vector2(0f, 1f);
		meshFilter.mesh.Clear();
		meshFilter.mesh.vertices = array;
		meshFilter.mesh.colors = colors;
		meshFilter.mesh.normals = normals;
		meshFilter.mesh.tangents = tangents;
		meshFilter.mesh.triangles = triangles;
		meshFilter.mesh.uv = array2;
		meshFilter.mesh.RecalculateBounds();
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x000179A0 File Offset: 0x00015BA0
	public static void UpdatePlane(MeshFilter meshFilter, float fUvScale, NcSpriteFactory.NcFrameInfo ncSpriteFrameInfo, bool bTrimCenterAlign, NcSpriteFactory.ALIGN_TYPE alignType, float fHShowRate)
	{
		Vector2 vector = new Vector2(fUvScale * ncSpriteFrameInfo.m_FrameScale.x, fUvScale * ncSpriteFrameInfo.m_FrameScale.y);
		float num = (alignType != NcSpriteFactory.ALIGN_TYPE.BOTTOM) ? ((alignType != NcSpriteFactory.ALIGN_TYPE.TOP) ? 0f : (-1f * vector.y)) : (1f * vector.y);
		float num2 = (alignType != NcSpriteFactory.ALIGN_TYPE.LEFTCENTER) ? ((alignType != NcSpriteFactory.ALIGN_TYPE.RIGHTCENTER) ? 0f : (-1f * vector.x)) : (1f * vector.x);
		Rect frameUvOffset = ncSpriteFrameInfo.m_FrameUvOffset;
		if (bTrimCenterAlign)
		{
			frameUvOffset.center = Vector2.zero;
		}
		Vector3[] array = new Vector3[4];
		if (alignType == NcSpriteFactory.ALIGN_TYPE.LEFTCENTER && 0f < fHShowRate)
		{
			array[0] = new Vector3(frameUvOffset.xMax * vector.x * fHShowRate + num2 * fHShowRate, frameUvOffset.yMax * vector.y + num);
			array[1] = new Vector3(frameUvOffset.xMax * vector.x * fHShowRate + num2 * fHShowRate, frameUvOffset.yMin * vector.y + num);
		}
		else
		{
			array[0] = new Vector3(frameUvOffset.xMax * vector.x + num2, frameUvOffset.yMax * vector.y + num);
			array[1] = new Vector3(frameUvOffset.xMax * vector.x + num2, frameUvOffset.yMin * vector.y + num);
		}
		array[2] = new Vector3(frameUvOffset.xMin * vector.x, frameUvOffset.yMin * vector.y + num);
		array[3] = new Vector3(frameUvOffset.xMin * vector.x, frameUvOffset.yMax * vector.y + num);
		meshFilter.mesh.vertices = array;
		meshFilter.mesh.RecalculateBounds();
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x00017BCC File Offset: 0x00015DCC
	public static void UpdateMeshUVs(MeshFilter meshFilter, Rect uv, NcSpriteFactory.ALIGN_TYPE alignType, float fHShowRate)
	{
		Vector2[] array = new Vector2[4];
		float num = 1f;
		if (alignType == NcSpriteFactory.ALIGN_TYPE.LEFTCENTER && 0f < fHShowRate)
		{
			num = fHShowRate;
		}
		array[0] = new Vector2(uv.x + uv.width * num, uv.y + uv.height);
		array[1] = new Vector2(uv.x + uv.width * num, uv.y);
		array[2] = new Vector2(uv.x, uv.y);
		array[3] = new Vector2(uv.x, uv.y + uv.height);
		meshFilter.mesh.uv = array;
	}

	// Token: 0x040004BC RID: 1212
	public NcSpriteFactory.SPRITE_TYPE m_SpriteType = NcSpriteFactory.SPRITE_TYPE.Auto;

	// Token: 0x040004BD RID: 1213
	public List<NcSpriteFactory.NcSpriteNode> m_SpriteList;

	// Token: 0x040004BE RID: 1214
	public int m_nCurrentIndex;

	// Token: 0x040004BF RID: 1215
	public int m_nMaxAtlasTextureSize = 2048;

	// Token: 0x040004C0 RID: 1216
	public bool m_bNeedRebuild = true;

	// Token: 0x040004C1 RID: 1217
	public int m_nBuildStartIndex;

	// Token: 0x040004C2 RID: 1218
	public bool m_bTrimBlack = true;

	// Token: 0x040004C3 RID: 1219
	public bool m_bTrimAlpha = true;

	// Token: 0x040004C4 RID: 1220
	public float m_fUvScale = 1f;

	// Token: 0x040004C5 RID: 1221
	public float m_fTextureRatio = 1f;

	// Token: 0x040004C6 RID: 1222
	public GameObject m_CurrentEffect;

	// Token: 0x040004C7 RID: 1223
	public NcAttachSound m_CurrentSound;

	// Token: 0x040004C8 RID: 1224
	protected bool m_bEndSprite = true;

	// Token: 0x040004C9 RID: 1225
	public NcSpriteFactory.SHOW_TYPE m_ShowType = NcSpriteFactory.SHOW_TYPE.SPRITE;

	// Token: 0x040004CA RID: 1226
	public bool m_bShowEffect = true;

	// Token: 0x040004CB RID: 1227
	public bool m_bTestMode = true;

	// Token: 0x040004CC RID: 1228
	public bool m_bSequenceMode;

	// Token: 0x040004CD RID: 1229
	protected bool m_bbInstance;

	// Token: 0x0200004D RID: 77
	[Serializable]
	public class NcFrameInfo
	{
		// Token: 0x040004CE RID: 1230
		public int m_nFrameIndex;

		// Token: 0x040004CF RID: 1231
		public bool m_bEmptyFrame;

		// Token: 0x040004D0 RID: 1232
		public int m_nTexWidth;

		// Token: 0x040004D1 RID: 1233
		public int m_nTexHeight;

		// Token: 0x040004D2 RID: 1234
		public Rect m_TextureUvOffset;

		// Token: 0x040004D3 RID: 1235
		public Rect m_FrameUvOffset;

		// Token: 0x040004D4 RID: 1236
		public Vector2 m_FrameScale;

		// Token: 0x040004D5 RID: 1237
		public Vector2 m_scaleFactor;
	}

	// Token: 0x0200004E RID: 78
	[SerializeField]
	[Serializable]
	public class NcSpriteNode
	{
		// Token: 0x060003DB RID: 987 RVA: 0x00017D88 File Offset: 0x00015F88
		public NcSpriteFactory.NcSpriteNode GetClone()
		{
			return null;
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00017D8C File Offset: 0x00015F8C
		public int GetStartFrame()
		{
			if (this.m_FrameInfos == null || this.m_FrameInfos.Length == 0)
			{
				return 0;
			}
			return this.m_FrameInfos[0].m_nFrameIndex;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00017DB8 File Offset: 0x00015FB8
		public void SetEmpty()
		{
			this.m_FrameInfos = null;
			this.m_TextureGUID = string.Empty;
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00017DCC File Offset: 0x00015FCC
		public bool IsEmptyTexture()
		{
			return this.m_TextureGUID == string.Empty;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00017DE0 File Offset: 0x00015FE0
		public bool IsUnused()
		{
			return !this.m_bIncludedAtlas;
		}

		// Token: 0x040004D6 RID: 1238
		public bool m_bIncludedAtlas = true;

		// Token: 0x040004D7 RID: 1239
		public string m_TextureGUID = string.Empty;

		// Token: 0x040004D8 RID: 1240
		public string m_TextureName = string.Empty;

		// Token: 0x040004D9 RID: 1241
		public float m_fMaxTextureAlpha = 1f;

		// Token: 0x040004DA RID: 1242
		public string m_SpriteName = string.Empty;

		// Token: 0x040004DB RID: 1243
		public NcSpriteFactory.NcFrameInfo[] m_FrameInfos;

		// Token: 0x040004DC RID: 1244
		public int m_nTilingX = 1;

		// Token: 0x040004DD RID: 1245
		public int m_nTilingY = 1;

		// Token: 0x040004DE RID: 1246
		public int m_nStartFrame;

		// Token: 0x040004DF RID: 1247
		public int m_nFrameCount = 1;

		// Token: 0x040004E0 RID: 1248
		public bool m_bLoop;

		// Token: 0x040004E1 RID: 1249
		public int m_nLoopStartFrame;

		// Token: 0x040004E2 RID: 1250
		public int m_nLoopFrameCount;

		// Token: 0x040004E3 RID: 1251
		public int m_nLoopingCount;

		// Token: 0x040004E4 RID: 1252
		public float m_fFps = 20f;

		// Token: 0x040004E5 RID: 1253
		public float m_fTime;

		// Token: 0x040004E6 RID: 1254
		public int m_nNextSpriteIndex = -1;

		// Token: 0x040004E7 RID: 1255
		public int m_nTestMode;

		// Token: 0x040004E8 RID: 1256
		public float m_fTestSpeed = 1f;

		// Token: 0x040004E9 RID: 1257
		public bool m_bEffectInstantiate = true;

		// Token: 0x040004EA RID: 1258
		public GameObject m_EffectPrefab;

		// Token: 0x040004EB RID: 1259
		public int m_nEffectFrame;

		// Token: 0x040004EC RID: 1260
		public bool m_bEffectOnlyFirst = true;

		// Token: 0x040004ED RID: 1261
		public bool m_bEffectDetach = true;

		// Token: 0x040004EE RID: 1262
		public float m_fEffectSpeed = 1f;

		// Token: 0x040004EF RID: 1263
		public float m_fEffectScale = 1f;

		// Token: 0x040004F0 RID: 1264
		public Vector3 m_EffectPos = Vector3.zero;

		// Token: 0x040004F1 RID: 1265
		public Vector3 m_EffectRot = Vector3.zero;

		// Token: 0x040004F2 RID: 1266
		public AudioClip m_AudioClip;

		// Token: 0x040004F3 RID: 1267
		public int m_nSoundFrame;

		// Token: 0x040004F4 RID: 1268
		public bool m_bSoundOnlyFirst = true;

		// Token: 0x040004F5 RID: 1269
		public bool m_bSoundLoop;

		// Token: 0x040004F6 RID: 1270
		public float m_fSoundVolume = 1f;

		// Token: 0x040004F7 RID: 1271
		public float m_fSoundPitch = 1f;
	}

	// Token: 0x0200004F RID: 79
	[SerializeField]
	public enum MESH_TYPE
	{
		// Token: 0x040004F9 RID: 1273
		BuiltIn_Plane,
		// Token: 0x040004FA RID: 1274
		BuiltIn_TwosidePlane
	}

	// Token: 0x02000050 RID: 80
	public enum ALIGN_TYPE
	{
		// Token: 0x040004FC RID: 1276
		TOP,
		// Token: 0x040004FD RID: 1277
		CENTER,
		// Token: 0x040004FE RID: 1278
		BOTTOM,
		// Token: 0x040004FF RID: 1279
		LEFTCENTER,
		// Token: 0x04000500 RID: 1280
		RIGHTCENTER
	}

	// Token: 0x02000051 RID: 81
	public enum SPRITE_TYPE
	{
		// Token: 0x04000502 RID: 1282
		NcSpriteTexture,
		// Token: 0x04000503 RID: 1283
		NcSpriteAnimation,
		// Token: 0x04000504 RID: 1284
		Auto
	}

	// Token: 0x02000052 RID: 82
	public enum SHOW_TYPE
	{
		// Token: 0x04000506 RID: 1286
		NONE,
		// Token: 0x04000507 RID: 1287
		ALL,
		// Token: 0x04000508 RID: 1288
		SPRITE,
		// Token: 0x04000509 RID: 1289
		ANIMATION,
		// Token: 0x0400050A RID: 1290
		EFFECT
	}
}
