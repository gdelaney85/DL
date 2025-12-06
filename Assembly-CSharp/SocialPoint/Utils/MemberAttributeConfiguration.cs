using System;
using System.Collections.Generic;
using System.Reflection;

namespace SocialPoint.Utils
{
	// Token: 0x020005A3 RID: 1443
	public class MemberAttributeConfiguration<A> : IDisposable where A : Attribute
	{
		// Token: 0x06003185 RID: 12677 RVA: 0x000D7CA4 File Offset: 0x000D5EA4
		public MemberAttributeConfiguration(List<IMemberAttributeObserver<A>> prototypes = null)
		{
			this._observers = new Dictionary<A, IMemberAttributeObserver<A>>();
			if (prototypes == null)
			{
				prototypes = new List<IMemberAttributeObserver<A>>();
			}
			this._prototypes = prototypes;
		}

		// Token: 0x06003186 RID: 12678 RVA: 0x000D7CCC File Offset: 0x000D5ECC
		public virtual void Dispose()
		{
			foreach (IMemberAttributeObserver<A> memberAttributeObserver in this._prototypes)
			{
				memberAttributeObserver.Dispose();
			}
			this._prototypes.Clear();
			foreach (KeyValuePair<A, IMemberAttributeObserver<A>> keyValuePair in this._observers)
			{
				keyValuePair.Value.Dispose();
			}
			this._observers.Clear();
		}

		// Token: 0x06003187 RID: 12679 RVA: 0x000D7D9C File Offset: 0x000D5F9C
		public void AddObserver(IMemberAttributeObserver<A> observer)
		{
			if (observer == null)
			{
				throw new ArgumentNullException("observer");
			}
			if (!this._prototypes.Contains(observer))
			{
				this._prototypes.Add(observer);
			}
		}

		// Token: 0x06003188 RID: 12680 RVA: 0x000D7DD8 File Offset: 0x000D5FD8
		private object Apply(object prop, A attr)
		{
			IMemberAttributeObserver<A> memberAttributeObserver = null;
			if (!this._observers.TryGetValue(attr, out memberAttributeObserver))
			{
				foreach (IMemberAttributeObserver<A> memberAttributeObserver2 in this._prototypes)
				{
					if (memberAttributeObserver2.Supports(prop, attr))
					{
						memberAttributeObserver = (IMemberAttributeObserver<A>)memberAttributeObserver2.Clone();
						this._observers.Add(attr, memberAttributeObserver);
						break;
					}
				}
			}
			if (memberAttributeObserver != null)
			{
				return memberAttributeObserver.Apply(prop, attr);
			}
			throw new InvalidOperationException(string.Format("Could not find any way to manage object of type '{0}'.", prop.GetType().FullName));
		}

		// Token: 0x06003189 RID: 12681 RVA: 0x000D7EA0 File Offset: 0x000D60A0
		public void Apply(object obj)
		{
			if (obj == null)
			{
				return;
			}
			Type type = obj.GetType();
			foreach (PropertyInfo propertyInfo in type.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				foreach (object obj2 in propertyInfo.GetCustomAttributes(typeof(A), true))
				{
					A attr = (A)((object)obj2);
					object obj3 = propertyInfo.GetValue(obj, null);
					obj3 = this.Apply(obj3, attr);
					propertyInfo.SetValue(obj, obj3, null);
				}
			}
			foreach (FieldInfo fieldInfo in type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				foreach (object obj4 in fieldInfo.GetCustomAttributes(typeof(A), true))
				{
					A attr2 = (A)((object)obj4);
					object obj5 = fieldInfo.GetValue(obj);
					obj5 = this.Apply(obj5, attr2);
					fieldInfo.SetValue(obj, obj5);
				}
			}
		}

		// Token: 0x04002280 RID: 8832
		private const BindingFlags MemberBindingFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x04002281 RID: 8833
		private IList<IMemberAttributeObserver<A>> _prototypes;

		// Token: 0x04002282 RID: 8834
		private IDictionary<A, IMemberAttributeObserver<A>> _observers;
	}
}
