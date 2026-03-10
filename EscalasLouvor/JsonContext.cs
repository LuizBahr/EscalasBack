using System.Text.Json.Serialization;
using EscalasLouvor.Models;

namespace EscalasLouvor;

[JsonSerializable(typeof(List<Voluntario>))]
public partial class JsonContext : JsonSerializerContext
{
}