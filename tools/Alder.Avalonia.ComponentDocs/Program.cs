using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Headless;

AppBuilder.Configure<Application>().UseHeadless(new()).SetupWithoutStarting();

var assembly = typeof(AlderButton).Assembly;
var documentation = XDocument.Load(Path.ChangeExtension(assembly.Location, ".xml"))
    .Descendants("member")
    .ToDictionary(element => (string)element.Attribute("name")!, StringComparer.Ordinal);
var nullability = new NullabilityInfoContext();
var inheritedProperties = new HashSet<string>(StringComparer.Ordinal)
{
    "Background", "BorderBrush", "BorderThickness", "CornerRadius", "FontFamily", "FontSize", "FontWeight",
    "Foreground", "Padding", "PageTransition",
    "CellTemplate", "Command", "CommandParameter", "Content", "ContentTemplate", "Header", "HeaderTemplate", "Icon",
    "HorizontalScrollBarVisibility", "IsChecked", "IsDropDownOpen", "IsIndeterminate", "IsOpen",
    "IsReadOnly", "Items", "ItemsPanel", "ItemsSource", "ItemTemplate",
    "LargeChange", "Maximum", "Minimum", "Orientation", "PlaceholderText", "SelectedIndex",
    "SelectedItem", "SelectedItems", "SelectedValue", "SelectionMode", "SmallChange", "Source", "Stretch",
    "Text", "Value", "VerticalScrollBarVisibility"
};
var inheritedEvents = new HashSet<string>(StringComparer.Ordinal)
{
    "Click", "Closed", "Opening", "Opened", "SelectionChanged", "TextChanged", "ValueChanged"
};

var related = new HashSet<Type>();
var pending = new Queue<Type>();
var exported = assembly.GetExportedTypes();
var types = exported
    .Where(type => type.Namespace == typeof(AlderButton).Namespace)
    .OrderBy(type => type.Name, StringComparer.Ordinal)
    .Select(type => DescribeType(type) with { Namespace = type.Namespace! })
    .ToList();
// Include signatures of referenced library types as well as concrete entries a caller can construct.
while (pending.TryDequeue(out var type))
{
    types.Add(DescribeType(type) with { Namespace = type.Namespace! });
    if (type.IsInterface || type.IsAbstract && !type.IsSealed)
        foreach (var candidate in exported.Where(candidate => !candidate.IsAbstract && type.IsAssignableFrom(candidate)))
            RememberRelated(candidate);
}
File.WriteAllText(args[0], JsonSerializer.Serialize(types, new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    WriteIndented = true
}));

ApiType DescribeType(Type type)
{
    if (type.IsEnum)
    {
        var values = Enum.GetNames(type).Select(name => new ApiEnumValue(name,
            Convert.ToString(type.GetField(name)!.GetRawConstantValue(), CultureInfo.InvariantCulture)!,
            Summary($"F:{type.FullName}.{name}"))).ToArray();
        return new ApiType(type.Name, null, "enum", Summary($"T:{type.FullName}"), null, [], [], [], values)
        {
            IsFlags = type.IsDefined(typeof(FlagsAttribute))
        };
    }
    RuntimeHelpers.RunClassConstructor(type.TypeHandle);
    var propertyFlags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
    var members = type.GetProperties(propertyFlags)
        .Where(property => property.GetIndexParameters().Length == 0 &&
            property.GetMethod?.IsPublic == true &&
            (property.DeclaringType!.Assembly == assembly || inheritedProperties.Contains(property.Name) ||
             (type == typeof(AlderTableColumn) && property.Name is "Binding" or "Width" or "MinWidth" or "MaxWidth"
                 or "HorizontalContentAlignment" or "IsVisible" or "CanUserResize")))
        .DistinctBy(property => property.Name)
        .Select(property => DescribeProperty(type, property))
        .Concat(type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Where(field => typeof(AvaloniaProperty).IsAssignableFrom(field.FieldType))
            .Select(field => (AvaloniaProperty?)field.GetValue(null))
            .OfType<AvaloniaProperty>()
            .Where(property => property.IsAttached && property.OwnerType == type)
            .Select(property => DescribeAttachedProperty(type, property)))
        .OrderBy(member => member.Name, StringComparer.Ordinal)
        .ToArray();
    var events = type.GetEvents(propertyFlags)
        .Where(eventInfo => eventInfo.DeclaringType!.Assembly == assembly || inheritedEvents.Contains(eventInfo.Name))
        .OrderBy(eventInfo => eventInfo.Name, StringComparer.Ordinal)
        .Select(eventInfo => new ApiAction(eventInfo.Name, Friendly(eventInfo.EventHandlerType!),
            Summary($"E:{eventInfo.DeclaringType!.FullName}.{eventInfo.Name}"), [Friendly(eventInfo.EventHandlerType!)]))
        .ToArray();
    var methods = type.GetMethods(propertyFlags | BindingFlags.DeclaredOnly)
        .Where(method => !method.IsSpecialName && method.GetBaseDefinition().DeclaringType != typeof(object))
        .Select(method =>
        {
            var parameters = method.GetParameters();
            var generic = method.IsGenericMethod ? $"<{string.Join(", ", method.GetGenericArguments().Select(t => t.Name))}>" : "";
            var arguments = string.Join(", ", parameters.Select(ParameterSignature));
            var signature = $"{(method.IsStatic ? "static " : "")}{Friendly(method.ReturnType, nullability.Create(method.ReturnParameter))} {method.Name}{generic}({arguments})";
            return new ApiAction(method.Name, signature, Summary(MethodId(method)),
                [Friendly(method.ReturnType), .. parameters.Select(p => Friendly(p.ParameterType))]);
        })
        .Concat(type.GetConstructors()
            .Where(constructor => constructor.GetParameters().Length > 0)
            .Select(constructor => new ApiAction(type.Name,
                $"new {type.Name}({string.Join(", ", constructor.GetParameters().Select(ParameterSignature))})", null,
                constructor.GetParameters().Select(p => Friendly(p.ParameterType)).ToArray())))
        .OrderBy(method => method.Signature, StringComparer.Ordinal)
        .ToArray();
    var kind = type.IsInterface ? "interface" :
        type.IsAbstract && type.IsSealed ? "static" : type.IsAbstract ? "abstract" : "type";
    var baseType = type.BaseType is { } parent && parent != typeof(object) && parent != typeof(ValueType)
        ? Friendly(parent)
        : null;
    return new ApiType(type.Name, baseType, kind,
        Summary($"T:{type.FullName}"), DocText($"T:{type.FullName}", "remarks"), members, events, methods, [])
    {
        IsControl = typeof(global::Avalonia.Controls.Control).IsAssignableFrom(type),
        Interfaces = type.GetInterfaces().Where(contract => contract.Assembly == assembly && contract.IsVisible)
            .Select(contract => Friendly(contract)).Order(StringComparer.Ordinal).ToArray()
    };
}

