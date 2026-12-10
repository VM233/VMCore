using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using VMFramework.Core.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using System.Linq;
using System.Globalization;

namespace VMFramework.Core
{
    public static class ReflectionUtility
    {
        public const BindingFlags ALL_FIELDS_FLAGS = BindingFlags.Public | BindingFlags.NonPublic |
                                                             BindingFlags.Instance | BindingFlags.Static;

        public const BindingFlags ALL_STATIC_FIELDS_FLAGS = BindingFlags.Public | BindingFlags.NonPublic |
                                                             BindingFlags.Static;

        public const BindingFlags ALL_INSTANCE_FIELDS_FLAGS = BindingFlags.Public | BindingFlags.NonPublic |
                                                             BindingFlags.Instance;

        public const BindingFlags ALL_PROPERTIES_FLAGS = BindingFlags.Public |
                                                                 BindingFlags.NonPublic |
                                                                 BindingFlags.Instance | BindingFlags.Static;

        #region GetCopy



        #endregion

        #region Other

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsSystemType(this Type type)
        {
            if (type?.Namespace == null)
            {
                return false;
            }

            return type.Namespace == "System" ||
                   type.Namespace.StartsWith("System.");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsUnityType(this Type type)
        {
            if (type == null)
            {
                return false;
            }

            return type.Namespace == "UnityEngine" ||
                   type.Namespace.StartsWith("UnityEngine.");
        }

        #endregion

        // [MethodImpl(MethodImplOptions.AggressiveInlining)]
        // public static TAttribute GetAttribute<TAttribute>(this MemberInfo member, bool inherit)
        //     where TAttribute : Attribute
        // {
        //     return member.GetCustomAttributes<TAttribute>(inherit).FirstOrDefault();
        // }
        //
        // [MethodImpl(MethodImplOptions.AggressiveInlining)]
        // public static bool HasAttribute<TAttribute>(this MemberInfo member, bool inherit)
        //     where TAttribute : Attribute
        // {
        //     return member.GetAttribute<TAttribute>(inherit) != null;
        // }
        //
        // [MethodImpl(MethodImplOptions.AggressiveInlining)]
        // public static bool TryGetAttribute<TAttribute>(this MemberInfo member,
        //     bool inherit, out TAttribute attribute) where TAttribute : Attribute
        // {
        //     attribute = member.GetAttribute<TAttribute>(inherit);
        //     return attribute != null;
        // }

        #region From Attribute Provider

        #region Has Attribute

        public static bool HasAttribute<T>(this ICustomAttributeProvider member,
            bool includingInherit) where T : Attribute
        {
            return member.GetAttributes<T>(includingInherit).Any();
        }

        public static bool HasAttribute(this ICustomAttributeProvider member,
            bool includingInherit)
        {
            return member.HasAttribute<Attribute>(includingInherit);
        }

        #endregion

        #region Get Attribute

        public static T GetAttribute<T>(this ICustomAttributeProvider member,
            bool includingInherit) where T : Attribute
        {
            return member.GetAttributes<T>(includingInherit).FirstOrDefault();
        }

        public static Attribute GetAttribute(this ICustomAttributeProvider member,
            bool includingInherit)
        {
            return member.GetAttribute<Attribute>(includingInherit);
        }

        #endregion

        #region Try Get Attribute

        public static bool TryGetAttribute<T>(this ICustomAttributeProvider member,
            bool includingInherit, out T attribute) where T : Attribute
        {
            attribute = member.GetAttributes<T>(includingInherit).FirstOrDefault();
            return attribute != null;
        }

        #endregion

        #region Get Attributes

        public static IEnumerable<T> GetAttributes<T>(
            this ICustomAttributeProvider member,
            bool includingInherit)
            where T : Attribute
        {
            try
            {
                return member.GetCustomAttributes(typeof(T), includingInherit)
                    .Cast<T>();
            }
            catch
            {
                return Array.Empty<T>();
            }
        }

        public static IEnumerable<Attribute> GetAttributes(
            this ICustomAttributeProvider member, bool includingInherit)
        {
            try
            {
                return member.GetAttributes<Attribute>(includingInherit);
            }
            catch
            {
                return Enumerable.Empty<Attribute>();
            }
        }

        #endregion

        #endregion

        #region Static

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<FieldInfo> GetStaticFields(this Type type)
        {
            return type.GetFields(ALL_STATIC_FIELDS_FLAGS);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FieldInfo GetStaticFieldByName(this Type type, string fieldName)
        {
            return type.GetFieldByName(fieldName, ALL_STATIC_FIELDS_FLAGS);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetStaticFieldValueByName<T>(this Type type, string fieldName)
        {
            T result = default;
            var field = type.GetStaticFieldByName(fieldName);
            if (field != null)
            {
                result = (T)field.GetValue(null);
            }

            return result;
        }

        #endregion

        #region Get By Return Type

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<TReturnType> GetFieldsValueByReturnType<TReturnType>(this object obj,
            BindingFlags bindingFlags = ALL_FIELDS_FLAGS) where TReturnType : class
        {
            foreach (var fieldInfo in obj.GetType().GetFieldsByReturnType(typeof(TReturnType), bindingFlags))
            {
                yield return fieldInfo.GetValue(obj) as TReturnType;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<FieldInfo> GetFieldsByReturnType(this Type type,
            Type returnType,
            BindingFlags bindingFlags = ALL_FIELDS_FLAGS)
        {
            return type.GetFields(bindingFlags).Where(fieldInfo =>
                fieldInfo.FieldType.IsDerivedFrom(returnType, true));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<FieldInfo> GetFieldsByReturnType<TReturnType>(this Type type,
            BindingFlags bindingFlags = ALL_FIELDS_FLAGS)
        {
            return type.GetFields(bindingFlags).Where(fieldInfo =>
                fieldInfo.FieldType.IsDerivedFrom(typeof(TReturnType), true));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FieldInfo GetFieldByReturnType(this Type type, Type returnType,
            BindingFlags bindingFlags = ALL_FIELDS_FLAGS)
        {
            return type.GetFieldsByReturnType(returnType, bindingFlags)
                .FirstOrDefault();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasFieldByReturnType(this Type type, Type returnType,
            BindingFlags bindingFlags = ALL_FIELDS_FLAGS)
        {
            return type.GetFieldByReturnType(returnType, bindingFlags) != null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static object GetFieldValueByReturnType(this Type type,
            Type returnType, object targetObject,
            BindingFlags bindingFlags = ALL_FIELDS_FLAGS)
        {
            var field = type.GetFieldByReturnType(returnType, bindingFlags);

            return field?.GetValue(targetObject);
        }

        #endregion

        #region GetByName

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryGetFieldByName(this Type type, string name,
            out FieldInfo fieldInfo,
            BindingFlags bindingFlags = BindingFlags.NonPublic | BindingFlags.Instance |
                                        BindingFlags.Public | BindingFlags.Static)
        {
            fieldInfo = type.GetFieldByName(name, bindingFlags);
            return fieldInfo != null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FieldInfo GetFieldByName(this Type type, string fieldName,
            BindingFlags bindingFlags = ALL_FIELDS_FLAGS)
        {
            return type.GetField(fieldName, bindingFlags);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetFieldValueByName<T>(this object obj, string fieldName,
            BindingFlags bindingFlags = ALL_FIELDS_FLAGS)
        {
            T result = default;
            var field = obj.GetType().GetFieldByName(fieldName, bindingFlags);
            if (field != null)
            {
                result = (T)field.GetValue(obj);
            }

            return result;
        }

        public static bool HasFieldByName(this Type type, string fieldName,
            BindingFlags bindingFlags = ALL_FIELDS_FLAGS)
        {
            return type.GetField(fieldName, bindingFlags) != null;
        }

        #endregion

        #region SetByName

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool SetFieldValueByName(this object obj, string fieldName,
            object value)
        {
            var fieldInfo = obj.GetType().GetFieldByName(fieldName);

            if (fieldInfo != null)
            {
                fieldInfo.SetValue(obj, value);
                return true;
            }

            throw new ArgumentException($"没有找到名为{fieldName}的字段");
        }

        #endregion

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<(FieldInfo, object)> GetAllFieldValues(
            this object obj,
            BindingFlags bindingFlags = ALL_FIELDS_FLAGS)
        {
            foreach (var fieldInfo in obj.GetType().GetFields(bindingFlags))
            {
                var value = fieldInfo.GetValue(obj);
                yield return (fieldInfo, value);
            }
        }

        #region By Name

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetMethodValueByName<T>(this object obj, string methodName,
            params object[] parameters)
        {
            T result = default;
            MethodInfo method = obj.GetType().GetMethodByName(methodName);
            if (method != null)
            {
                result = (T)method.Invoke(obj, parameters);
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void InvokeMethodByName(this object obj, string methodName,
            params object[] parameters)
        {
            MethodInfo method = obj.GetType().GetMethod(methodName,
                BindingFlags.Instance | BindingFlags.NonPublic |
                BindingFlags.Public | BindingFlags.Static);
            if (method != null)
            {
                method.Invoke(obj, parameters);
            }
            else
            {
                throw new ArgumentException($"没有找到名为{methodName}的方法");
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static MethodInfo GetMethodByName(this Type type, string methodName,
            BindingFlags bindingFlags =
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public | BindingFlags.Static)
        {
            return type.GetMethod(methodName, bindingFlags);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasMethodByName(this Type type, string methodName,
            BindingFlags bindingFlags =
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public | BindingFlags.Static)
        {
            return type.GetMethodByName(methodName, bindingFlags) != null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryGetMethodByName(this Type type, string methodName,
            out MethodInfo methodInfo,
            BindingFlags bindingFlags =
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public | BindingFlags.Static)
        {
            methodInfo = type.GetMethodByName(methodName, bindingFlags);
            return methodInfo != null;
        }

        #endregion

        #region By Attribute

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasMethodByAttribute<TAttribute>(this Type type,
            bool attributeInherit)
            where TAttribute : Attribute
        {
            return type.GetMethods()
                .Any(methodInfo => methodInfo.HasAttribute<TAttribute>(attributeInherit));
        }

        #endregion

        #region Static

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<MethodInfo> GetStaticMethods(this Type type)
        {
            return type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic |
                                      BindingFlags.Static);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<MethodInfo> GetStaticMethodsByAttribute<TAttribute>(
            this Type type, bool inherit) where TAttribute : Attribute
        {
            return GetStaticMethods(type).Where(methodInfo =>
                methodInfo.HasAttribute<TAttribute>(inherit));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static MethodInfo GetStaticMethodByAttribute<TAttribute>(
            this Type type, bool inherit) where TAttribute : Attribute
        {
            return type.GetStaticMethodsByAttribute<TAttribute>(inherit)
                .FirstOrDefault();
        }

        #endregion

        #region Static

        /// <summary>
        /// 不包含基类
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<PropertyInfo> GetStaticProperties(this Type type)
        {
            return type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic |
                                      BindingFlags.Static);
        }

        /// <summary>
        /// 包含基类，但不包含父接口或者泛型父类
        /// </summary>
        /// <param name="type"></param>
        /// <param name="includingSelf"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<PropertyInfo> GetAllStaticProperties(
            this Type type, bool includingSelf = true)
        {
            foreach (var t in type.GetAllBaseTypes(includingSelf, false, false))
            {
                foreach (var propertyInfo in t.GetStaticProperties())
                {
                    yield return propertyInfo;
                }
            }
        }

        /// <summary>
        /// 包含基类，但不包含父接口或者泛型父类
        /// </summary>
        /// <param name="type"></param>
        /// <param name="returnType"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<PropertyInfo> GetAllStaticPropertiesByReturnType(
            this Type type, Type returnType)
        {
            return GetAllStaticProperties(type)
                .Where(propertyInfo =>
                    propertyInfo.PropertyType.IsDerivedFrom(returnType, true));
        }

        /// <summary>
        /// 包含基类，但不包含父接口或者泛型父类
        /// </summary>
        /// <param name="type"></param>
        /// <param name="returnType"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<object> GetAllStaticPropertyValuesByReturnType(
            this Type type, Type returnType)
        {
            return GetAllStaticPropertiesByReturnType(type, returnType)
                .Select(targetType => targetType.GetValue(null));
        }

        #endregion

        #region GetByReturnType

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<PropertyInfo> GetPropertiesByReturnType(
            this Type type, Type returnType,
            BindingFlags bindingFlags =
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public | BindingFlags.Static)
        {
            var result =
                type.GetProperties(bindingFlags).Where(propertyInfo =>
                    propertyInfo.PropertyType.IsDerivedFrom(returnType, true));
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyInfo GetPropertyByReturnType(this Type type,
            Type returnType,
            BindingFlags bindingFlags =
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public | BindingFlags.Static)
        {
            return type.GetPropertiesByReturnType(returnType, bindingFlags)
                .FirstOrDefault();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasPropertyByReturnType(this Type type, Type returnType,
            BindingFlags bindingFlags =
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public | BindingFlags.Static)
        {
            return type.GetPropertyByReturnType(returnType, bindingFlags) != null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static object GetPropertyValueByReturnType(this Type type,
            Type returnType, object targetObject,
            BindingFlags bindingFlags =
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public | BindingFlags.Static)
        {
            var property = type.GetPropertyByReturnType(returnType, bindingFlags);

            return property?.GetValue(targetObject);
        }

        #endregion

        #region GetByName

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryGetPropertyByName(this Type type, string name,
            out PropertyInfo propertyInfo,
            BindingFlags bindingFlags =
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public | BindingFlags.Static)
        {
            propertyInfo = type.GetPropertyByName(name, bindingFlags);
            return propertyInfo != null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyInfo GetPropertyByName(this Type type, string name,
            BindingFlags bindingFlags =
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public | BindingFlags.Static)
        {
            return type.GetProperty(name, bindingFlags);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetPropertyValueByName<T>(this object obj,
            string propertyName, BindingFlags bindingFlags =
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public | BindingFlags.Static)
        {
            T result = default;
            var property =
                obj.GetType().GetPropertyByName(propertyName, bindingFlags);
            if (property != null)
            {
                result = (T)property.GetValue(obj);
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasPropertyByName(this Type type, string name,
            BindingFlags bindingFlags =
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public | BindingFlags.Static)
        {
            return type.GetProperty(name, bindingFlags) != null;
        }

        #endregion

        #region GetByAttribute

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasPropertyByAttribute<TAttribute>(this Type type,
            bool attributeInherit, BindingFlags bindingFlags =
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public | BindingFlags.Static)
            where TAttribute : Attribute
        {
            return type
                .GetPropertyByAttribute<TAttribute>(attributeInherit, bindingFlags)
                .Any();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<PropertyInfo> GetPropertyByAttribute<TAttribute>(
            this Type type, bool attributeInherit,
            BindingFlags bindingFlags =
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public | BindingFlags.Static)
            where TAttribute : Attribute
        {
            return type.GetProperties(bindingFlags).Where(methodInfo =>
                methodInfo.HasAttribute<TAttribute>(attributeInherit));
        }

        #endregion

        /// <summary>
        /// 获取对象所有的Property的值，但不包含父对象的Static Property
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="bindingFlags"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<(PropertyInfo, object)> GetAllPropertyValues(
            this object obj,
            BindingFlags bindingFlags =
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public | BindingFlags.Static)
        {
            foreach (var propertyInfo in obj.GetType().GetProperties(bindingFlags))
            {
                var value = propertyInfo.GetValue(obj);
                yield return (propertyInfo, value);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsVirtual(this PropertyInfo propertyInfo)
        {
            var getMethod = propertyInfo?.GetMethod;
            if (getMethod == null)
            {
                return false;
            }

            return getMethod.IsVirtual;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsOverride(this PropertyInfo propertyInfo)
        {
            var baseType = propertyInfo.DeclaringType?.BaseType;
            if (baseType == null)
            {
                return false;
            }

            if (propertyInfo.IsVirtual() == false)
            {
                return false;
            }

            var baseProperty = baseType.GetProperty(propertyInfo.Name,
                BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Public);

            return !baseProperty.IsVirtual();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<Type> GetAllClasses(this Assembly assembly)
        {
            foreach (var type in assembly.GetTypes())
            {
                if (type.IsClass)
                {
                    yield return type;
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<Type> GetAllClasses(this IEnumerable<Assembly> assemblies)
        {
            return assemblies.SelectMany(assembly => assembly.GetAllClasses());
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<Type> GetAllStaticClasses(this Assembly assembly)
        {
            foreach (var type in assembly.GetTypes())
            {
                if (type.IsClass == false)
                {
                    continue;
                }

                if (type.IsStatic() == false)
                {
                    continue;
                }

                yield return type;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<Type> GetAllStaticClasses(this IEnumerable<Assembly> assemblies)
        {
            return assemblies.SelectMany(assembly => assembly.GetAllStaticClasses());
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T ConvertTo<T>(this object value) => (T)Convert.ChangeType(value, typeof(T));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void TryCreateInstance<TValue>(ref TValue value)
        {
            if (value != null)
            {
                return;
            }

            if (typeof(TValue).IsValueType)
            {
                return;
            }

            if (typeof(TValue).IsInterface)
            {
                return;
            }

            if (typeof(TValue).IsDerivedFrom<Object>(true))
            {
                return;
            }

            if (typeof(TValue) == typeof(string))
            {
                value = (TValue)(object)string.Empty;
            }

            value = (TValue)Activator.CreateInstance(typeof(TValue));
        }

        /// <summary>
        /// 尝试创建一个实例
        /// 如果是值类型，返回default
        /// 如果是UnityEngine.Object的派生类，返回null
        /// 如果是string，返回string.Empty
        /// 其他情况，返回Activator.CreateInstance(type)
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static object TryCreateInstance(this Type type)
        {
            if (type.IsValueType)
            {
                return default;
            }

            if (type.IsDerivedFrom<Object>(true))
            {
                return null;
            }

            if (type == typeof(string))
            {
                return string.Empty;
            }

            return Activator.CreateInstance(type);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static object CreateInstance(this Type type)
        {
            return Activator.CreateInstance(type);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T CreateInstance<T>()
        {
            return (T)Activator.CreateInstance(typeof(T));
        }

        #region Get Derived Classes

        private static readonly Dictionary<Assembly, Dictionary<Type, List<Type>>>
            derivedClassesCache = new();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<Type> GetDerivedClasses(this Type baseType, Assembly assembly,
            bool includingSelf, bool includingGenericDefinition)
        {
            if (derivedClassesCache.TryGetValue(assembly, out var cache) == false)
            {
                cache = new Dictionary<Type, List<Type>>();
                derivedClassesCache[assembly] = cache;
            }

            if (cache.TryGetValue(baseType, out var derivedTypes) == false)
            {
                derivedTypes = new List<Type>();

                if (baseType.IsInterface)
                {
                    foreach (var t in assembly.GetTypes())
                    {
                        if (t.GetInterfaces().Contains(baseType))
                        {
                            derivedTypes.Add(t);
                        }
                    }
                }
                else
                {
                    foreach (Type t in assembly.GetAllClasses())
                    {
                        if (baseType.IsAssignableFrom(t))
                        {
                            derivedTypes.Add(t);
                            continue;
                        }

                        if (baseType.IsGenericTypeDefinition)
                        {
                            if (t.GetAllBaseTypes(false, false, true).Contains(baseType))
                            {
                                derivedTypes.Add(t);
                            }
                        }
                    }
                }

                cache[baseType] = derivedTypes;
            }

            foreach (Type t in derivedTypes)
            {
                if (includingSelf == false && t == baseType)
                {
                    continue;
                }

                if (includingGenericDefinition == false && t.IsGenericTypeDefinition)
                {
                    continue;
                }

                yield return t;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<Type> GetDerivedClasses(this Type baseType,
            IEnumerable<Assembly> assemblies, bool includingSelf, bool includingGenericDefinition)
        {
            foreach (var assembly in assemblies)
            {
                foreach (var derivedClass in GetDerivedClasses(baseType, assembly, includingSelf,
                             includingGenericDefinition))
                {
                    yield return derivedClass;
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<Type> GetDerivedClasses(this Type baseType, bool includingSelf,
            bool includingGenericDefinition)
        {
            return GetDerivedClasses(baseType, AssemblyUtility.GetLoadedAssemblies(), includingSelf,
                includingGenericDefinition);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<Type> GetDerivedInstantiableClasses(this Type baseType, bool includingSelf)
        {
            return GetDerivedClasses(baseType, includingSelf, false).ExcludeAbstractAndInterface();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<T> GetInstancesOfDerivedClasses<T>(bool includingSelf)
        {
            foreach (var type in typeof(T).GetDerivedInstantiableClasses(includingSelf))
            {
                yield return (T)type.CreateInstance();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddInstancesOfDerivedClasses<T>(this ICollection<T> collection, bool includingSelf)
        {
            collection.AddRange(GetInstancesOfDerivedClasses<T>(includingSelf));
        }

        #endregion

        #region IsDerivedFrom

        /// <summary>
        /// Determines whether the specified derivedType is derived from the specified parentType.
        /// If includingSelf is true, the derivedType is also considered to be derived from itself.
        /// If includingGenericDefinition is true, the derivedType is also considered to be derived from
        /// its parent type's generic definition.
        /// </summary>
        /// <param name="derivedType"></param>
        /// <param name="parentType"></param>
        /// <param name="includingSelf"></param>
        /// <param name="includingGenericDefinition"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsDerivedFrom(this Type derivedType, Type parentType, bool includingSelf,
            bool includingGenericDefinition)
        {
            if (derivedType == null)
            {
                return false;
            }

            if (parentType.IsAssignableFrom(derivedType))
            {
                return true;
            }

            if (derivedType.IsInterface && parentType.IsInterface == false)
            {
                return false;
            }

            if (parentType.IsInterface)
            {
                if (includingGenericDefinition)
                {
                    foreach (var parentInterface in derivedType.GetInterfaces())
                    {
                        if (parentInterface == parentType)
                        {
                            return true;
                        }

                        if (parentInterface.IsGenericType && parentInterface.GetGenericTypeDefinition() == parentType)
                        {
                            return true;
                        }
                    }

                    return false;
                }

                return derivedType.GetInterfaces().Contains(parentType);
            }

            if (includingGenericDefinition)
            {
                foreach (var type in derivedType.GetAllBaseTypes(includingSelf, false, true))
                {
                    if (type == parentType) return true;
                }

                return false;
            }

            return false;
        }

        /// <summary>
        /// Determines whether the specified derivedType is derived from the specified parentType.
        /// If includingSelf is true, the derivedType is also considered to be derived from itself.
        /// </summary>
        /// <param name="derivedType"></param>
        /// <param name="parentType"></param>
        /// <param name="includingSelf"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsDerivedFrom(this Type derivedType, Type parentType, bool includingSelf)
        {
            return derivedType.IsDerivedFrom(parentType, includingSelf, false);
        }

        /// <summary>
        /// Determines whether the specified derivedType is derived from any of the specified parentTypes.
        /// If includingSelf is true, the derivedType is also considered to be derived from itself.
        /// If includingGenericDefinition is true, the derivedType is also considered to be derived from
        /// its parent type's generic definition.
        /// </summary>
        /// <param name="derivedType"></param>
        /// <param name="parentTypes"></param>
        /// <param name="includingSelf"></param>
        /// <param name="includingGenericDefinition"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsDerivedFromAny(this Type derivedType, IEnumerable<Type> parentTypes,
            bool includingSelf, bool includingGenericDefinition = false)
        {
            return parentTypes.Any(parentType =>
                derivedType.IsDerivedFrom(parentType, includingSelf, includingGenericDefinition));
        }

        /// <summary>
        /// Determines whether the specified derivedType is derived from all of the specified parentTypes.
        /// If includingSelf is true, the derivedType is also considered to be derived from itself.
        /// If includingGenericDefinition is true, the derivedType is also considered to be derived from
        /// its parent type's generic definition.
        /// </summary>
        /// <param name="derivedType"></param>
        /// <param name="parentTypes"></param>
        /// <param name="includingSelf"></param>
        /// <param name="includingGenericDefinition"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsDerivedFromAll(this Type derivedType, IEnumerable<Type> parentTypes,
            bool includingSelf, bool includingGenericDefinition = false)
        {
            return parentTypes.All(parentType =>
                derivedType.IsDerivedFrom(parentType, includingSelf, includingGenericDefinition));
        }

        /// <summary>
        /// Determines whether the specified derivedType is derived from the specified parentType.
        /// If includingSelf is true, the derivedType is also considered to be derived from itself.
        /// </summary>
        /// <param name="derivedType"></param>
        /// <param name="includingSelf"></param>
        /// <typeparam name="TParent"></typeparam>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsDerivedFrom<TParent>(this Type derivedType, bool includingSelf)
        {
            return derivedType.IsDerivedFrom(typeof(TParent), includingSelf);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsDerivedFrom<TParent>(this Type derivedType, bool includingSelf,
            bool includingGenericDefinition)
        {
            return derivedType.IsDerivedFrom(typeof(TParent), includingSelf, includingGenericDefinition);
        }

        #endregion

        #region Get Base Types

        public static IEnumerable<Type> GetBaseTypes(this Type type, bool includingInterfaces,
            bool includingGenericDefinition)
        {
            if (type == null)
            {
                yield break;
            }

            if (type.BaseType != null)
            {
                yield return type.BaseType;

                if (includingGenericDefinition && type.BaseType.IsGenericType)
                {
                    yield return type.BaseType.GetGenericTypeDefinition();
                }
            }

            if (includingInterfaces)
            {
                foreach (var interfaceType in type.GetInterfaces())
                {
                    yield return interfaceType;

                    if (includingGenericDefinition && interfaceType.IsGenericType)
                    {
                        yield return interfaceType.GetGenericTypeDefinition();
                    }
                }
            }
        }

        public static IEnumerable<Type> GetAllBaseTypes(this Type type, bool includingSelf,
            bool includingInterfaces, bool includingGenericDefinition)
        {
            if (type == null)
            {
                yield break;
            }

            IEnumerable<Type> GetParents(Type derivedType)
            {
                if (derivedType.BaseType != null)
                {
                    yield return derivedType.BaseType;

                    if (includingGenericDefinition && derivedType.BaseType.IsGenericType)
                    {
                        yield return derivedType.BaseType.GetGenericTypeDefinition();
                    }
                }

                if (includingInterfaces)
                {
                    foreach (var interfaceType in derivedType.GetInterfaces())
                    {
                        yield return interfaceType;

                        if (includingGenericDefinition && interfaceType.IsGenericType)
                        {
                            yield return interfaceType.GetGenericTypeDefinition();
                        }
                    }
                }
            }

            if (includingSelf && includingGenericDefinition && type.IsGenericType)
            {
                yield return type.GetGenericTypeDefinition();
            }

            foreach (var parentType in type.PreorderTraverse(includingSelf, GetParents))
            {
                yield return parentType;
            }
        }

        public static IEnumerable<Type> GetAllBaseTypes(this Type type, bool includingSelf,
            bool includingInterfaces, bool includingGenericDefinitions, bool includingGeneric)
        {
            foreach (var baseType in type.GetAllBaseTypes(includingSelf, includingInterfaces,
                         includingGenericDefinitions))
            {
                if (baseType.IsGenericType && includingGeneric == false)
                {
                    continue;
                }

                yield return baseType;
            }
        }

        #endregion

        #region Field Info

        public static bool IsReadOnly(this FieldInfo field)
        {
            return field.IsInitOnly || field.IsLiteral;
        }

        public static bool IsConstant(this FieldInfo field)
        {
            return field.IsReadOnly() && field.IsStatic;
        }

        #endregion

        #region Property Info

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsStatic(this PropertyInfo propertyInfo)
        {
            if (!propertyInfo.CanRead)
            {
                return propertyInfo.GetSetMethod(nonPublic: true).IsStatic;
            }

            return propertyInfo.GetGetMethod(nonPublic: true).IsStatic;
        }

        #endregion

        #region Event Info

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsStatic(this EventInfo eventInfo)
        {
            return eventInfo.GetRaiseMethod(nonPublic: true).IsStatic;
        }

        #endregion

        #region Type

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsStatic(this Type type)
        {
            return type.IsAbstract && type.IsSealed;
        }

        #endregion

        #region Member Info

        public static bool IsStatic(this MemberInfo memberInfo)
        {
            if (memberInfo == null)
            {
                throw new ArgumentNullException(nameof(memberInfo));
            }

            if (memberInfo is FieldInfo fieldInfo)
            {
                return fieldInfo.IsStatic;
            }

            if (memberInfo is PropertyInfo propertyInfo)
            {
                propertyInfo.IsStatic();
            }

            if (memberInfo is MethodBase methodBase)
            {
                return methodBase.IsStatic;
            }

            if (memberInfo is EventInfo eventInfo)
            {
                return eventInfo.IsStatic();
            }

            if (memberInfo is Type type)
            {
                return type.IsStatic();
            }

            string message = string.Format(CultureInfo.InvariantCulture,
                "Unable to determine IsStatic for " +
                "member {0}.{1}MemberType was {2} " +
                "but only fields, properties, methods, events and types are supported.",
                memberInfo.DeclaringType?.FullName, memberInfo.Name,
                memberInfo.GetType().FullName);
            throw new NotSupportedException(message);
        }

        #endregion
    }
}
