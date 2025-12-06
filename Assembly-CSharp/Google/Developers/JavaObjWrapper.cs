using System;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Google.Developers
{
	// Token: 0x0200011E RID: 286
	public class JavaObjWrapper
	{
		// Token: 0x060009BB RID: 2491 RVA: 0x00025B10 File Offset: 0x00023D10
		protected JavaObjWrapper()
		{
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x00025B18 File Offset: 0x00023D18
		public JavaObjWrapper(string clazzName)
		{
			this.raw = AndroidJNI.AllocObject(AndroidJNI.FindClass(clazzName));
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x00025B34 File Offset: 0x00023D34
		public JavaObjWrapper(IntPtr rawObject)
		{
			this.raw = rawObject;
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00025B44 File Offset: 0x00023D44
		public IntPtr RawObject
		{
			get
			{
				return this.raw;
			}
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x00025B4C File Offset: 0x00023D4C
		public void CreateInstance(string clazzName, params object[] args)
		{
			if (this.raw != IntPtr.Zero)
			{
				throw new Exception("Java object already set");
			}
			IntPtr intPtr = AndroidJNI.FindClass(clazzName);
			IntPtr constructorID = AndroidJNIHelper.GetConstructorID(intPtr, args);
			jvalue[] args2 = JavaObjWrapper.ConstructArgArray(args);
			this.raw = AndroidJNI.NewObject(intPtr, constructorID, args2);
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x00025BA0 File Offset: 0x00023DA0
		protected static jvalue[] ConstructArgArray(object[] theArgs)
		{
			object[] array = new object[theArgs.Length];
			for (int i = 0; i < theArgs.Length; i++)
			{
				if (theArgs[i] is JavaObjWrapper)
				{
					array[i] = ((JavaObjWrapper)theArgs[i]).raw;
				}
				else
				{
					array[i] = theArgs[i];
				}
			}
			jvalue[] array2 = AndroidJNIHelper.CreateJNIArgArray(array);
			for (int j = 0; j < theArgs.Length; j++)
			{
				if (theArgs[j] is JavaObjWrapper)
				{
					array2[j].l = ((JavaObjWrapper)theArgs[j]).raw;
				}
				else if (theArgs[j] is JavaInterfaceProxy)
				{
					IntPtr l = AndroidJNIHelper.CreateJavaProxy((AndroidJavaProxy)theArgs[j]);
					array2[j].l = l;
				}
			}
			if (array2.Length == 1)
			{
				for (int k = 0; k < array2.Length; k++)
				{
					Debug.Log(string.Concat(new object[]
					{
						"---- [",
						k,
						"] -- ",
						array2[k].l
					}));
				}
			}
			return array2;
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00025CC8 File Offset: 0x00023EC8
		public static T StaticInvokeObjectCall<T>(string type, string name, string sig, params object[] args)
		{
			IntPtr clazz = AndroidJNI.FindClass(type);
			IntPtr staticMethodID = AndroidJNI.GetStaticMethodID(clazz, name, sig);
			jvalue[] args2 = JavaObjWrapper.ConstructArgArray(args);
			IntPtr intPtr = AndroidJNI.CallStaticObjectMethod(clazz, staticMethodID, args2);
			ConstructorInfo constructor = typeof(T).GetConstructor(new Type[]
			{
				intPtr.GetType()
			});
			if (constructor != null)
			{
				return (T)((object)constructor.Invoke(new object[]
				{
					intPtr
				}));
			}
			if (typeof(T).IsArray)
			{
				return AndroidJNIHelper.ConvertFromJNIArray<T>(intPtr);
			}
			Debug.Log("Trying cast....");
			Type typeFromHandle = typeof(T);
			return (T)((object)Marshal.PtrToStructure(intPtr, typeFromHandle));
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00025D7C File Offset: 0x00023F7C
		public static void StaticInvokeCallVoid(string type, string name, string sig, params object[] args)
		{
			IntPtr clazz = AndroidJNI.FindClass(type);
			IntPtr staticMethodID = AndroidJNI.GetStaticMethodID(clazz, name, sig);
			jvalue[] args2 = JavaObjWrapper.ConstructArgArray(args);
			AndroidJNI.CallStaticVoidMethod(clazz, staticMethodID, args2);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00025DA8 File Offset: 0x00023FA8
		public static T GetStaticObjectField<T>(string clsName, string name, string sig)
		{
			IntPtr clazz = AndroidJNI.FindClass(clsName);
			IntPtr staticFieldID = AndroidJNI.GetStaticFieldID(clazz, name, sig);
			IntPtr staticObjectField = AndroidJNI.GetStaticObjectField(clazz, staticFieldID);
			ConstructorInfo constructor = typeof(T).GetConstructor(new Type[]
			{
				staticObjectField.GetType()
			});
			if (constructor != null)
			{
				return (T)((object)constructor.Invoke(new object[]
				{
					staticObjectField
				}));
			}
			Type typeFromHandle = typeof(T);
			return (T)((object)Marshal.PtrToStructure(staticObjectField, typeFromHandle));
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x00025E2C File Offset: 0x0002402C
		public static int GetStaticIntField(string clsName, string name)
		{
			IntPtr clazz = AndroidJNI.FindClass(clsName);
			IntPtr staticFieldID = AndroidJNI.GetStaticFieldID(clazz, name, "I");
			return AndroidJNI.GetStaticIntField(clazz, staticFieldID);
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00025E54 File Offset: 0x00024054
		public static string GetStaticStringField(string clsName, string name)
		{
			IntPtr clazz = AndroidJNI.FindClass(clsName);
			IntPtr staticFieldID = AndroidJNI.GetStaticFieldID(clazz, name, "Ljava/lang/String;");
			return AndroidJNI.GetStaticStringField(clazz, staticFieldID);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00025E7C File Offset: 0x0002407C
		public static float GetStaticFloatField(string clsName, string name)
		{
			IntPtr clazz = AndroidJNI.FindClass(clsName);
			IntPtr staticFieldID = AndroidJNI.GetStaticFieldID(clazz, name, "F");
			return AndroidJNI.GetStaticFloatField(clazz, staticFieldID);
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00025EA4 File Offset: 0x000240A4
		public void InvokeCallVoid(string name, string sig, params object[] args)
		{
			IntPtr objectClass = AndroidJNI.GetObjectClass(this.raw);
			IntPtr methodID = AndroidJNI.GetMethodID(objectClass, name, sig);
			jvalue[] args2 = JavaObjWrapper.ConstructArgArray(args);
			AndroidJNI.CallVoidMethod(this.raw, methodID, args2);
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00025EDC File Offset: 0x000240DC
		public T InvokeCall<T>(string name, string sig, params object[] args)
		{
			Type typeFromHandle = typeof(T);
			IntPtr objectClass = AndroidJNI.GetObjectClass(this.raw);
			IntPtr methodID = AndroidJNI.GetMethodID(objectClass, name, sig);
			jvalue[] args2 = JavaObjWrapper.ConstructArgArray(args);
			if (objectClass == IntPtr.Zero)
			{
				Debug.LogError("Cannot get rawClass object!");
				throw new Exception("Cannot get rawClass object");
			}
			if (methodID == IntPtr.Zero)
			{
				Debug.LogError("Cannot get method for " + name);
				throw new Exception("Cannot get method for " + name);
			}
			if (typeFromHandle == typeof(bool))
			{
				return (T)((object)AndroidJNI.CallBooleanMethod(this.raw, methodID, args2));
			}
			if (typeFromHandle == typeof(string))
			{
				return (T)((object)AndroidJNI.CallStringMethod(this.raw, methodID, args2));
			}
			if (typeFromHandle == typeof(int))
			{
				return (T)((object)AndroidJNI.CallIntMethod(this.raw, methodID, args2));
			}
			if (typeFromHandle == typeof(float))
			{
				return (T)((object)AndroidJNI.CallFloatMethod(this.raw, methodID, args2));
			}
			if (typeFromHandle == typeof(double))
			{
				return (T)((object)AndroidJNI.CallDoubleMethod(this.raw, methodID, args2));
			}
			if (typeFromHandle == typeof(byte))
			{
				return (T)((object)AndroidJNI.CallByteMethod(this.raw, methodID, args2));
			}
			if (typeFromHandle == typeof(char))
			{
				return (T)((object)AndroidJNI.CallCharMethod(this.raw, methodID, args2));
			}
			if (typeFromHandle == typeof(long))
			{
				return (T)((object)AndroidJNI.CallLongMethod(this.raw, methodID, args2));
			}
			if (typeFromHandle == typeof(short))
			{
				return (T)((object)AndroidJNI.CallShortMethod(this.raw, methodID, args2));
			}
			return this.InvokeObjectCall<T>(name, sig, args);
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x000260D4 File Offset: 0x000242D4
		public static T StaticInvokeCall<T>(string type, string name, string sig, params object[] args)
		{
			Type typeFromHandle = typeof(T);
			IntPtr clazz = AndroidJNI.FindClass(type);
			IntPtr staticMethodID = AndroidJNI.GetStaticMethodID(clazz, name, sig);
			jvalue[] args2 = JavaObjWrapper.ConstructArgArray(args);
			if (typeFromHandle == typeof(bool))
			{
				return (T)((object)AndroidJNI.CallStaticBooleanMethod(clazz, staticMethodID, args2));
			}
			if (typeFromHandle == typeof(string))
			{
				return (T)((object)AndroidJNI.CallStaticStringMethod(clazz, staticMethodID, args2));
			}
			if (typeFromHandle == typeof(int))
			{
				return (T)((object)AndroidJNI.CallStaticIntMethod(clazz, staticMethodID, args2));
			}
			if (typeFromHandle == typeof(float))
			{
				return (T)((object)AndroidJNI.CallStaticFloatMethod(clazz, staticMethodID, args2));
			}
			if (typeFromHandle == typeof(double))
			{
				return (T)((object)AndroidJNI.CallStaticDoubleMethod(clazz, staticMethodID, args2));
			}
			if (typeFromHandle == typeof(byte))
			{
				return (T)((object)AndroidJNI.CallStaticByteMethod(clazz, staticMethodID, args2));
			}
			if (typeFromHandle == typeof(char))
			{
				return (T)((object)AndroidJNI.CallStaticCharMethod(clazz, staticMethodID, args2));
			}
			if (typeFromHandle == typeof(long))
			{
				return (T)((object)AndroidJNI.CallStaticLongMethod(clazz, staticMethodID, args2));
			}
			if (typeFromHandle == typeof(short))
			{
				return (T)((object)AndroidJNI.CallStaticShortMethod(clazz, staticMethodID, args2));
			}
			return JavaObjWrapper.StaticInvokeObjectCall<T>(type, name, sig, args);
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00026244 File Offset: 0x00024444
		public T InvokeObjectCall<T>(string name, string sig, params object[] theArgs)
		{
			IntPtr objectClass = AndroidJNI.GetObjectClass(this.raw);
			IntPtr methodID = AndroidJNI.GetMethodID(objectClass, name, sig);
			jvalue[] args = JavaObjWrapper.ConstructArgArray(theArgs);
			IntPtr intPtr = AndroidJNI.CallObjectMethod(this.raw, methodID, args);
			if (intPtr.Equals(IntPtr.Zero))
			{
				return default(T);
			}
			ConstructorInfo constructor = typeof(T).GetConstructor(new Type[]
			{
				intPtr.GetType()
			});
			if (constructor != null)
			{
				return (T)((object)constructor.Invoke(new object[]
				{
					intPtr
				}));
			}
			Type typeFromHandle = typeof(T);
			return (T)((object)Marshal.PtrToStructure(intPtr, typeFromHandle));
		}

		// Token: 0x040007E1 RID: 2017
		private IntPtr raw;
	}
}
