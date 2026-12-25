using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace ObjectAGI;

[Table("CognitiveModelView", Schema = "interface")]
public class CognitiveModelView
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    // Link to the specific eHuman UUID
    [Column("ehuman_id")]
    public Guid? EHumanId { get; set; }

    [Required]
    [Column("region_name")]
    public string RegionName { get; set; } = string.Empty;

    [Column("status")]
    public string Status { get; set; } = "Active";

    [Column("load_percentage")]
    public int LoadPercentage { get; set; }

    // Spatial Coordinates (React-Three-Fiber)
    [Column("pos_x")] 
    public double PosX { get; set; }
    
    [Column("pos_y")] 
    public double PosY { get; set; }
    
    [Column("pos_z")] 
    public double PosZ { get; set; }

    // Rotation Euler Angles
    [Column("rot_x")] 
    public double RotX { get; set; }
    
    [Column("rot_y")] 
    public double RotY { get; set; }
    
    [Column("rot_z")] 
    public double RotZ { get; set; }

    // Flexible Metadata for UI (Colors, Layers, etc.)
    [Column("metadata", TypeName = "jsonb")]
    public JsonDocument? Metadata { get; set; }

    // Audit fields
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}