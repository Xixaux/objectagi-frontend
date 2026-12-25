using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Text.Json;

// TODO: Ensure everything is added to the pipeline

// TODO: Defer spatial/matter interpreter implementation until baseline data and physical
// voxel compression representations are fully conceptualized and finalized. Writing an
// interpreter against an immature base encoding would prematurely lock in assumptions
// around bounds, matter layers, and bit/state packing.


namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class Mesh3D
    {
        public string MeshName { get; set; }
        public List<Vector3> Vertices { get; set; }
        public List<int> Indices { get; set; }
    }

    public class SceneObject
    {
        public string InstanceName { get; set; }
        public Mesh3D SharedMesh { get; set; }
        public Matrix4x4 WorldTransform { get; set; } = Matrix4x4.Identity;
    }

    public class EnvironmentZone
    {
        public string EnvironmentName { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
        public Dictionary<string, string> Properties { get; set; } = new Dictionary<string, string>();
        public List<SceneObject> Objects { get; set; } = new List<SceneObject>();
    }

    // =========================================================================
    // [NEW ADDITION START] Physical Object Models (physical_objects.json)
    // =========================================================================
    public class PhysicalObjectEntry
    {
        public string Id { get; set; }
        public string Archetype { get; set; }
        public SpatialBounds Bounds { get; set; }
        public List<MatterLayer> Matter { get; set; } = new List<MatterLayer>();
        public Dictionary<string, string> Semantics { get; set; } = new Dictionary<string, string>();
    }

    public class SpatialBounds
    {
        public IntVector3 Min { get; set; }
        public IntVector3 Max { get; set; }
    }

    public class IntVector3
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
    }

    public class MatterLayer
    {
        public string Material { get; set; }
        public string Region { get; set; }
        public double Density { get; set; }
    }
    // =========================================================================
    // [NEW ADDITION END] Physical Object Models
    // =========================================================================

    // DTOs for JSON deserialization mapping
    internal class UniverseDataDto
    {
        public Dictionary<string, MeshDto> Meshes { get; set; }
        public Dictionary<string, EnvironmentDto> Environments { get; set; }
    }

    internal class MeshDto
    {
        public string MeshName { get; set; }
        public List<Vector3Dto> Vertices { get; set; }
        public List<int> Indices { get; set; }
    }

    internal class Vector3Dto
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
    }

    internal class EnvironmentDto
    {
        public string EnvironmentName { get; set; }
        public List<string> Tags { get; set; }
        public Dictionary<string, string> Properties { get; set; }
        public List<InstanceDto> Objects { get; set; }
    }

    internal class InstanceDto
    {
        public string InstanceName { get; set; }
        public string MeshName { get; set; }
        public Vector3Dto Translation { get; set; }
    }

    public class eUniverseObjects
    {
        public Dictionary<string, EnvironmentZone> Environments { get; set; } = new Dictionary<string, EnvironmentZone>();

        // =====================================================================
        // [NEW ADDITION START] PhysicalObjects Collection Property
        // =====================================================================
        public Dictionary<string, PhysicalObjectEntry> PhysicalObjects { get; set; } = new Dictionary<string, PhysicalObjectEntry>();
        // =====================================================================
        // [NEW ADDITION END] PhysicalObjects Collection Property
        // =====================================================================

        // Parameterless overload using current working directory fallback
        public void ObjectLibrary()
        {
            string jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "eUniverseObjects.json");
            ObjectLibrary(jsonPath);
        }

        public void ObjectLibrary(string jsonFilePath)
        {
            if (!File.Exists(jsonFilePath))
            {
                throw new FileNotFoundException($"Universe data file not found at: {jsonFilePath}");
            }

            string jsonContent = File.ReadAllText(jsonFilePath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var rawData = JsonSerializer.Deserialize<UniverseDataDto>(jsonContent, options);

            if (rawData == null) return;

            // 1. Build shared mesh library in memory
            var meshLibrary = new Dictionary<string, Mesh3D>();
            if (rawData.Meshes != null)
            {
                foreach (var meshEntry in rawData.Meshes)
                {
                    var dto = meshEntry.Value;
                    var verts = new List<Vector3>();
                    if (dto.Vertices != null)
                    {
                        foreach (var v in dto.Vertices)
                        {
                            verts.Add(new Vector3(v.X, v.Y, v.Z));
                        }
                    }

                    meshLibrary[dto.MeshName] = new Mesh3D
                    {
                        MeshName = dto.MeshName,
                        Vertices = verts,
                        Indices = dto.Indices ?? new List<int>()
                    };
                }
            }

            // 2. Populate environment zones, link shared meshes, and build world transform matrices
            if (rawData.Environments != null)
            {
                foreach (var envEntry in rawData.Environments)
                {
                    var envDto = envEntry.Value;
                    var zone = new EnvironmentZone
                    {
                        EnvironmentName = envDto.EnvironmentName,
                        Tags = envDto.Tags ?? new List<string>(),
                        Properties = envDto.Properties ?? new Dictionary<string, string>()
                    };

                    if (envDto.Objects != null)
                    {
                        foreach (var objDto in envDto.Objects)
                        {
                            Mesh3D matchedMesh = meshLibrary.TryGetValue(objDto.MeshName, out var mesh) ? mesh : null;

                            var translation = objDto.Translation != null
                                ? new Vector3(objDto.Translation.X, objDto.Translation.Y, objDto.Translation.Z)
                                : Vector3.Zero;

                            zone.Objects.Add(new SceneObject
                            {
                                InstanceName = objDto.InstanceName,
                                SharedMesh = matchedMesh,
                                WorldTransform = Matrix4x4.CreateTranslation(translation)
                            });
                        }
                    }

                    Environments[zone.EnvironmentName] = zone;
                }
            }
        }

        // =====================================================================
        // [NEW ADDITION START] PhysicalObjectLibrary Loader Methods
        // =====================================================================
        // Parameterless overload loading physical_objects.json from wwwroot
        public void PhysicalObjectLibrary()
        {
            string jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "physical_objects.json");
            PhysicalObjectLibrary(jsonPath);
        }

        public void PhysicalObjectLibrary(string jsonFilePath)
        {
            if (!File.Exists(jsonFilePath))
            {
                throw new FileNotFoundException($"Physical objects data file not found at: {jsonFilePath}");
            }

            string jsonContent = File.ReadAllText(jsonFilePath).Trim();
            if (string.IsNullOrEmpty(jsonContent)) return;

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            if (jsonContent.StartsWith("["))
            {
                var entries = JsonSerializer.Deserialize<List<PhysicalObjectEntry>>(jsonContent, options);
                if (entries == null) return;

                foreach (var entry in entries)
                {
                    if (!string.IsNullOrWhiteSpace(entry.Id))
                    {
                        PhysicalObjects[entry.Id] = entry;
                    }
                }
            }
            else
            {
                var singleEntry = JsonSerializer.Deserialize<PhysicalObjectEntry>(jsonContent, options);
                if (singleEntry != null && !string.IsNullOrWhiteSpace(singleEntry.Id))
                {
                    PhysicalObjects[singleEntry.Id] = singleEntry;
                }
            }
        }
        // =====================================================================
        // [NEW ADDITION END] PhysicalObjectLibrary Loader Methods
        // =====================================================================
    }
}