namespace ParticleLife2D.Core.Application.Gui.ErrorViews;

public record ErrorDetailItem
{
    public string Label { get; }
    public string Value { get; }

    public ErrorDetailItem(string label, string value)
    {
        Label = label;
        Value = value;
    }

    public static ErrorDetailItem FilePath(string value) => new("File Path", value);
    public static ErrorDetailItem FileInZip(string value) => new("File In ZIP", value);
    public static ErrorDetailItem Property(string value) => new("Property", value);
    public static ErrorDetailItem RawValue(string value) => new("Raw Value", value);
}
