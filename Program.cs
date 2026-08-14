using DBhotel.Context;
using DBhotel.Entity;

namespace DBhotel
{
    internal class Program
    {
        static void Main(string[] args)
        {

           using HotelContext context = new ();

            //context.Add(
            //    new FrontEndlogin()
            //    {
            //        password = "Ahmed",
            //        username = "Ahmed",
            //    }
            //    );

            // context.Add(
            //new Kitchenlogin()
            //{
            //    username = "Fatmaa",
            //    password = "Fatmaa",
            //}
            //);


            context.Add(
                new Reservation()
                {
                    FName = "Ahmed",
                    LName = "Elsayed",
                    Email = "ahmed@gmail.com",
                    PhoneNumber = "999-999-999",
                    Address = "234 Boom ave",
                    Gender = "Male",
                    State = "Alaska",
                    supply_status = true,
                    GuestNumber = 1,
                    apt_suite = "2",
                    dinner = 2,
                    lunch = 2,
                    leaving_time = new DateTime(2025, 6, 21),
                    arrival_time = new DateTime(2025, 6, 1),
                    Birthday = new DateTime(2017, 7, 2),
                    break_fast = 1,
                    food_bill = 22,
                    card_cvc = "345",
                    card_exp = "04/18",
                    card_number = "6788-6788-6788",
                    card_type = "MasterCard",
                    check_in = false,
                    cleaning = true,
                    City = "Cairo",
                    ZipCode = "11219",
                    room_floor = "6",
                    room_number = "103",
                    room_type = "Double",
                    payment_type = "Visa",
                    s_surprise = true,
                    total_bill = 341,
                    towel = true
                }
                );

            int r = context.SaveChanges();
            Console.WriteLine(r);
        }
    }
}
