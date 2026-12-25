namespace FrontEndObjectAGI.Server.Models
{
    /// <summary>
    /// Data Transfer Object (DTO) representing a single spatial marker 
    /// from the [dbo].[SpatialEnvironment_Three] SQL table.
    /// This structure is used for serialization between the C# API and the React frontend.
    /// </summary>
    public class SpatialMarkerDto
    {
        // Corresponds to [Id] INT NOT NULL PRIMARY KEY
        public int Id { get; set; }

        // Corresponds to [ShapeType] NVARCHAR(50) NOT NULL
        // Example: "sphere", "cube", "cone"
        public string ShapeType { get; set; } = string.Empty;

        // Corresponds to [Label] NVARCHAR(100) NOT NULL
        // Text to display on a label sprite in the 3D scene
        public string Label { get; set; } = string.Empty;

        // Corresponds to [X] REAL NOT NULL
        public float X { get; set; }

        // Corresponds to [Y] REAL NOT NULL
        public float Y { get; set; }

        // Corresponds to [Z] REAL NOT NULL
        public float Z { get; set; }

        // Corresponds to [Size] REAL NULL
        // The radius (for sphere) or side length (for cube). Nullable.
        public float? Size { get; set; }

        // Corresponds to [ColorHex] NVARCHAR(7) NULL
        // HTML hex code for the object color (e.g., #FF0000). Nullable.
        public string? ColorHex { get; set; }
    }
}
