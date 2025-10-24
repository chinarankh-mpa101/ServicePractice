namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            UserService userService = new UserService();

            Console.WriteLine("Id daxil edin: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Username-i daxil edin: ");
            string username = Console.ReadLine();

            Console.WriteLine("User email daxil edin: ");
            string email = Console.ReadLine();

            User user = new User(id, username, email);

            userService.Create(user);

            userService.GetAll();

            Console.WriteLine("Silmek istediyiniz userin id-sini daxil edin:");
            int userIdForDelete = Convert.ToInt32(Console.ReadLine());

            userService.Delete(userIdForDelete);

            userService.GetAll();


            Console.WriteLine("Axtarmaq istediyiniz userin id-sini daxil edin:");
            int userId = Convert.ToInt32(Console.ReadLine());
            User user1 = userService.GetById(userId);

            if (user1 != null)
            {
                Console.WriteLine($"{user1.UserName} {user1.Email}");
            }
            else
            {
                Console.WriteLine("User tapilmadi");
            }


        }
    }
}
