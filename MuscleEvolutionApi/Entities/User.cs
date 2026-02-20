namespace MuscleEvolutionApi.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Weight { get; set; }
        public double Height { get; set; }
        public double WeightGoal { get; set; }
        public string HashPassword { get; set; }
    }
}
