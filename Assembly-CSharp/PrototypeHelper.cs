using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000BB3 RID: 2995
public static class PrototypeHelper
{
	// Token: 0x060059DE RID: 23006 RVA: 0x00198F60 File Offset: 0x00197160
	public static void RotateYToDir(this Transform transform, Vector3 dir, float stepSize)
	{
		float yangleToDir = transform.GetYAngleToDir(dir.normalized);
		transform.RotateY(yangleToDir * stepSize);
	}

	// Token: 0x060059DF RID: 23007 RVA: 0x00198F84 File Offset: 0x00197184
	public static void RotateYToPoint(this Transform transform, Vector3 point, float stepSize)
	{
		float yangleToDir = transform.GetYAngleToDir((point - transform.position).normalized);
		transform.RotateY(yangleToDir * stepSize);
	}

	// Token: 0x060059E0 RID: 23008 RVA: 0x00198FB8 File Offset: 0x001971B8
	public static Material GetMaterial(this Transform parent)
	{
		if (parent == null)
		{
			return null;
		}
		if (parent.GetComponent<SkinnedMeshRenderer>())
		{
			SkinnedMeshRenderer component = parent.GetComponent<SkinnedMeshRenderer>();
			if (component && component.sharedMaterial != null && (component.sharedMaterial.shader.name.Contains("Unlit") || component.sharedMaterial.shader.name.Contains("MatCap") || component.sharedMaterial.shader.name.Contains("SOLID")))
			{
				return component.sharedMaterial;
			}
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Material material = parent.GetChild(i).GetMaterial();
			if (material != null)
			{
				return material;
			}
		}
		return null;
	}

	// Token: 0x060059E1 RID: 23009 RVA: 0x001990A0 File Offset: 0x001972A0
	public static void changeMaterial(this Transform parent, Material mat)
	{
		SkinnedMeshRenderer component = parent.GetComponent<SkinnedMeshRenderer>();
		if (component && component.sharedMaterial && (component.sharedMaterial.shader.name.Contains("Unlit") || component.sharedMaterial.shader.name.Contains("MatCap") || component.sharedMaterial.shader.name.Contains("SOLID")))
		{
			component.sharedMaterial = mat;
		}
		MeshRenderer component2 = parent.GetComponent<MeshRenderer>();
		if (component2 && component2.sharedMaterial && component2.sharedMaterial.shader.name.Contains("Unlit"))
		{
			component2.sharedMaterial = mat;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			parent.GetChild(i).changeMaterial(mat);
		}
	}

