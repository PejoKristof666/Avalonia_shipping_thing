using System;

namespace Avalonia_shipping_thing.Model
{
    public class Package
    {
        public string Id { get; private set; }
        public DateTimeOffset PostDate { get; private set; }
        public string FromCity { get; private set; }

        public string Name { get; set; }
        public string ToCity { get; set; }
        public string Status { get; set; }
        public int Price { get; set; }
        public int DaysLeft { get; set; }

        public Package(
            string id,
            string name,
            DateTimeOffset postDate,
            string fromCity,
            string toCity,
            string status,
            int price,
            int daysLeft)
        {
            Id = id;
            Name = name;
            PostDate = postDate;
            FromCity = fromCity;
            ToCity = toCity;
            Status = status;
            Price = price;
            DaysLeft = daysLeft;
        }

        public override string ToString()
        {
            return $"{Id} | {Name} | {Status} | {ToCity}";
        }
    }
}
