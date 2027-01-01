namespace Application.Exceptions;

public class DuplicationException : Exception
{
    public string TableName { get; set; } = string.Empty;
    public string IndexName { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;

    public DuplicationException(string table, string value, string index)
    {
        TableName = table;
        Value = value;
        IndexName = index;
    }
}
