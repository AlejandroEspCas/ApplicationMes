namespace ApplicationMesApi.Models.Enums;

/// <summary>
/// Single source of truth for the string values stored in SQL Server for each enum.
/// </summary>
public static class DatabaseEnumMapping
{
    public static string ToDatabaseValue(this UnitOfMeasure value) => value switch
    {
        UnitOfMeasure.EA => "EA",
        UnitOfMeasure.KG => "KG",
        UnitOfMeasure.M => "M",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported unit of measure.")
    };

    public static string ToDatabaseValue(this Operation value) => value switch
    {
        Operation.Assembly => "Assembly",
        Operation.Test => "Test",
        Operation.Packing => "Packing",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported operation.")
    };

    public static string ToDatabaseValue(this WipStatus value) => value switch
    {
        WipStatus.InProcess => "In Process",
        WipStatus.OnHold => "On Hold",
        WipStatus.Completed => "Completed",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported WIP status.")
    };

    public static UnitOfMeasure ParseUnitOfMeasure(string value) => value switch
    {
        "EA" => UnitOfMeasure.EA,
        "KG" => UnitOfMeasure.KG,
        "M" => UnitOfMeasure.M,
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported unit of measure value.")
    };

    public static Operation ParseOperation(string value) => value switch
    {
        "Assembly" => Operation.Assembly,
        "Test" => Operation.Test,
        "Packing" => Operation.Packing,
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported operation value.")
    };

    public static WipStatus ParseWipStatus(string value) => value switch
    {
        "In Process" => WipStatus.InProcess,
        "On Hold" => WipStatus.OnHold,
        "Completed" => WipStatus.Completed,
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported WIP status value.")
    };
}
