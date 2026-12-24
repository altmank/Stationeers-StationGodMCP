#nullable enable

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace StationGodMCP.Pure.Ui;

/// <summary>
/// What the code behind a button does, read from the code and not from any name on the button: whether the methods it is
/// wired to call one of the game's that quits, leaves, loads, saves, deletes or respawns, themselves or a few calls
/// further on. A method that is only handed on (the answer to a question the button asks) is not a call, unless asked
/// for: then one handed to other code counts (a task, a timer), and one wired to a control (UnityAction) still does not.
/// Never throws; code that cannot be read does nothing it knows of.
/// </summary>
internal static class ButtonDeeds
{
    /// <summary>How many calls deep it looks: button, the class's own method, the game's helper, and its worker.</summary>
    internal const int Depth = 4;

    /// <summary>A command goes through more hands: its key, its words, a handler, a worker.</summary>
    internal const int CommandDepth = 8;

    private const int MostMethods = 400;

    private static readonly OpCode[] OneByte = new OpCode[256];
    private static readonly OpCode[] TwoByte = new OpCode[256];

    static ButtonDeeds()
    {
        foreach (FieldInfo field in typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            if (field.GetValue(null) is OpCode code)
            {
                ushort value = unchecked((ushort)code.Value);
                (value >> 8 == 0xFE ? TwoByte : OneByte)[value & 0xFF] = code;
            }
        }
    }

    /// <summary>The first call that is a deed, as Type.Method; null when none is reached.</summary>
    /// <param name="wired">The methods the button runs.</param>
    /// <param name="isDeed">Whether a called method is one.</param>
    /// <param name="follow">Whether a called method's own code is looked into.</param>
    /// <param name="handedOn">Whether a method handed to other code counts as called.</param>
    internal static string? Of(IEnumerable<MethodBase> wired, Func<MethodBase, bool> isDeed, Func<MethodBase, bool> follow,
        bool handedOn = false, int deepest = Depth)
    {
        HashSet<MethodBase> seen = new HashSet<MethodBase>();
        Queue<(MethodBase Method, int Depth)> next = new Queue<(MethodBase, int)>();
        foreach (MethodBase method in wired)
        {
            next.Enqueue((method, 0));
        }

        while (next.Count > 0 && seen.Count < MostMethods)
        {
            (MethodBase method, int depth) = next.Dequeue();
            if (!seen.Add(method))
            {
                continue;
            }

            if (isDeed(method))
            {
                return method.DeclaringType?.Name + "." + method.Name;
            }

            if (depth >= deepest || (depth > 0 && !follow(method)))
            {
                continue;
            }

            foreach (MethodBase called in CalledBy(method, handedOn))
            {
                next.Enqueue((called, depth + 1));
            }
        }

        return null;
    }

    /// <summary>The methods a method calls or constructs; for an async one or an iterator, those of its body.</summary>
    internal static List<MethodBase> CalledBy(MethodBase method, bool handedOn = false)
    {
        List<MethodBase> called = new List<MethodBase>();
        try
        {
            Type? machine = method.GetCustomAttribute<StateMachineAttribute>()?.StateMachineType;
            MethodBase body = machine?.GetMethod("MoveNext", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                              ?? method;
            byte[]? code = body.GetMethodBody()?.GetILAsByteArray();
            if (code != null)
            {
                Read(body, code, called, handedOn);
            }
        }
        catch (Exception)
        {
            // A body the runtime will not give (native, abstract, a type that does not load): nothing is known of it.
        }

        return called;
    }

    private static void Read(MethodBase body, byte[] code, List<MethodBase> called, bool handedOn)
    {
        Type[]? ofType = body.DeclaringType is { IsGenericType: true } type ? type.GetGenericArguments() : null;
        Type[]? ofMethod = body.IsGenericMethod ? body.GetGenericArguments() : null;
        int at = 0;
        while (at < code.Length)
        {
            OpCode operation = code[at] == 0xFE && at + 1 < code.Length ? TwoByte[code[at + 1]] : OneByte[code[at]];
            at += operation.Size;
            if (operation.OperandType == OperandType.InlineMethod &&
                ((operation != OpCodes.Ldftn && operation != OpCodes.Ldvirtftn) ||
                 (handedOn && !ForAControl(body.Module, code, at + 4, ofType, ofMethod))) &&
                Resolve(body.Module, BitConverter.ToInt32(code, at), ofType, ofMethod) is { } target)
            {
                called.Add(target);
            }

            at += SizeOf(operation.OperandType, code, at);
        }
    }

    // Whether the method just loaded becomes a UnityAction, which a button or a question box runs when it is clicked.
    private static bool ForAControl(Module module, byte[] code, int at, Type[]? ofType, Type[]? ofMethod) =>
        at + 4 < code.Length && code[at] == OpCodes.Newobj.Value &&
        Resolve(module, BitConverter.ToInt32(code, at + 1), ofType, ofMethod)?.DeclaringType?.Name
            .StartsWith("UnityAction", StringComparison.Ordinal) == true;

    private static MethodBase? Resolve(Module module, int token, Type[]? ofType, Type[]? ofMethod)
    {
        try
        {
            return module.ResolveMethod(token, ofType, ofMethod);
        }
        catch (Exception)
        {
            // A call into an assembly that is not there; the others of this body still count.
            return null;
        }
    }

    private static int SizeOf(OperandType operand, byte[] code, int at) => operand switch
    {
        OperandType.InlineNone => 0,
        OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
        OperandType.InlineVar => 2,
        OperandType.InlineI8 or OperandType.InlineR => 8,
        OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(code, at),
        _ => 4
    };
}
