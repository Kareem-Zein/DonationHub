using System.Text.RegularExpressions;

namespace Infrastructure.Extensions;


public sealed record DuplicateKeyInfo(
    string Table,
    string Index,
    string Column);

public static class SqlExceptionParser
{
    private static readonly Regex DuplicateKeyRegex = new(
        @"Cannot insert duplicate key row in object '([^']+)' with unique index '([^']+)'\. The duplicate key value is \((.*)\)\.",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);
    
    private static readonly Regex ConstraintKeyRegex = new(
        @"Violation of UNIQUE KEY constraint '([^']+)'\. Cannot insert duplicate key in object '([^']+)'\. The duplicate key value is \(([^']+)\)\.
The statement has been terminated\.",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static DuplicateKeyInfo? ParseDuplication(string message, int number)
    {
        if (number != 2601 && number != 2627)
            return null;

        return number switch
        {
            2601 => ParseUniqueIndexDuplication(message),
            2627 => ParseConstraintDuplication(message),
            _ => null
        };
    }

    private static DuplicateKeyInfo? ParseConstraintDuplication(string message)
    {
        var match = ConstraintKeyRegex.Match(message);

        if (!match.Success)
            return null;

        return new DuplicateKeyInfo(
            match.Groups[2].Value,
            match.Groups[1].Value,
            match.Groups[3].Value);
    }

    private static DuplicateKeyInfo? ParseUniqueIndexDuplication(string message)
    {
        var match = DuplicateKeyRegex.Match(message);

        if (!match.Success)
            return null;

        return new DuplicateKeyInfo(
            match.Groups[1].Value,
            match.Groups[2].Value,
            match.Groups[3].Value);
    }
}
