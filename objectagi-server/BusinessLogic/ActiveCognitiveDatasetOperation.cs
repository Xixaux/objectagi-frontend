namespace FrontEndObjectAGI.Server.BusinessLogic
{
    /// <summary>
    /// Manages AI's ability to perform cognitive actions. 
    /// For the purposes of the program, the data is represented by an array, 
    /// even if it's a user input string.
    /// </summary>
    public class ActiveCognitiveDatasetOperation
    {
        public int[,,] active_dataset_3d;
        public double[,] active_dataset_2d;

        public ActiveCognitiveDatasetOperation()
        {
            // Note: These arrays are filled with random values for initialization
            System.Random rand = new System.Random();

            // Initialize 3D Array (3x3x3)
            active_dataset_3d = new int[3, 3, 3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    for (int k = 0; k < 3; k++)
                        active_dataset_3d[i, j, k] = rand.Next(1, 101);

            // Initialize 2D Array (10x10)
            active_dataset_2d = new double[10, 10];
            for (int i = 0; i < 10; i++)
                for (int j = 0; j < 10; j++)
                    active_dataset_2d[i, j] = rand.NextDouble();
        }
    }
}