using System.Text.Json.Serialization;

namespace LibraryManager.Persistence.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum BookStatus
{
    Available = 0,
    Borrowed = 1
}