ApiProperty DescribeProperty(Type type, PropertyInfo property)
{
    var canWrite = property.SetMethod?.IsPublic == true;
    var access = canWrite
        ? property.SetMethod!.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit)) ? "Init" : "Read/write"
        : "Read-only";
    if (property.GetMethod!.IsStatic)
        access = $"Static; {access}";
    var summary = Summary($"P:{property.DeclaringType!.FullName}.{property.Name}");
    var propertyType = Friendly(property.PropertyType, nullability.Create(property));
    var registration = typeof(AvaloniaObject).IsAssignableFrom(type) && !property.GetMethod.IsStatic
        ? AvaloniaPropertyRegistry.Instance.FindRegistered(type, property.Name)
        : null;
    var values = EnumValues(property.PropertyType);
    return registration is null
        ? new ApiProperty(property.Name, propertyType, access, null, null, summary, values)
        : DescribeRegistration(type, registration, property.Name, propertyType, access, summary, values);
}

ApiProperty DescribeAttachedProperty(Type type, AvaloniaProperty property)
{
    var getter = type.GetMethod($"Get{property.Name}", BindingFlags.Public | BindingFlags.Static);
    var info = getter is null ? null : nullability.Create(getter.ReturnParameter);
    var fieldSummary = Summary($"F:{type.FullName}.{property.Name}Property");
    var summary = fieldSummary?.StartsWith("Identifies the ", StringComparison.Ordinal) == false
        ? fieldSummary
        : (getter is null ? null : Summary(MethodId(getter))) ?? fieldSummary;
    return DescribeRegistration(type, property, property.Name, Friendly(property.PropertyType, info),
        "Attached", summary, EnumValues(property.PropertyType));
}

ApiProperty DescribeRegistration(Type type, AvaloniaProperty property, string name, string propertyType,
    string access, string? summary, string[] values)
{
    var metadata = property.GetMetadata(type);
    return new ApiProperty(name, propertyType, access,
        access == "Read-only" ? null : metadata.DefaultBindingMode.ToString(),
        metadata is IStyledPropertyMetadata styled ? Literal(styled.DefaultValue) : null, summary, values);
}

string ParameterSignature(ParameterInfo parameter)
{
    var type = parameter.ParameterType;
    var prefix = parameter.IsOut ? "out " : type.IsByRef ? parameter.IsIn ? "in " : "ref " : "";
    var signature = $"{prefix}{Friendly(type, nullability.Create(parameter))} {parameter.Name}";
    return parameter.HasDefaultValue ? $"{signature} = {Literal(parameter.DefaultValue) ?? "default"}" : signature;
}

string? Summary(string id) => DocText(id, "summary");

static string[] EnumValues(Type type)
{
    var value = type.IsArray ? type.GetElementType()! :
        type.GetInterfaces().Prepend(type).FirstOrDefault(candidate =>
            candidate.IsGenericType && candidate.GetGenericTypeDefinition() == typeof(IEnumerable<>))
            ?.GetGenericArguments()[0] ?? type;
    if (Nullable.GetUnderlyingType(value) is { IsEnum: true } nullableEnum)
        return [.. Enum.GetNames(nullableEnum), "null"];
    return value.IsEnum ? Enum.GetNames(value) : [];
}

