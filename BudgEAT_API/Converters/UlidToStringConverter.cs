using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BudgEAT_API.Converters;

public class UlidToStringConverter : ValueConverter<Ulid, string>
{
    public UlidToStringConverter() 
        : base(u => u.ToString(), s => Ulid.Parse(s))
    {
    }
}