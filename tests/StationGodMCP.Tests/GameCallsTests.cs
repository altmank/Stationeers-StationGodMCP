#nullable enable

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using StationGodMCP.Tests.CatalogueChecks;
using Xunit;

namespace StationGodMCP.Tests;

/// <summary>
/// Every game method and field a built StationGodMCP.dll names must be in the game's Assembly-CSharp.dll with the same
/// parameters. A game update that only adds a parameter with a default value still compiles, but a dll built before it
/// fails at the call (MissingMethodException): 2.22.0 on game 0.2.6437, SampleGlobalAtmosphere.
/// </summary>
public sealed class GameCallsTests
{
    private const string Game = "Assembly-CSharp";

    /// <summary>
    /// The built mod (SG_MOD_DLL, set by build.ps1) against the game assembly (STATIONGOD_GAME_ASSEMBLY, else
    /// STATIONEERS_DIR). Without SG_MOD_DLL there is no built mod to read; with it, a missing game assembly fails.
    /// </summary>
    [Fact]
    public void EveryGameMemberTheBuiltModNamesIsInTheGame()
    {
        string? modDll = Environment.GetEnvironmentVariable("SG_MOD_DLL");
        if (string.IsNullOrEmpty(modDll))
        {
            return;
        }

        string game = GameAssembly();
        Assert.True(File.Exists(game), $"no game assembly at '{game}': set STATIONGOD_GAME_ASSEMBLY or STATIONEERS_DIR");
        List<string> missing = Missing(modDll!, game, out int read);

        Assert.True(read > 500, $"only {read} game members were read from {modDll}");
        Assert.True(missing.Count == 0, $"{missing.Count} of {read} game members are not in this game:\n" +
                                        string.Join("\n", missing));
    }

