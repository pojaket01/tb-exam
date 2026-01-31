using System.Text.Json;
using System.Text.Json.Serialization;

namespace FE.Web.Utils
{

    public class StringTrimmingConverter : JsonConverter<string>
    {
        public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                return reader.GetString()?.Trim();
            }
            return reader.GetString();
        }

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value?.Trim());
        }
    }
    //public class TrimStringConverter : JsonConverter
    //{
    //    public override bool CanConvert(Type objectType)
    //    {
    //        return objectType == typeof(string);
    //    }

    //    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    //    {
    //        if (reader.TokenType == JsonToken.String)
    //            if (reader.Value != null)
    //                return (reader.Value as string).Trim();
    //        if (reader.TokenType == JsonToken.Integer || reader.TokenType == JsonToken.Float)
    //            return reader.Value?.ToString()?.Trim();

    //        return reader.Value;
    //    }

    //    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    //    {
    //        var text = (string)value;
    //        if (text == null)
    //            writer.WriteNull();
    //        else
    //            writer.WriteValue(text.Trim());
    //    }
    //}

    //public class TrimStringConverter : JsonConverter<string?>
    //{
    //    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    //    {
    //        return reader.GetString().Trim();
    //    }

    //    public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
    //    {
    //        writer.WriteStringValue(value);
    //    }
    //}
}
