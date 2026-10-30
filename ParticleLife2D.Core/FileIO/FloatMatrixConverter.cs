using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ParticleLife2D.Core.FileIO;

public class FloatMatrixConverter : JsonConverter<float[,]>
{
    public override float[,]? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using JsonDocument jsonDoc = JsonDocument.ParseValue(ref reader);

        int rowSize = jsonDoc.RootElement.GetArrayLength();
        if (rowSize == 0)
        {
            throw new JsonException("The structure is not a valid matrix.");
        }

        int colSize = jsonDoc.RootElement.EnumerateArray().First().GetArrayLength();
        if (colSize == 0)
        {
            throw new JsonException("The structure is not a valid matrix.");
        }

        float[,] matrix = new float[rowSize, colSize];
        int row = 0;
        int col;

        foreach (JsonElement rowArrayEle in jsonDoc.RootElement.EnumerateArray())
        {
            if (rowArrayEle.GetArrayLength() != colSize)
            {
                throw new JsonException("All rows in the matrix must have the same length.");
            }

            col = 0;
            foreach (JsonElement numberEle in rowArrayEle.EnumerateArray())
            {
                matrix[row, col] = numberEle.GetSingle();
                col++;
            }
            row++;
        }

        return matrix;
    }

    public override void Write(Utf8JsonWriter writer, float[,] value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();

        for (int row = 0; row < value.GetLength(0); row++)
        {
            writer.WriteStartArray();

            for (int col = 0; col < value.GetLength(1); col++)
            {
                writer.WriteNumberValue(value[row, col]);
            }

            writer.WriteEndArray();
        }

        writer.WriteEndArray();
    }
}
