namespace DBRelationship.Entities
{
    public class Backpack
    {
        public int Id { get; set; }
        public string Description { get; set; }

        public Character Character { get; set; }
    }
}