	// Token: 0x060059E2 RID: 23010 RVA: 0x001991A0 File Offset: 0x001973A0
	public static void UpdateCollidersVisibility(bool enabled, bool forceDisable)
	{
		UIButton[] array = UnityEngine.Object.FindObjectsOfType<UIButton>();
		for (int i = 0; i < array.Length; i++)
		{
			GateNode component = array[i].GetComponent<GateNode>();
			if (component != null)
			{
				BoxCollider component2 = array[i].GetComponent<BoxCollider>();
				if (component2 != null)
				{
					component2.enabled = enabled;
				}
			}
			else if (array[i].tag != "NoDisable" || forceDisable || enabled)
			{
				array[i].isEnabled = enabled;
				array[i].state = ((!enabled) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal);
			}
		}
		UIScrollView[] array2 = UnityEngine.Object.FindObjectsOfType<UIScrollView>();
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j].enabled = enabled;
		}
	}

	// Token: 0x060059E3 RID: 23011 RVA: 0x0019926C File Offset: 0x0019746C
	public static Rect GetNewForcedCameraRect(bool forceResolution, Camera screenShotCamera, float baseResolutionWidth = 1280f, float baseResolutionHeight = 640f)
	{
		float x = screenShotCamera.rect.x;
		float y = screenShotCamera.rect.y;
		float width = screenShotCamera.rect.width;
		float height = screenShotCamera.rect.height;
		if (forceResolution)
		{
			float num = baseResolutionWidth / baseResolutionHeight;
			float num2 = (float)Screen.width / (float)Screen.height;
			float num3 = num2 / num;
			if (num3 < 1f)
			{
				x = 0f;
				y = (1f - num3) * 0.5f;
				width = 1f;
				height = num3;
			}
			else
			{
				float num4 = 1f / num3;
				x = (1f - num4) * 0.5f;
				y = 0f;
				width = num4;
				height = 1f;
			}
		}
		return new Rect(x, y, width, height);
	}

	// Token: 0x060059E4 RID: 23012 RVA: 0x0019933C File Offset: 0x0019753C
	public static void GetScreenShotTextureAndSave(Camera screenShotCamera, string filetoSaveName, bool forceResolution = false, bool forceUpdownSample = false)
	{
		Texture2D screenShotTexture = PrototypeHelper.GetScreenShotTexture(screenShotCamera, forceResolution, forceUpdownSample, true);
		byte[] bytes = screenShotTexture.EncodeToPNG();
		string path = Path.Combine(Application.persistentDataPath, filetoSaveName);
		File.WriteAllBytes(path, bytes);
		Resources.UnloadAsset(screenShotTexture);
		screenShotTexture.Destroy();
	}

	// Token: 0x060059E5 RID: 23013 RVA: 0x0019937C File Offset: 0x0019757C
	public static Texture2D GetScreenShotTexture(Camera screenShotCamera, bool forceResolution = false, bool forceUpdownSample = false, bool restoreCameraRect = true)
	{
		float num = 1f;
		if (forceUpdownSample)
		{
			num = RenderData.GetSettingUpdownSampleFactor();
		}
		Rect rect = new Rect(screenShotCamera.rect);
		RenderTexture active = RenderTexture.active;
		screenShotCamera.rect = PrototypeHelper.GetNewForcedCameraRect(forceResolution, screenShotCamera, 1280f, 640f);
		int num2 = (int)((float)Screen.width * num * screenShotCamera.rect.width);
		int num3 = (int)((float)Screen.height * num * screenShotCamera.rect.height);
		Rect source = new Rect((float)Screen.width * num * screenShotCamera.rect.x, (float)Screen.height * num * screenShotCamera.rect.y, (float)num2, (float)num3);
		RenderTexture renderTexture = new RenderTexture((int)((float)Screen.width * num), (int)((float)Screen.height * num), 16);
		screenShotCamera.targetTexture = renderTexture;
		screenShotCamera.Render();
		RenderTexture.active = renderTexture;
		Texture2D texture2D = new Texture2D(num2, num3, TextureFormat.RGB24, false);
		texture2D.ReadPixels(source, 0, 0);
		texture2D.Apply();
		if (restoreCameraRect)
		{
			screenShotCamera.rect = rect;
		}
		screenShotCamera.targetTexture = null;
		RenderTexture.active = active;
		renderTexture.Destroy();
		return texture2D;
	}

	// Token: 0x060059E6 RID: 23014 RVA: 0x001994AC File Offset: 0x001976AC
	public static string SaveFileToDisk(Texture2D texture, string imagenName)
	{
		byte[] bytes = texture.EncodeToPNG();
		string text = Path.Combine(Application.persistentDataPath, imagenName);
		File.WriteAllBytes(text, bytes);
		return text;
	}

	// Token: 0x060059E7 RID: 23015 RVA: 0x001994D4 File Offset: 0x001976D4
	public static bool CanSendFunnelBossLevel()
	{
		return GameData.Instance.GameMode == GAMEMODE.EPISODE && UserState.Instance.EpisodeMaxLevelReached == (int)GameData.Instance.GetGlobalSettingsByKey("level_funnel_boss", 4f);
	}

	// Token: 0x060059E8 RID: 23016 RVA: 0x00199518 File Offset: 0x00197718
	public static void UpdateCollidersVisibility(bool enabled, GameObject parent, bool forceDisable)
	{
		UIButton[] componentsInChildren = parent.GetComponentsInChildren<UIButton>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].tag != "NoDisable" || forceDisable || enabled)
			{
				componentsInChildren[i].isEnabled = enabled;
				componentsInChildren[i].state = ((!enabled) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal);
			}
		}
		UIScrollView[] componentsInChildren2 = parent.GetComponentsInChildren<UIScrollView>();
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			componentsInChildren2[j].enabled = enabled;
		}
	}

	// Token: 0x060059E9 RID: 23017 RVA: 0x001995A8 File Offset: 0x001977A8
	public static UIRoot GetUIRoot(Transform child)
	{
		return PrototypeHelper.GetComponentInParentRecursive<UIRoot>(child);
	}

	// Token: 0x060059EA RID: 23018 RVA: 0x001995B0 File Offset: 0x001977B0
	public static void UpdateCollidersChild(Transform parent, bool enabled)
	{
		if (parent.GetComponent<BoxCollider>())
		{
			parent.GetComponent<BoxCollider>().enabled = enabled;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			PrototypeHelper.UpdateCollidersChild(parent.GetChild(i), enabled);
		}
	}

	// Token: 0x060059EB RID: 23019 RVA: 0x00199600 File Offset: 0x00197800
	public static void getMaterialName(this Transform parent, ref string name)
	{
		SkinnedMeshRenderer component = parent.GetComponent<SkinnedMeshRenderer>();
		if (component && component.sharedMaterial.shader.name.Contains("Unlit"))
		{
			name = component.sharedMaterial.name;
			return;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			parent.GetChild(i).getMaterialName(ref name);
		}
	}

	// Token: 0x060059EC RID: 23020 RVA: 0x00199670 File Offset: 0x00197870
	public static void RotateY(this Transform transform, float deltaAngle)
	{
		Quaternion rhs = Quaternion.AngleAxis(deltaAngle, new Vector3(0f, 1f, 0f));
		Quaternion rotation = transform.rotation * rhs;
		transform.rotation = rotation;
	}

	// Token: 0x060059ED RID: 23021 RVA: 0x001996AC File Offset: 0x001978AC
	public static float GetYAngleToPoint(this Transform transform, Vector3 point)
	{
		return transform.GetYAngleToDir((point - transform.position).normalized);
	}

	// Token: 0x060059EE RID: 23022 RVA: 0x001996D8 File Offset: 0x001978D8
	public static float GetYAngleToDir(this Transform transform, Vector3 dir)
	{
		dir.Normalize();
		float x = Vector3.Dot(dir, transform.forward.normalized);
		float y = Vector3.Dot(dir, transform.right.normalized);
		float num = Mathf.Atan2(y, x);
		return PrototypeHelper.kRadianToAngle * num;
	}

	// Token: 0x060059EF RID: 23023 RVA: 0x0019972C File Offset: 0x0019792C
	public static Transform GetChildRecursive(this Transform trans, string name, bool permitContains = false)
	{
		Component[] componentsInChildren = trans.GetComponentsInChildren(typeof(Transform), true);
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name == name)
			{
				return transform;
			}
			if (permitContains && transform.name.Contains(name))
			{
				return transform;
			}
		}
		return null;
	}

	// Token: 0x060059F0 RID: 23024 RVA: 0x00199798 File Offset: 0x00197998
	public static Vector3 HorizontalComponents(Vector3 vector)
	{
		Vector3 zero = Vector3.zero;
		zero.x = vector.x;
		zero.z = vector.z;
		return zero;
	}

	// Token: 0x060059F1 RID: 23025 RVA: 0x001997C8 File Offset: 0x001979C8
	public static float HorizontalDistance(Vector3 a, Vector3 b)
	{
		a = PrototypeHelper.HorizontalComponents(a);
		b = PrototypeHelper.HorizontalComponents(b);
		return Vector3.Distance(a, b);
	}

	// Token: 0x060059F2 RID: 23026 RVA: 0x001997E4 File Offset: 0x001979E4
	public static Vector3 VerticalComponent(Vector3 vector)
	{
		Vector3 zero = Vector3.zero;
		zero.y = vector.y;
		return zero;
	}

	// Token: 0x060059F3 RID: 23027 RVA: 0x00199808 File Offset: 0x00197A08
	public static string FormatValueWithPoints(float value)
	{
		return value.ToString("##,0.#", ServiceLocator.Instance.LocalizationManager.CurrentCultureInfo);
	}

	// Token: 0x060059F4 RID: 23028 RVA: 0x00199830 File Offset: 0x00197A30
	public static string FormatMonthDayCulture(DateTime dateTime)
	{
		return dateTime.ToString("d", ServiceLocator.Instance.LocalizationManager.CurrentCultureInfo);
	}

	// Token: 0x060059F5 RID: 23029 RVA: 0x00199858 File Offset: 0x00197A58
	public static string FormatValueWithPoints(int value)
	{
		return PrototypeHelper.FormatValueWithPoints((float)value);
	}

	// Token: 0x060059F6 RID: 23030 RVA: 0x00199864 File Offset: 0x00197A64
	public static string FormatTimeMinSec(float time)
	{
		int num = (int)time % 60;
		int num2 = (int)(time / 60f);
		string text = string.Empty;
		if (num < 10)
		{
			text = "0";
		}
		text += num;
		string text2 = string.Empty;
		if (num2 < 10)
		{
			text2 = "0";
		}
		text2 += num2;
		return text2 + ":" + text;
	}

	// Token: 0x060059F7 RID: 23031 RVA: 0x001998D0 File Offset: 0x00197AD0
	public static string FormatTournamentTime(float time)
	{
		if (time > 86400f)
		{
			int num = (int)(time / 86400f);
			int num2 = (int)(time / 3600f) % 24;
			int num3 = (int)(time / 60f) % 60;
			string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format1", null);
			return string.Format(word, num.ToString("#0"), num2.ToString("#0"), num3.ToString("#0"));
		}
		int num4 = (int)(time / 3600f);
		int num5 = (int)(time / 60f) % 60;
		int num6 = (int)time % 60;
		string word2 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format2", null);
		return string.Format(word2, num4.ToString("#0"), num5.ToString("#0"), num6.ToString("#0"));
	}

	// Token: 0x060059F8 RID: 23032 RVA: 0x001999AC File Offset: 0x00197BAC
	public static string FormatTournamentGlobalResetTime(float time)
	{
		if (time > 86400f)
		{
			int num = (int)(time / 86400f);
			int num2 = (int)(time / 3600f) % 24;
			string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format3", null);
			return string.Format(word, num.ToString("#0"), num2.ToString("#0"));
		}
		if (time > 3600f)
		{
			int num3 = (int)(time / 3600f);
			int num4 = (int)(time / 60f) % 60;
			string word2 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format4", null);
			return string.Format(word2, num3.ToString("#0"), num4.ToString("#0"));
		}
		int num5 = (int)(time / 60f);
		int num6 = (int)time % 60;
		string word3 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format5", null);
		return string.Format(word3, num5.ToString("#0"), num6.ToString("#0"));
	}

	// Token: 0x060059F9 RID: 23033 RVA: 0x00199AB0 File Offset: 0x00197CB0
	public static string FormatTimeHourMinSec(float time)
	{
		int num = (int)time % 60;
		int num2 = (int)(time / 60f) % 60;
		return string.Concat(new string[]
		{
			((int)(time / 3600f)).ToString("00"),
			":",
			num2.ToString("00"),
			":",
			num.ToString("00")
		});
	}

	// Token: 0x060059FA RID: 23034 RVA: 0x00199B20 File Offset: 0x00197D20
	public static string FormatTimeMinSecMil(float time)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds((double)time);
		return string.Format("{0:00} : {1:00} : {2:00}", timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds);
	}

	// Token: 0x060059FB RID: 23035 RVA: 0x00199B64 File Offset: 0x00197D64
	public static string FormatTimeBiggerDigits(float time)
	{
		int num = (int)(time / 86400f);
		int num2 = (int)(time / 3600f) % 24;
		int num3 = (int)(time / 60f) % 60;
		int num4 = (int)time % 60;
		if (num > 0 && num2 > 0)
		{
			string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format9", null);
			return string.Format(word, num.ToString(), num2.ToString());
		}
		if (num2 > 0 && num3 > 0)
		{
			string word2 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format10", null);
			return string.Format(word2, num2.ToString(), num3.ToString());
		}
		if (num3 > 0)
		{
			string word3 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format8", null);
			return string.Format(word3, num3.ToString(), num4.ToString());
		}
		string word4 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format11", null);
		return string.Format(word4, num4.ToString());
	}

	// Token: 0x060059FC RID: 23036 RVA: 0x00199C68 File Offset: 0x00197E68
	public static string FormatTimeMinSecWithLetters(float time)
	{
		int num = (int)time % 60;
		int num2 = (int)(time / 60f);
		string text = string.Empty;
		if (num < 10)
		{
			text = "0";
		}
		text += num;
		string arg = string.Empty;
		if (num2 < 10)
		{
			arg = "0";
		}
		arg += num2;
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format8", null);
		return string.Format(word, arg, text);
	}

	// Token: 0x060059FD RID: 23037 RVA: 0x00199CE8 File Offset: 0x00197EE8
	public static void GetInstanceIfNull<T>(ref T obj) where T : UnityEngine.Object
	{
		if (obj == null)
		{
			obj = UnityEngine.Object.FindObjectOfType<T>();
		}
	}

	// Token: 0x060059FE RID: 23038 RVA: 0x00199D0C File Offset: 0x00197F0C
	public static T GetComponentInParentRecursive<T>(Transform t) where T : Component
	{
		T component = t.GetComponent<T>();
		if (component)
		{
			return component;
		}
		if (t.parent == null)
		{
			return (T)((object)null);
		}
		return PrototypeHelper.GetComponentInParentRecursive<T>(t.parent);
	}

	// Token: 0x060059FF RID: 23039 RVA: 0x00199D58 File Offset: 0x00197F58
	public static T GetComponentInChildrenRecursive<T>(Transform t) where T : Component
	{
		T t2 = t.GetComponent<T>();
		if (t2 != null)
		{
			return t2;
		}
		for (int i = 0; i < t.childCount; i++)
		{
			t2 = PrototypeHelper.GetComponentInChildrenRecursive<T>(t.GetChild(i));
			if (t2 != null)
			{
				return t2;
			}
		}
		return (T)((object)null);
	}

	// Token: 0x06005A00 RID: 23040 RVA: 0x00199DBC File Offset: 0x00197FBC
	public static void GetInstanceIfNullByTag<T>(ref T obj, string tag) where T : Component
	{
		if (obj == null)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag(tag);
			if (gameObject)
			{
				T component = gameObject.GetComponent<T>();
				if (component)
				{
					obj = component;
				}
			}
		}
	}

	// Token: 0x06005A01 RID: 23041 RVA: 0x00199E10 File Offset: 0x00198010
	public static void ChangeLayerAndChildrens(this Transform parent, int layer)
	{
		parent.gameObject.layer = layer;
		for (int i = 0; i < parent.childCount; i++)
		{
			parent.GetChild(i).ChangeLayerAndChildrens(layer);
		}
	}

	// Token: 0x06005A02 RID: 23042 RVA: 0x00199E50 File Offset: 0x00198050
	public static bool IsEnemy(GameObject enemy)
	{
		return enemy.GetComponent<IEnemy>() != null && !enemy.GetComponent<IEnemy>().IsDead() && enemy.GetComponent<IEnemy>().GetEnemyType() != EnemyType.KICKING_BOMB;
	}

	// Token: 0x06005A03 RID: 23043 RVA: 0x00199E94 File Offset: 0x00198094
	public static GameObject ChooseEnemy(List<GameObject> enemies, Transform player, float kMaxAngle, float kMaxHeight, float kMaxDistanceVisiblity)
	{
		GameObject result = null;
		player.forward.y = 0f;
		bool flag = true;
		float num = 1000f;
		foreach (GameObject gameObject in enemies)
		{
			Vector3 b = gameObject.transform.position - player.position;
			float num2 = Mathf.Abs(gameObject.transform.position.y - player.position.y);
			float num3 = Vector3.SqrMagnitude(Vector3.zero - b);
			float num4 = Vector3.Angle(player.forward, b.normalized);
			if (num4 < kMaxAngle && num2 < kMaxHeight && num3 < kMaxDistanceVisiblity * kMaxDistanceVisiblity && (gameObject.tag == "Boxes" || PrototypeHelper.IsEnemy(gameObject)))
			{
				if (flag)
				{
					result = gameObject;
					num = num3;
					flag = false;
				}
				else if (num3 < num)
				{
					result = gameObject;
					num = num3;
				}
			}
		}
		return result;
	}

	// Token: 0x06005A04 RID: 23044 RVA: 0x00199FDC File Offset: 0x001981DC
	public static void RotationProjectile(GameObject targetEnemy, Transform projectile, float kMinAngleToStartRotate, float kAngleRotate)
	{
		if (targetEnemy)
		{
			Vector3 normalized = (targetEnemy.transform.position - projectile.position).normalized;
			int num = (Vector3.Cross(projectile.forward, normalized).y >= 0f) ? 1 : -1;
			float num2 = Vector2.Angle(new Vector2(projectile.forward.x, projectile.forward.z), new Vector2(normalized.x, normalized.z));
			if (num2 > kMinAngleToStartRotate)
			{
				projectile.Rotate(Vector3.up * (float)num * kAngleRotate * Time.fixedDeltaTime);
			}
		}
	}

	// Token: 0x06005A05 RID: 23045 RVA: 0x0019A0A0 File Offset: 0x001982A0
	public static Vector3 GetWorldCoordinatesInDifferentsCameras(Camera camSource, Camera camDest, Vector3 worldPosition)
	{
		Vector3 position = camSource.WorldToScreenPoint(worldPosition);
		return camDest.GetComponent<Camera>().ScreenToWorldPoint(position);
	}

	// Token: 0x06005A06 RID: 23046 RVA: 0x0019A0C4 File Offset: 0x001982C4
	public static Vector3 GetVectorForceStandard(Vector3 movement, Vector3 desired, float elasticity)
	{
		Vector3 zero = Vector3.zero;
		return Vector3.Lerp(movement, desired, elasticity * PrototypeHelper.GetDeltaTimeToLerp());
	}

	// Token: 0x06005A07 RID: 23047 RVA: 0x0019A0E8 File Offset: 0x001982E8
	public static void DrawGizmos(Transform parent)
	{
		for (int i = 1; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i - 1);
			Transform child2 = parent.GetChild(i);
			Gizmos.DrawLine(child.position, child2.position);
		}
	}

	// Token: 0x06005A08 RID: 23048 RVA: 0x0019A130 File Offset: 0x00198330
	public static float GetDeltaTimeToLerp()
	{
		return Time.deltaTime / (Mathf.Ceil(1.6666667f) / 100f);
	}

	// Token: 0x06005A09 RID: 23049 RVA: 0x0019A148 File Offset: 0x00198348
	public static float GetDesiredYRotation(Vector2 movementVector, Vector3 eulerAngles)
	{
		Vector3 vector = eulerAngles;
		if (movementVector != Vector2.zero)
		{
			float num = Mathf.Atan2(movementVector.x, movementVector.y) * 57.29578f;
			if (vector.y - num > 180f)
			{
				num += 360f;
			}
			if (num - vector.y > 180f)
			{
				vector.y += 360f;
			}
			return num;
		}
		return vector.y;
	}

	// Token: 0x06005A0A RID: 23050 RVA: 0x0019A1CC File Offset: 0x001983CC
	public static void MovementProjectile(Transform projectile, Vector3 position)
	{
		projectile.GetComponent<Rigidbody>().MovePosition(position);
	}

	// Token: 0x06005A0B RID: 23051 RVA: 0x0019A1DC File Offset: 0x001983DC
	public static void setPositionInGround(this Transform transform)
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(transform.position + Vector3.up * 3f, Vector3.down, out raycastHit, 5f))
		{
			Vector3 position = transform.position;
			position.y = raycastHit.point.y + 0.01f;
			transform.position = position;
		}
	}

	// Token: 0x06005A0C RID: 23052 RVA: 0x0019A244 File Offset: 0x00198444
	public static int GetLifes(ProxyPlayer player)
	{
		int result = 0;
		if (player != null && player.GetDragon() != null && player.GetDragon().GetComponent<LifePlayer>() != null)
		{
			result = player.GetDragon().GetComponent<LifePlayer>().GetHP();
		}
		return result;
	}

	// Token: 0x06005A0D RID: 23053 RVA: 0x0019A294 File Offset: 0x00198494
	public static bool IsRaceType()
	{
		bool flag = GameController.instance && GameController.instance.GameMode.GetGameMode() == IGameMode.GameModeType.RACE;
		bool flag2 = GameController.instance && GameController.instance.GameMode.GetGameMode() == IGameMode.GameModeType.MULTIPLAYER_LIKE_RACE;
		return flag || flag2;
	}

	// Token: 0x06005A0E RID: 23054 RVA: 0x0019A2F8 File Offset: 0x001984F8
	public static Animator getComponentAnimator(Transform t)
	{
		return PrototypeHelper.GetComponentInChildrenRecursive<Animator>(t);
	}

	// Token: 0x06005A0F RID: 23055 RVA: 0x0019A300 File Offset: 0x00198500
	public static void PlaceElementOnFloor(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		RaycastHit raycastHit;
		if (Physics.Raycast(go.transform.position + Vector3.up * 0.05f, -Vector3.up, out raycastHit, 2f) && !raycastHit.collider.isTrigger)
		{
			go.transform.position = raycastHit.point + Vector3.up * 0.05f;
		}
	}

	// Token: 0x06005A10 RID: 23056 RVA: 0x0019A38C File Offset: 0x0019858C
	public static float CubicEaseOut(float t, float b, float c, float d)
	{
		return c * ((t = t / d - 1f) * t * t + 1f) + b;
	}

	// Token: 0x06005A11 RID: 23057 RVA: 0x0019A3A8 File Offset: 0x001985A8
	public static T Instantiate<T>(this T datGameObject, Vector3 position, Quaternion rotation) where T : UnityEngine.Object
	{
		return UnityEngine.Object.Instantiate(datGameObject, position, rotation) as T;
	}

	// Token: 0x06005A12 RID: 23058 RVA: 0x0019A3C4 File Offset: 0x001985C4
	public static T InstantiateWithName<T>(this T datGameObject, string name) where T : UnityEngine.Object
	{
		T result = datGameObject.Instantiate<T>();
		result.name = name;
		return result;
	}

	// Token: 0x06005A13 RID: 23059 RVA: 0x0019A3E8 File Offset: 0x001985E8
	public static T InstantiateWithName<T>(this T datGameObject, string name, Vector3 position, Quaternion rotation) where T : UnityEngine.Object
	{
		T result = datGameObject.Instantiate(position, rotation);
		result.name = name;
		return result;
	}

	// Token: 0x06005A14 RID: 23060 RVA: 0x0019A410 File Offset: 0x00198610
	public static T Instantiate<T>(this T datGameObject) where T : UnityEngine.Object
	{
		return (T)((object)UnityEngine.Object.Instantiate<T>(datGameObject));
	}

	// Token: 0x06005A15 RID: 23061 RVA: 0x0019A420 File Offset: 0x00198620
	public static void Destroy(this UnityEngine.Object datGameObject)
	{
		datGameObject.DestroyAfterThisSeconds(0f);
	}

	// Token: 0x06005A16 RID: 23062 RVA: 0x0019A430 File Offset: 0x00198630
	public static void DestroyAfterThisSeconds(this UnityEngine.Object datGameObject, float delaySeconds)
	{
		if (datGameObject == null)
		{
			return;
		}
		UnityEngine.Object.Destroy(datGameObject, delaySeconds);
	}

	// Token: 0x06005A17 RID: 23063 RVA: 0x0019A448 File Offset: 0x00198648
	public static T BreakIfNull<T>(this T datGameObject, string optionalMessage = null, params object[] formatArgs) where T : class
	{
		if (datGameObject == null)
		{
			Debug.LogError(string.Format("[ERROR] [{0}] object [{1}] is null{2}", Time.frameCount, typeof(T), (optionalMessage != null) ? (" --> " + string.Format(optionalMessage, formatArgs)) : string.Empty));
			Debug.Break();
		}
		return datGameObject;
	}

	// Token: 0x06005A18 RID: 23064 RVA: 0x0019A4AC File Offset: 0x001986AC
	public static T GetComponentBreakIfNull<T>(this GameObject datGameObject) where T : Component
	{
		return datGameObject.GetComponent<T>().BreakIfNull("This GameObject requires a component of type " + typeof(T).Name, new object[0]);
	}

	// Token: 0x06005A19 RID: 23065 RVA: 0x0019A4E4 File Offset: 0x001986E4
	public static T InstantiateResource<T>(string prefabName) where T : Component
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(prefabName)) as GameObject;
		return gameObject.GetComponent<T>();
	}

	// Token: 0x06005A1A RID: 23066 RVA: 0x0019A508 File Offset: 0x00198708
	public static void SetRecursiveActive(this GameObject obj, bool active)
	{
		obj.SetActive(active);
		for (int i = 0; i < obj.transform.childCount; i++)
		{
			Transform child = obj.transform.GetChild(i);
			child.gameObject.SetRecursiveActive(active);
		}
	}

	// Token: 0x06005A1B RID: 23067 RVA: 0x0019A554 File Offset: 0x00198754
	public static bool ConvertStringToVector3(string text, out Vector3 vector)
	{
		vector = Vector3.one * -1f;
		string[] array = text.Split(new char[]
		{
			','
		});
		if (array.Length < 2)
		{
			return false;
		}
		if (array.Length == 2)
		{
			vector = new Vector3(array[0].ToFloat(0f), array[1].ToFloat(0f), 0f);
			return true;
		}
		if (array.Length == 3)
		{
			vector = new Vector3(array[0].ToFloat(0f), array[1].ToFloat(0f), array[2].ToFloat(0f));
			return true;
		}
		return false;
	}

	// Token: 0x06005A1C RID: 23068 RVA: 0x0019A5FC File Offset: 0x001987FC
	public static IEnumerator WaitAndDoAction(float seconds, Action action)
	{
		yield return new WaitForSeconds(seconds);
		action();
		yield break;
	}

	// Token: 0x06005A1D RID: 23069 RVA: 0x0019A62C File Offset: 0x0019882C
	public static string GetSpriteNameGivenRequirement(float MaxHealth, float MaxAttack, DragonRequirements req, bool forceFirst = false)
	{
		switch (req.StatRequirement)
		{
		case DragonRequirements.Requirement.LIFE:
			return (!PrototypeHelper.DoesDragonComplishRequirement(MaxHealth, MaxAttack, req) && !forceFirst) ? "cross" : "green";
		case DragonRequirements.Requirement.ATTACK_DMG:
			return (!PrototypeHelper.DoesDragonComplishRequirement(MaxHealth, MaxAttack, req) && !forceFirst) ? "gr-attack_empty" : "gr-attack";
		}
		return string.Empty;
	}

	// Token: 0x06005A1E RID: 23070 RVA: 0x0019A6A4 File Offset: 0x001988A4
	public static string GetSpriteNameGivenRequirement(DragonRequirements req, DragonUserState dus, bool forceFirst = false)
	{
		return PrototypeHelper.GetSpriteNameGivenRequirement(dus.MaxHealth(), dus.AttackDamage(), req, forceFirst);
	}

	// Token: 0x06005A1F RID: 23071 RVA: 0x0019A6C4 File Offset: 0x001988C4
	public static string GetDescriptionNameGivenRequirement(DragonRequirements req)
	{
		string result = string.Empty;
		switch (req.StatRequirement)
		{
		case DragonRequirements.Requirement.LIFE:
			result = "tid_node_info_popup_life_x";
			break;
		case DragonRequirements.Requirement.JUMP_DMG:
			result = "tid_node_info_popup_jump_dmg_x";
			break;
		case DragonRequirements.Requirement.ATTACK_DMG:
			result = "tid_node_info_popup_attack_dmg_x";
			break;
		case DragonRequirements.Requirement.ARMOR:
			result = "tid_node_info_popup_armor_x";
			break;
		}
		return result;
	}

	// Token: 0x06005A20 RID: 23072 RVA: 0x0019A728 File Offset: 0x00198928
	public static string GetPopupDescriptionGivenRequirement(DragonRequirements req)
	{
		string result = string.Empty;
		switch (req.StatRequirement)
		{
		case DragonRequirements.Requirement.LIFE:
			result = "tid_upgrade_your_dragon_desc_health";
			break;
		case DragonRequirements.Requirement.JUMP_DMG:
			result = "tid_upgrade_your_dragon_desc_jump_dmg";
			break;
		case DragonRequirements.Requirement.ATTACK_DMG:
			result = "tid_upgrade_your_dragon_desc_attack_dmg";
			break;
		case DragonRequirements.Requirement.ARMOR:
			result = "tid_upgrade_your_dragon_desc_armor";
			break;
		}
		return result;
	}

	// Token: 0x06005A21 RID: 23073 RVA: 0x0019A78C File Offset: 0x0019898C
	public static string GetYourLabelGivenRequirement(DragonRequirements req)
	{
		string result = string.Empty;
		switch (req.StatRequirement)
		{
		case DragonRequirements.Requirement.LIFE:
			result = "tid_your_health";
			break;
		case DragonRequirements.Requirement.JUMP_DMG:
			result = "tid_your_jump_dmg";
			break;
		case DragonRequirements.Requirement.ATTACK_DMG:
			result = "tid_your_attack_dmg";
			break;
		case DragonRequirements.Requirement.ARMOR:
			result = "tid_your_armor";
			break;
		}
		return result;
	}

	// Token: 0x06005A22 RID: 23074 RVA: 0x0019A7F0 File Offset: 0x001989F0
	public static bool DoesDragonComplishRequirement(float MaxHealth, float MaxAttack, DragonRequirements req)
	{
		switch (req.StatRequirement)
		{
		case DragonRequirements.Requirement.LIFE:
			return MaxHealth >= req.Value;
		case DragonRequirements.Requirement.ATTACK_DMG:
			return MaxAttack >= req.Value;
		}
		return false;
	}

	// Token: 0x06005A23 RID: 23075 RVA: 0x0019A838 File Offset: 0x00198A38
	public static bool DoesDragonComplishRequirement(DragonUserState dus, DragonRequirements req)
	{
		return dus != null && PrototypeHelper.DoesDragonComplishRequirement(dus.MaxHealth(), dus.AttackDamage(), req);
	}

	// Token: 0x06005A24 RID: 23076 RVA: 0x0019A858 File Offset: 0x00198A58
	public static float GetCurrentValueRequirement(DragonUserState dus, DragonRequirements req)
	{
		switch (req.StatRequirement)
		{
		case DragonRequirements.Requirement.LIFE:
			return dus.MaxHealth();
		case DragonRequirements.Requirement.ATTACK_DMG:
			return dus.AttackDamage();
		}
		return 0f;
	}

	// Token: 0x06005A25 RID: 23077 RVA: 0x0019A8B0 File Offset: 0x00198AB0
	public static float GetCurrentValueRequirement(int dragonId, DragonRequirements req)
	{
		if (UserState.Instance.IsDragonOwned(dragonId))
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(dragonId);
			return PrototypeHelper.GetCurrentValueRequirement(dragonOwnedById, req);
		}
		DragonData dragonById = GameData.Instance.GetDragonById(dragonId);
		switch (req.StatRequirement)
		{
		case DragonRequirements.Requirement.LIFE:
			return dragonById.GetBaseLevelStat(STATS_DRAGON.HEALTH, dragonById.StartLevel);
		case DragonRequirements.Requirement.ATTACK_DMG:
			return dragonById.GetBaseLevelStat(STATS_DRAGON.ATTACK_DMG, dragonById.StartLevel);
		}
		return 0f;
	}

	// Token: 0x06005A26 RID: 23078 RVA: 0x0019A930 File Offset: 0x00198B30
	public static int GetIndexOfChild(Transform parent, Transform child)
	{
		for (int i = 0; i < parent.childCount; i++)
		{
			if (parent.GetChild(i) == child)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06005A27 RID: 23079 RVA: 0x0019A96C File Offset: 0x00198B6C
	public static bool IsPopUpPlayReady(int levelId)
	{
		if (levelId != -1)
		{
			LevelData levelById = GameData.Instance.GetLevelById(levelId);
			bool flag = PrototypeHelper.HasEnoughStorageSpace((ulong)(GameData.Instance.GetSceneBundle(levelById.SceneName).Size * 5L));
			if (levelById != null && ServiceLocator.Instance.LoadingManager.IsDownloadLevelRequired(levelById.SceneName) && flag)
			{
				if (!ServiceLocator.Instance.LoadingManager.IsDownloading(levelById.SceneName))
				{
					ServiceLocator.Instance.LoadingManager.StartDownload(levelById.SceneName, true, true);
				}
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL, true);
				return false;
			}
			if (!flag)
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NotEnoughDiskSpace);
				return false;
			}
		}
		return true;
	}

	// Token: 0x06005A28 RID: 23080 RVA: 0x0019AA2C File Offset: 0x00198C2C
	public static void NGUIUnloadSceneFix(Scene scene)
	{
		PrototypeHelper.NUIChangeSceneUIDrawCallFix(scene, UIDrawCall.activeList);
		PrototypeHelper.NUIChangeSceneUIDrawCallFix(scene, UIDrawCall.inactiveList);
	}

	// Token: 0x06005A29 RID: 23081 RVA: 0x0019AA44 File Offset: 0x00198C44
	private static void NUIChangeSceneUIDrawCallFix(Scene scene, BetterList<UIDrawCall> drawCallList)
	{
		if (!scene.IsValid())
		{
			return;
		}
		if (drawCallList == null)
		{
			return;
		}
		for (int i = 0; i < drawCallList.size; i++)
		{
			if (drawCallList[i] != null && drawCallList[i].gameObject != null)
			{
				SceneManager.MoveGameObjectToScene(drawCallList[i].gameObject, scene);
			}
		}
	}

	// Token: 0x06005A2A RID: 23082 RVA: 0x0019AAB8 File Offset: 0x00198CB8
	public static IEnumerator UnloadAssets(Action callback = null)
	{
		yield return null;
		AsyncOperation asyncOp = Resources.UnloadUnusedAssets();
		while (!asyncOp.isDone)
		{
			yield return null;
		}
		if (callback != null)
		{
			callback();
		}
		yield break;
	}

	// Token: 0x06005A2B RID: 23083 RVA: 0x0019AADC File Offset: 0x00198CDC
	public static void DeactivateRootGameObjects(Scene scene)
	{
		if (scene.IsValid())
		{
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				rootGameObjects[i].SetActive(false);
			}
		}
	}

	// Token: 0x06005A2C RID: 23084 RVA: 0x0019AB1C File Offset: 0x00198D1C
	public static void FindAndRemoveRecursive<T>(Transform t)
	{
		if (t.GetComponent<T>() != null)
		{
			t.gameObject.Destroy();
		}
		else
		{
			for (int i = 0; i < t.childCount; i++)
			{
				PrototypeHelper.FindAndRemoveRecursive<T>(t.GetChild(i));
			}
		}
	}

	// Token: 0x06005A2D RID: 23085 RVA: 0x0019AB6C File Offset: 0x00198D6C
	public static bool HasEnoughStorageSpace(ulong uspace)
	{
		return true;
	}

	// Token: 0x06005A2E RID: 23086 RVA: 0x0019AB70 File Offset: 0x00198D70
	public static void AddPerformanceInfo()
	{
	}

	// Token: 0x06005A2F RID: 23087 RVA: 0x0019AB74 File Offset: 0x00198D74
	public static void RemovePerformanceInfo()
	{
	}

	// Token: 0x04004B0E RID: 19214
	private const string PerformanceInfoGameObjectName = "UpdatePerformanceInfo";

	// Token: 0x04004B0F RID: 19215
	private static float kRadianToAngle = 57.295776f;
}
