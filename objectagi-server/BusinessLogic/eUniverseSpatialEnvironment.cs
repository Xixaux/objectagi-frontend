namespace FrontEndObjectAGI.Server.BusinessLogic
{
    // 1. Define what a Cube is (position + size)
    public class Cube
    {
        public int X { get; set; }      // bottom-left-front corner
        public int Y { get; set; }
        public int Z { get; set; }

        public int SizeX { get; set; } = 1;   // default 1×1×1
        public int SizeY { get; set; } = 1;
        public int SizeZ { get; set; } = 1;

        public string Name { get; set; } = "Cube";   // optional label
        public int ColorId { get; set; } = 1;        // optional

        public Cube(int x, int y, int z, int size = 1)
        {
            X = x; Y = y; Z = z;
            SizeX = SizeY = SizeZ = size;
        }

        public Cube(int x, int y, int z, int sx, int sy, int sz)
        {
            X = x; Y = y; Z = z;
            SizeX = sx; SizeY = sy; SizeZ = sz;
        }
    }

    // 2. Your spatial environment with cube support
    public class eUniverseSpatialEnvironment
    {
        // The actual 10×10×10 grid. We store the Cube object that owns each cell (null = empty)
        public Cube[,,] Grid { get; private set; }

        // Optional: quick lookup of all placed cubes
        public List<Cube> AllCubes { get; private set; } = new List<Cube>();

        public eUniverseSpatialEnvironment()
        {
            Grid = new Cube[10, 10, 10];
        }

        // Place a cube into the grid (marks all its cells)
        public bool PlaceCube(Cube cube)
        {
            // Check bounds
            if (cube.X < 0 || cube.Y < 0 || cube.Z < 0 ||
                cube.X + cube.SizeX > 10 ||
                cube.Y + cube.SizeY > 10 ||
                cube.Z + cube.SizeZ > 10)
                return false;

            // Optional: check for overlap (uncomment if you want collision)
            // if (IsOverlapping(cube)) return false;

            // Mark every cell the cube occupies
            for (int x = cube.X; x < cube.X + cube.SizeX; x++)
            for (int y = cube.Y; y < cube.Y + cube.SizeY; y++)
            for (int z = cube.Z; z < cube.Z + cube.SizeZ; z++)
            {
                Grid[x, y, z] = cube;
            }

            AllCubes.Add(cube);
            return true;
        }

        // Check if a world position is occupied by any cube
        public bool IsOccupied(int x, int y, int z)
        {
            if (x < 0 || x >= 10 || y < 0 || y >= 10 || z < 0 || z >= 10)
                return false;
            return Grid[x, y, z] != null;
        }

        // Get the cube at a position (null = empty)
        public Cube GetCubeAt(int x, int y, int z)
        {
            if (x < 0 || x >= 10 || y < 0 || y >= 10 || z < 0 || z >= 10)
                return null;
            return Grid[x, y, z];
        }

        // Remove a cube from the world
        public void RemoveCube(Cube cube)
        {
            for (int x = cube.X; x < cube.X + cube.SizeX; x++)
            for (int y = cube.Y; y < cube.Y + cube.SizeY; y++)
            for (int z = cube.Z; z < cube.Z + cube.SizeZ; z++)
            {
                if (Grid[x, y, z] == cube)
                    Grid[x, y, z] = null;
            }
            AllCubes.Remove(cube);
        }

        // Optional: check if a new cube would overlap existing ones
        public bool IsOverlapping(Cube cube)
        {
            for (int x = cube.X; x < cube.X + cube.SizeX; x++)
            for (int y = cube.Y; y < cube.Y + cube.SizeY; y++)
            for (int z = cube.Z; z < cube.Z + cube.SizeZ; z++)
            {
                if (x < 0 || x >= 10 || y < 0 || y >= 10 || z < 0 || z >= 10) continue;
                if (Grid[x, y, z] != null) return true;
            }
            return false;
        }
    }
}