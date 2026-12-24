#nullable enable

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace StationGodMCP.Pure.Ui;

/// <summary>
/// The methods an object was given to run: those of its class that others call by a base or an interface, and those held
/// in its fields, by themselves, in a list or a table, or inside what an anonymous method took along. Never throws.
/// </summary>
internal static class RegisteredMethods
{
    private const int Depth = 4;
    private const int MostOfAList = 500;

    private const BindingFlags Own = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic |
                                     BindingFlags.DeclaredOnly;

    /// <param name="counts">Whether code of this assembly counts.</param>
    internal static void Add(object held, Func<Assembly, bool> counts, List<MethodBase> found)
    {
        try
        {
            Look(held, counts, found, new HashSet<object>(ByReference.Instance), 0);
        }
        catch (Exception)
        {
            // Type.GetMethods or GetFields of a class that names an assembly that is not there: what was found so far counts.
        }
    }

    private static void Look(object? held, Func<Assembly, bool> counts, List<MethodBase> found, HashSet<object> seen, int depth)
    {
        if (held == null || held is string || held.GetType().IsPrimitive || depth > Depth || !seen.Add(held))
        {
            return;
        }

        switch (held)
        {
            case Delegate handed:
                foreach (Delegate one in handed.GetInvocationList())
                {
                    if (counts(one.Method.Module.Assembly))
                    {
                        found.Add(one.Method);
                    }

                    // What an anonymous method took along; any other object behind a method is read in the method's code.
                    if (one.Target is { } target && target.GetType().IsDefined(typeof(CompilerGeneratedAttribute), false))
                    {
                        LookInFields(target, target.GetType(), counts, found, seen, depth);
                    }
                }

                break;
            case IDictionary table:
                LookInEach(table.Values, counts, found, seen, depth);
                break;
            case ICollection list:
                LookInEach(list, counts, found, seen, depth);
                break;
            default:
                LookInObject(held, counts, found, seen, depth);
                break;
        }
    }

    private static void LookInEach(ICollection list, Func<Assembly, bool> counts, List<MethodBase> found, HashSet<object> seen,
        int depth)
    {
        int count = 0;
        foreach (object? one in list)
        {
            if (count++ >= MostOfAList)
            {
                return;
            }

            Look(one, counts, found, seen, depth + 1);
        }
    }

    private static void LookInObject(object held, Func<Assembly, bool> counts, List<MethodBase> found, HashSet<object> seen,
        int depth)
    {
        // A piece of the scene (a plugin, a window) is no command: what a command calls of it is in the command's code.
        // Below the command itself only a mod's own objects are looked into.
        if (IsScene(held.GetType()) || (depth > 0 && !counts(held.GetType().Assembly)))
        {
            return;
        }

        for (Type? type = held.GetType(); type != null && type != typeof(object); type = type.BaseType)
        {
            if (counts(type.Assembly))
            {
                foreach (MethodInfo method in type.GetMethods(Own))
                {
                    if (method.IsVirtual)
                    {
                        found.Add(method);
                    }
                }
            }

            LookInFields(held, type, counts, found, seen, depth);
        }
    }

    private static bool IsScene(Type type)
    {
        for (Type? at = type; at != null; at = at.BaseType)
        {
            if (at.FullName == "UnityEngine.Object")
            {
                return true;
            }
        }

        return false;
    }

    private static void LookInFields(object held, Type type, Func<Assembly, bool> counts, List<MethodBase> found,
        HashSet<object> seen, int depth)
    {
        // A mod's own command class may keep its table in a static field. What an anonymous method took along has none of
        // its own: the static ones there hold every anonymous method of the class around it.
        BindingFlags where = counts(type.Assembly) && !type.IsDefined(typeof(CompilerGeneratedAttribute), false)
            ? Own | BindingFlags.Static
            : Own;
        foreach (FieldInfo field in type.GetFields(where))
        {
            if (field.FieldType.IsPrimitive || field.FieldType.IsEnum || field.FieldType == typeof(string))
            {
                continue;
            }

            object? value;
            try
            {
                value = field.GetValue(field.IsStatic ? null : held);
            }
            catch (Exception)
            {
                // A static field whose class failed to load: nothing is known of it.
                continue;
            }

            Look(value, counts, found, seen, depth + 1);
        }
    }

    private sealed class ByReference : IEqualityComparer<object>
    {
        internal static readonly ByReference Instance = new ByReference();

        bool IEqualityComparer<object>.Equals(object? left, object? right) => ReferenceEquals(left, right);

        int IEqualityComparer<object>.GetHashCode(object value) => RuntimeHelpers.GetHashCode(value);
    }
}
