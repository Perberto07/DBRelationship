namespace DBRelationship.Entities
{
    public class Faction
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Character> Character { get; set; }

    }
}
