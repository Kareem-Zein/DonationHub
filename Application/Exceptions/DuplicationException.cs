namespace Application.Exceptions;

public class DuplicationException : Exception
{
    public string TableName { get; set; } = string.Empty;
    public string IndexName { get; set; } = string.Empty;
    public string ColumnName { get; set; } = string.Empty;

    public DuplicationException(string table, string column, string index)
    {
        TableName = table;
        ColumnName = column;
        IndexName = index;
    }
}
