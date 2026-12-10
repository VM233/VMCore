using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace VMFramework.Core
{
    public static class AssemblyUtility
    {
        public static IReadOnlyList<Assembly> GetLoadedAssemblies()
        {
#if UNITY_6000_6_OR_NEWER
            return UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies();
#else
            return AppDomain.CurrentDomain.GetAssemblies();
#endif
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IReadOnlyCollection<string> GetNamespaces(this Assembly assembly)
        {
            var namespaces = new HashSet<string>();

            foreach (var type in assembly.GetTypes())
            {
                namespaces.Add(type.Namespace);
            }
            
            return namespaces;
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Assembly GetAssembly(this string assemblyName)
        {
            var assemblies = GetLoadedAssemblies();
            return assemblies.FirstOrDefault(assembly =>
                assembly.GetName().Name == assemblyName);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Assembly GetAssemblyStrictly(this string assemblyName)
        {
            var result = assemblyName.GetAssembly();

            if (result == null)
            {
                throw new InvalidOperationException($"未找到Assembly:{assemblyName}");
            }

            return result;
        }
    }
}
