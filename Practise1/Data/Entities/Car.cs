namespace Practise1.Data.Entities
{
    public class Car
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string ImageUrl { get; set; }

        public int Seats { get; set; }

        public int Luggage { get; set; }

        public int Doors { get; set; }

        public decimal Price { get; set; }

        public int Likes { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
