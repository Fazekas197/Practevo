using System.Text.Json.Serialization;
using NpgsqlTypes;

namespace Backend.Modules.Core.Features.Journals.Entities;

public enum JournalType
{
    [JsonStringEnumMemberName("Core Concepts")] [PgName("Core Concepts")]
    CoreConcepts,

    [PgName("Application")] Application,

    [PgName("Creativity")] Creativity
}