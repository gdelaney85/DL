using System;
using System.Diagnostics;
using System.Reflection;
using UnityEngine;

// Token: 0x020002FB RID: 763
[Serializable]
public class PropertyReference
{
	// Token: 0x06001888 RID: 6280 RVA: 0x0006851C File Offset: 0x0006671C
	public PropertyReference()
	{
	}

	// Token: 0x06001889 RID: 6281 RVA: 0x00068524 File Offset: 0x00066724
	public PropertyReference(Component target, string fieldName)
	{
		this.mTarget = target;
		this.mName = fieldName;
	}

	// Token: 0x170002E7 RID: 743
	// (get) Token: 0x0600188B RID: 6283 RVA: 0x00068550 File Offset: 0x00066750
	// (set) Token: 0x0600188C RID: 6284 RVA: 0x00068558 File Offset: 0x00066758
	public Component target
	{
		get
		{
			return this.mTarget;
		}
		set
		{
			this.mTarget = value;
			this.mProperty = null;
			this.mField = null;
		}
	}

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x0600188D RID: 6285 RVA: 0x00068570 File Offset: 0x00066770
	// (set) Token: 0x0600188E RID: 6286 RVA: 0x00068578 File Offset: 0x00066778
	public string name
	{
		get
		{
			return this.mName;
		}
		set
		{
			this.mName = value;
			this.mProperty = null;
			this.mField = null;
		}
	}

	// Token: 0x170002E9 RID: 745
	// (get) Token: 0x0600188F RID: 6287 RVA: 0x00068590 File Offset: 0x00066790
	public bool isValid
	{
		get
		{
			return this.mTarget != null && !string.IsNullOrEmpty(this.mName);
		}
	}

	// Token: 0x170002EA RID: 746
	// (get) Token: 0x06001890 RID: 6288 RVA: 0x000685C0 File Offset: 0x000667C0
	public bool isEnabled
	{
		get
		{
			if (this.mTarget == null)
			{
				return false;
			}
			MonoBehaviour monoBehaviour = this.mTarget as MonoBehaviour;
			return monoBehaviour == null || monoBehaviour.enabled;
		}
	}

	// Token: 0x06001891 RID: 6289 RVA: 0x00068604 File Offset: 0x00066804
	public Type GetPropertyType()
	{
		if (this.mProperty == null && this.mField == null && this.isValid)
		{
			this.Cache();
		}
		if (this.mProperty != null)
		{
			return this.mProperty.PropertyType;
		}
		if (this.mField != null)
		{
			return this.mField.FieldType;
		}
		return typeof(void);
	}

