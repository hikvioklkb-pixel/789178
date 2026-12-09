using System;
using System.Reflection;
using Engine;
using Engine.Graphics;
using Game;

namespace Elytron
{
    public static class ContentFix
    {
        public static T Get<T>(string name) where T : class
        {
            try
            {
                MethodInfo def = null;
                foreach (MethodInfo m in typeof(ContentManager).GetMethods())
                {
                    if (m.Name != "Get" || !m.IsGenericMethodDefinition) continue;
                    if (m.GetGenericArguments().Length != 1) continue;
                    ParameterInfo[] ps = m.GetParameters();
                    if (ps.Length == 0 || ps[0].ParameterType != typeof(string)) continue;
                    if (def == null || ps.Length < def.GetParameters().Length) def = m;
                }
                if (def == null) return null;
                MethodInfo closed = def.MakeGenericMethod(typeof(T));
                ParameterInfo[] cps = closed.GetParameters();
                object[] args = new object[cps.Length];
                args[0] = name;
                for (int i = 1; i < cps.Length; i++)
                {
                    Type t = cps[i].ParameterType;
                    if (t.IsByRef) t = t.GetElementType();
                    if (t == typeof(bool)) args[i] = false;
                    else if (t.IsValueType) args[i] = Activator.CreateInstance(t);
                    else args[i] = null;
                }
                return closed.Invoke(null, args) as T;
            }
            catch (Exception e)
            {
                Log.Warning("[Elytron] ContentFix.Get failed: " + name + " : " + e.Message);
                return null;
            }
        }
    }
}