    /// <summary>The game's roads to publishing, unsubscribing and deleting (PlayersOnly) are found by name: each must be there.</summary>
    [Fact]
    public void EveryRoadOnlyAPlayerTakesIsInTheGame()
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("SG_MOD_DLL")))
        {
            return;
        }

        using PEReader file = new PEReader(File.OpenRead(GameAssembly()));
        MetadataReader game = file.GetMetadataReader();
        HashSet<string> methods = game.MethodDefinitions.Select(game.GetMethodDefinition)
            .Select(method => game.GetString(game.GetTypeDefinition(method.GetDeclaringType()).Name) + "." + game.GetString(method.Name))
            .ToHashSet();

        Assert.Empty(StationGodMCP.Pure.Ui.PlayersOnly.Roads.Where(road => !methods.Contains(road)));
    }

    /// <summary>The slot kinds the line of sight goes by (SightRule) and the helmet's are the game's own.</summary>
    [Fact]
    public void EverySlotKindTheSightGoesByIsInTheGame()
    {
        string game = GameAssembly();
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("SG_MOD_DLL")))
        {
            return;
        }

        using PEReader file = new PEReader(File.OpenRead(game));
        MetadataReader reader = file.GetMetadataReader();
        TypeNames names = new TypeNames();
        TypeDefinition slots = reader.TypeDefinitions
            .Where(handle => names.GetTypeFromDefinition(reader, handle, 0).EndsWith("Objects.Slot+Class", StringComparison.Ordinal))
            .Select(reader.GetTypeDefinition).Single();
        HashSet<string> kinds = slots.GetFields()
            .Select(field => reader.GetString(reader.GetFieldDefinition(field).Name)).ToHashSet(StringComparer.Ordinal);

        Assert.Empty(Pure.SightRule.PartSlots.Append("Helmet").Where(kind => !kinds.Contains(kind)));
    }

    /// <summary>Written out, so a build against a game without the parameter stops instead of giving a dll that fails there.</summary>
    [Fact]
    public void EveryAirReadingSaysWhetherCrewModulesCount()
    {
        List<InvocationExpressionSyntax> calls = ModSource.Instance.Files
            .SelectMany(file => file.Root.DescendantNodes().OfType<InvocationExpressionSyntax>())
            .Where(call => call.Expression.ToString().EndsWith("SampleGlobalAtmosphere", StringComparison.Ordinal)).ToList();

        Assert.True(calls.Count >= 10, $"only {calls.Count} calls were found");
        Assert.Empty(calls.Where(call => call.ArgumentList.Arguments.Count != 2).Select(call => call.ToString()));
    }

    private static string GameAssembly()
    {
        string? named = Environment.GetEnvironmentVariable("STATIONGOD_GAME_ASSEMBLY");
        return !string.IsNullOrEmpty(named)
            ? named!
            : Path.Combine(Environment.GetEnvironmentVariable("STATIONEERS_DIR") ?? string.Empty, "rocketstation_Data",
                "Managed", Game + ".dll");
    }

    private static List<string> Missing(string modDll, string gameDll, out int read)
    {
        using PEReader modFile = new PEReader(File.OpenRead(modDll));
        using PEReader gameFile = new PEReader(File.OpenRead(gameDll));
        MetadataReader mod = modFile.GetMetadataReader();
        MetadataReader game = gameFile.GetMetadataReader();
        TypeNames names = new TypeNames();
        Dictionary<string, TypeDefinition> types = new Dictionary<string, TypeDefinition>(StringComparer.Ordinal);
        foreach (TypeDefinitionHandle handle in game.TypeDefinitions)
        {
            types[names.GetTypeFromDefinition(game, handle, 0)] = game.GetTypeDefinition(handle);
        }

        List<string> missing = new List<string>();
        read = 0;
        foreach (MemberReferenceHandle handle in mod.MemberReferences)
        {
            MemberReference member = mod.GetMemberReference(handle);
            if (OwnerOf(mod, member.Parent, names) is not { } owner)
            {
                continue;
            }

            read++;
            bool field = member.GetKind() == MemberReferenceKind.Field;
            string wanted = mod.GetString(member.Name) + " " + (field
                ? member.DecodeFieldSignature(names, null)
                : TypeNames.Of(member.DecodeMethodSignature(names, null)));
            if (!Members(game, types, owner, field, names).Contains(wanted))
            {
                missing.Add($"{owner}: {wanted}");
            }
        }

        return missing;
    }

    // The game type a member reference belongs to; null when it is not one of the game assembly's.
    private static string? OwnerOf(MetadataReader mod, EntityHandle parent, TypeNames names)
    {
        if (parent.Kind == HandleKind.TypeSpecification)
        {
            string whole = mod.GetTypeSpecification((TypeSpecificationHandle)parent).DecodeSignature(names, null);
            int generic = whole.IndexOf('<');
            string open = generic < 0 ? whole : whole.Substring(0, generic);
            foreach (TypeReferenceHandle handle in mod.TypeReferences)
            {
                if (InGame(mod, handle) && names.GetTypeFromReference(mod, handle, 0) == open)
                {
                    return open;
                }
            }

            return null;
        }

        return parent.Kind == HandleKind.TypeReference && InGame(mod, (TypeReferenceHandle)parent)
            ? names.GetTypeFromReference(mod, (TypeReferenceHandle)parent, 0)
            : null;
    }

    private static bool InGame(MetadataReader mod, TypeReferenceHandle handle)
    {
        EntityHandle scope = mod.GetTypeReference(handle).ResolutionScope;
        return scope.Kind switch
        {
            HandleKind.TypeReference => InGame(mod, (TypeReferenceHandle)scope),
            HandleKind.AssemblyReference =>
                mod.GetString(mod.GetAssemblyReference((AssemblyReferenceHandle)scope).Name) == Game,
            _ => false
        };
    }

    // The type's own members and those of its base types in the game assembly, as name and signature.
    private static HashSet<string> Members(MetadataReader game, Dictionary<string, TypeDefinition> types, string owner,
        bool fields, TypeNames names)
    {
        HashSet<string> members = new HashSet<string>(StringComparer.Ordinal);
        string? at = owner;
        while (at != null && types.TryGetValue(at, out TypeDefinition type))
        {
            if (fields)
            {
                foreach (FieldDefinitionHandle handle in type.GetFields())
                {
                    FieldDefinition field = game.GetFieldDefinition(handle);
                    members.Add(game.GetString(field.Name) + " " + field.DecodeSignature(names, null));
                }
            }
            else
            {
                foreach (MethodDefinitionHandle handle in type.GetMethods())
                {
                    MethodDefinition method = game.GetMethodDefinition(handle);
                    members.Add(game.GetString(method.Name) + " " + TypeNames.Of(method.DecodeSignature(names, null)));
                }
            }

            // An interface has no base type, and a nil handle reads as a type definition.
            at = type.BaseType.IsNil ? null : type.BaseType.Kind switch
            {
                HandleKind.TypeDefinition => names.GetTypeFromDefinition(game, (TypeDefinitionHandle)type.BaseType, 0),
                HandleKind.TypeSpecification => game.GetTypeSpecification((TypeSpecificationHandle)type.BaseType)
                    .DecodeSignature(names, null).Split('<')[0],
                _ => null
            };
        }

        return members;
    }

    /// <summary>Types as text, the same from a reference in the mod and from the definition in the game.</summary>
    private sealed class TypeNames : ISignatureTypeProvider<string, object?>
    {
        internal static string Of(MethodSignature<string> method) =>
            $"{(method.Header.IsInstance ? "instance " : string.Empty)}{method.ReturnType} " +
            $"`{method.GenericParameterCount}({string.Join(", ", method.ParameterTypes)})";

        public string GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind)
        {
            TypeDefinition type = reader.GetTypeDefinition(handle);
            TypeDefinitionHandle outer = type.GetDeclaringType();
            return outer.IsNil
                ? Full(reader, type.Namespace, type.Name)
                : GetTypeFromDefinition(reader, outer, 0) + "+" + reader.GetString(type.Name);
        }

        public string GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind)
        {
            TypeReference type = reader.GetTypeReference(handle);
            return type.ResolutionScope.Kind == HandleKind.TypeReference
                ? GetTypeFromReference(reader, (TypeReferenceHandle)type.ResolutionScope, 0) + "+" + reader.GetString(type.Name)
                : Full(reader, type.Namespace, type.Name);
        }

        public string GetTypeFromSpecification(MetadataReader reader, object? context, TypeSpecificationHandle handle,
            byte rawTypeKind) => reader.GetTypeSpecification(handle).DecodeSignature(this, context);

        public string GetPrimitiveType(PrimitiveTypeCode typeCode) => typeCode.ToString();

        public string GetSZArrayType(string elementType) => elementType + "[]";

        public string GetArrayType(string elementType, ArrayShape shape) => $"{elementType}[{shape.Rank}]";

        public string GetByReferenceType(string elementType) => elementType + "&";

        public string GetPointerType(string elementType) => elementType + "*";

        public string GetPinnedType(string elementType) => elementType;

        public string GetFunctionPointerType(MethodSignature<string> signature) => "fn " + Of(signature);

        public string GetGenericInstantiation(string genericType, ImmutableArray<string> typeArguments) =>
            $"{genericType}<{string.Join(", ", typeArguments)}>";

        public string GetGenericTypeParameter(object? context, int index) => "!" + index;

        public string GetGenericMethodParameter(object? context, int index) => "!!" + index;

        public string GetModifiedType(string modifier, string unmodifiedType, bool isRequired) => unmodifiedType;

        private static string Full(MetadataReader reader, StringHandle space, StringHandle name) =>
            space.IsNil ? reader.GetString(name) : reader.GetString(space) + "." + reader.GetString(name);
    }
}