	// Token: 0x06001892 RID: 6290 RVA: 0x00068674 File Offset: 0x00066874
	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return !this.isValid;
		}
		if (obj is PropertyReference)
		{
			PropertyReference propertyReference = obj as PropertyReference;
			return this.mTarget == propertyReference.mTarget && string.Equals(this.mName, propertyReference.mName);
		}
		return false;
	}

	// Token: 0x06001893 RID: 6291 RVA: 0x000686D0 File Offset: 0x000668D0
	public override int GetHashCode()
	{
		return PropertyReference.s_Hash;
	}

	// Token: 0x06001894 RID: 6292 RVA: 0x000686D8 File Offset: 0x000668D8
	public void Set(Component target, string methodName)
	{
		this.mTarget = target;
		this.mName = methodName;
	}

	// Token: 0x06001895 RID: 6293 RVA: 0x000686E8 File Offset: 0x000668E8
	public void Clear()
	{
		this.mTarget = null;
		this.mName = null;
	}

	// Token: 0x06001896 RID: 6294 RVA: 0x000686F8 File Offset: 0x000668F8
	public void Reset()
	{
		this.mField = null;
		this.mProperty = null;
	}

	// Token: 0x06001897 RID: 6295 RVA: 0x00068708 File Offset: 0x00066908
	public override string ToString()
	{
		return PropertyReference.ToString(this.mTarget, this.name);
	}

	// Token: 0x06001898 RID: 6296 RVA: 0x0006871C File Offset: 0x0006691C
	public static string ToString(Component comp, string property)
	{
		if (!(comp != null))
		{
			return null;
		}
		string text = comp.GetType().ToString();
		int num = text.LastIndexOf('.');
		if (num > 0)
		{
			text = text.Substring(num + 1);
		}
		if (!string.IsNullOrEmpty(property))
		{
			return text + "." + property;
		}
		return text + ".[property]";
	}

	// Token: 0x06001899 RID: 6297 RVA: 0x00068780 File Offset: 0x00066980
	[DebuggerStepThrough]
	[DebuggerHidden]
	public object Get()
	{
		if (this.mProperty == null && this.mField == null && this.isValid)
		{
			this.Cache();
		}
		if (this.mProperty != null)
		{
			if (this.mProperty.CanRead)
			{
				return this.mProperty.GetValue(this.mTarget, null);
			}
		}
		else if (this.mField != null)
		{
			return this.mField.GetValue(this.mTarget);
		}
		return null;
	}

	// Token: 0x0600189A RID: 6298 RVA: 0x00068808 File Offset: 0x00066A08
	[DebuggerStepThrough]
	[DebuggerHidden]
	public bool Set(object value)
	{
		if (this.mProperty == null && this.mField == null && this.isValid)
		{
			this.Cache();
		}
		if (this.mProperty == null && this.mField == null)
		{
			return false;
		}
		if (value == null)
		{
			try
			{
				if (this.mProperty == null)
				{
					this.mField.SetValue(this.mTarget, null);
					return true;
				}
				if (this.mProperty.CanWrite)
				{
					this.mProperty.SetValue(this.mTarget, null, null);
					return true;
				}
			}
			catch (Exception)
			{
				return false;
			}
		}
		if (!this.Convert(ref value))
		{
			if (Application.isPlaying)
			{
				UnityEngine.Debug.LogError(string.Concat(new object[]
				{
					"Unable to convert ",
					value.GetType(),
					" to ",
					this.GetPropertyType()
				}));
			}
		}
		else
		{
			if (this.mField != null)
			{
				this.mField.SetValue(this.mTarget, value);
				return true;
			}
			if (this.mProperty.CanWrite)
			{
				this.mProperty.SetValue(this.mTarget, value, null);
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600189B RID: 6299 RVA: 0x00068974 File Offset: 0x00066B74
	[DebuggerHidden]
	[DebuggerStepThrough]
	private bool Cache()
	{
		if (this.mTarget != null && !string.IsNullOrEmpty(this.mName))
		{
			Type type = this.mTarget.GetType();
			this.mField = type.GetField(this.mName);
			this.mProperty = type.GetProperty(this.mName);
		}
		else
		{
			this.mField = null;
			this.mProperty = null;
		}
		return this.mField != null || this.mProperty != null;
	}

	// Token: 0x0600189C RID: 6300 RVA: 0x00068A00 File Offset: 0x00066C00
	private bool Convert(ref object value)
	{
		if (this.mTarget == null)
		{
			return false;
		}
		Type propertyType = this.GetPropertyType();
		Type from;
		if (value == null)
		{
			if (!propertyType.IsClass)
			{
				return false;
			}
			from = propertyType;
		}
		else
		{
			from = value.GetType();
		}
		return PropertyReference.Convert(ref value, from, propertyType);
	}

	// Token: 0x0600189D RID: 6301 RVA: 0x00068A54 File Offset: 0x00066C54
	public static bool Convert(Type from, Type to)
	{
		object obj = null;
		return PropertyReference.Convert(ref obj, from, to);
	}

	// Token: 0x0600189E RID: 6302 RVA: 0x00068A6C File Offset: 0x00066C6C
	public static bool Convert(object value, Type to)
	{
		if (value == null)
		{
			value = null;
			return PropertyReference.Convert(ref value, to, to);
		}
		return PropertyReference.Convert(ref value, value.GetType(), to);
	}

	// Token: 0x0600189F RID: 6303 RVA: 0x00068A90 File Offset: 0x00066C90
	public static bool Convert(ref object value, Type from, Type to)
	{
		if (to.IsAssignableFrom(from))
		{
			return true;
		}
		if (to == typeof(string))
		{
			value = ((value == null) ? "null" : value.ToString());
			return true;
		}
		if (value == null)
		{
			return false;
		}
		float num2;
		if (to == typeof(int))
		{
			if (from == typeof(string))
			{
				int num;
				if (int.TryParse((string)value, out num))
				{
					value = num;
					return true;
				}
			}
			else if (from == typeof(float))
			{
				value = Mathf.RoundToInt((float)value);
				return true;
			}
		}
		else if (to == typeof(float) && from == typeof(string) && float.TryParse((string)value, out num2))
		{
			value = num2;
			return true;
		}
		return false;
	}

	// Token: 0x040011EB RID: 4587
	[SerializeField]
	private Component mTarget;

	// Token: 0x040011EC RID: 4588
	[SerializeField]
	private string mName;

	// Token: 0x040011ED RID: 4589
	private FieldInfo mField;

	// Token: 0x040011EE RID: 4590
	private PropertyInfo mProperty;

	// Token: 0x040011EF RID: 4591
	private static int s_Hash = "PropertyBinding".GetHashCode();
}
