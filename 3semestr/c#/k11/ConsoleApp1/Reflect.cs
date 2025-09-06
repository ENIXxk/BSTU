using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

public static class Reflect
{
    public static void GetNameAssembly(Type className)
    {
        Assembly assmb = className.Assembly;
        Console.WriteLine($"Имя сборки {assmb}");
    }
    public static bool ExistPublic(Type className)
    {
        ConstructorInfo[] info = className.GetConstructors(BindingFlags.Public | BindingFlags.Static);
        if (info.Length > 1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public static IEnumerable<string> GetPublicMethods(Type classType)
    {
        MethodInfo[] methods = classType.GetMethods(BindingFlags.Public | BindingFlags.Static);
        List<string> methodNames = new List<string>();
        foreach (var method in methods)
        {
            methodNames.Add(method.Name);
        }
        return methodNames;
    }
    public static IEnumerable<string> GetFieldsProps(Type className)
    {
        FieldInfo[] fields = className.GetFields();
        PropertyInfo[] props = className.GetProperties();
        List<string> list = new List<string>();
        foreach (var field in fields) { 
            list.Add(field.Name);
        }
        foreach (var prop in props)
        {
            list.Add(prop.Name);
        }
        return list;
    }
    public static IEnumerable<string> GetImplIntrfs(Type className)
    {
        Type[] interfaces = className.GetInterfaces();
        List<string> listI = new List<string>();
        foreach (var infc in interfaces) {
            listI.Add(infc.Name);
        }
        return listI;
    }
    public static List<string> GetMethodsWithParams(Type className, Type paramIn) {
        List<string> list = new List<string>();
        MethodInfo[] methods = className.GetMethods();
        foreach (var method in methods)
        {
            ParameterInfo[] parameters = method.GetParameters();  
            foreach(var param in parameters)
            {
                if (param.ParameterType == paramIn)
                {
                    list.Add(method.Name);
                }
            }
        }
        return list;
    }

    ////

    public static object Invoke(object obj, string methodName, string filePath)
    {
        Type classType = obj.GetType();
        MethodInfo methodInfo = classType.GetMethod(methodName);
        ParameterInfo[] parameters = methodInfo?.GetParameters();
        object[] paramValues;
        if (File.Exists(filePath))
        {
            var lines = File.ReadAllLines(filePath);
            paramValues = new object[parameters.Length];

            for (int i = 0; i < parameters.Length; i++)
            {
                if (i < lines.Length)
                {
                    paramValues[i] = Convert.ChangeType(lines[i], parameters[i].ParameterType);}
                else
                {paramValues[i] = GenerateValue(parameters[i].ParameterType);}
            }
        }
        else
        {
            paramValues = parameters?.Select(p => GenerateValue(p.ParameterType)).ToArray();
        }
        return methodInfo?.Invoke(obj, paramValues);
    }

    //////////////////////////////////////////////

    public static T Create<T>() where T : new()
    {
        return new T();
    }

    public static object Create(Type type)
    {
        ConstructorInfo[] constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
        ConstructorInfo constructor = constructors.First();
        ParameterInfo[] parameters = constructor.GetParameters();
        if (parameters.Length == 0)
        {
            return constructor.Invoke(null);
        }
        else
        {
            object[] paramValues = new object[parameters.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                paramValues[i] = GenerateValue(parameters[i].ParameterType);
            }
            return constructor.Invoke(paramValues);
        }
    }

    private static object GenerateValue(Type type)
    {
        if (type == typeof(int)) return new Random().Next(1, 100);
        if (type == typeof(string)) return "Some String";
        if (type == typeof(double)) return new Random().NextDouble() * 100;
        if (type == typeof(bool)) return true;
        throw new NotSupportedException($"Тип не поддерживается.");
    }

}