static string MethodId(MethodInfo method)
{
    var name = method.Name + (method.IsGenericMethod ? "``" + method.GetGenericArguments().Length : "");
    var parameters = method.GetParameters();
    var arguments = parameters.Length == 0 ? "" : $"({string.Join(",", parameters.Select(p => XmlType(p.ParameterType)))})";
    return $"M:{method.DeclaringType!.FullName}.{name}{arguments}";
}

string? DocText(string id, string elementName)
{
    if (!documentation.TryGetValue(id, out var member) || member.Element(elementName) is not { } element)
        return null;
    var text = Regex.Replace(string.Concat(element.Nodes().Select(node => node switch
    {
        XText value => value.Value,
        XElement reference when reference.Name.LocalName is "see" or "seealso" =>
            reference.Attribute("langword")?.Value ??
            (reference.Attribute("cref") is { } idAttribute ? ReferenceName(idAttribute.Value) : reference.Value),
        XElement reference when reference.Name.LocalName is "paramref" or "typeparamref" =>
            reference.Attribute("name")?.Value ?? reference.Value,
        XElement nested => nested.Value,
        _ => ""
    })), @"\s+", " ").Trim();
    return text.Length == 0 ? null : text;
}

static string ReferenceName(string id)
{
    var text = id.Length > 2 && id[1] == ':' ? id[2..] : id;
    return text.Split('(', 2)[0].Split('.').Last().Split('`', 2)[0];
}

void RememberRelated(Type type)
{
    if (type.IsGenericType)
        type = type.GetGenericTypeDefinition();
    if (type.Namespace != typeof(AlderButton).Namespace && related.Add(type))
        pending.Enqueue(type);
}

string Friendly(Type type, NullabilityInfo? info = null)
{
    if (type.IsByRef)
        return Friendly(type.GetElementType()!, info);
    if (Nullable.GetUnderlyingType(type) is { } nullable)
        return Friendly(nullable) + "?";
    var suffix = !type.IsValueType && info?.ReadState == NullabilityState.Nullable ? "?" : "";
    if (type.IsArray)
        return Friendly(type.GetElementType()!, info?.ElementType) + "[]" + suffix;
    var prefix = "";
    if (type.Assembly == assembly && type.Namespace != typeof(AlderButton).Namespace && type.IsVisible && !type.IsGenericParameter)
    {
        RememberRelated(type);
        prefix = type.Namespace + ".";
    }
    if (type.IsGenericType)
    {
        var arguments = type.GetGenericArguments().Select((argument, index) =>
            Friendly(argument, info?.GenericTypeArguments.ElementAtOrDefault(index)));
        return $"{prefix}{type.Name.Split('`')[0]}<{string.Join(", ", arguments)}>{suffix}";
    }
    return (type == typeof(void) ? "void" : type == typeof(bool) ? "bool" : type == typeof(string) ? "string" :
        type == typeof(object) ? "object" : type == typeof(int) ? "int" : type == typeof(long) ? "long" :
        type == typeof(double) ? "double" : type == typeof(float) ? "float" : prefix + type.Name) + suffix;
}

static string XmlType(Type type)
{
    if (type.IsByRef || type.IsArray)
        return XmlType(type.GetElementType()!) + (type.IsByRef ? "@" : "[]");
    if (type.IsGenericParameter)
        return (type.DeclaringMethod is null ? "`" : "``") + type.GenericParameterPosition;
    if (type.IsGenericType)
        return type.GetGenericTypeDefinition().FullName!.Split('`')[0] +
            "{" + string.Join(",", type.GetGenericArguments().Select(XmlType)) + "}";
    return type.FullName!;
}

static string? Literal(object? value) => value switch
{
    null => "null",
    string text => JsonSerializer.Serialize(text),
    bool boolean => boolean ? "true" : "false",
    Enum enumeration => enumeration.ToString(),
    double number when double.IsPositiveInfinity(number) => "PositiveInfinity",
    double number when double.IsNegativeInfinity(number) => "NegativeInfinity",
    IFormattable formattable when value.GetType().IsValueType => formattable.ToString(null, CultureInfo.InvariantCulture),
    _ => null
};

internal sealed record ApiType(string Name, string? BaseType, string Kind, string? Summary, string? Remarks,
    ApiProperty[] Properties, ApiAction[] Events, ApiAction[] Methods, ApiEnumValue[] EnumValues)
{
    public string Namespace { get; init; } = "";
    public string[] Interfaces { get; init; } = [];
    public bool IsFlags { get; init; }
    public bool IsControl { get; init; }
}
internal sealed record ApiProperty(string Name, string Type, string Access, string? Binding, string? Default,
    string? Summary, string[] EnumValues);
internal sealed record ApiAction(string Name, string Signature, string? Summary, string[] Types);
internal sealed record ApiEnumValue(string Name, string Value, string? Summary);
