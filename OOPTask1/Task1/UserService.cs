using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    public class UserService
    {
        private User[] users = new User[5] {new User(1, "Chinara", "chinara@gamil.com"),
                                         new User(2, "Raksana", "raksana@gmail.com"),
                                         new User(3, "Nicat", "nicat@gmail.com"),
                                         new User(4, "Kamran", "kamran@gmail.com"),
                                         new User(5, "Aqil", "aqil@gmail.com"),
                                            };


        public void Create(User user)
        {
            for (int i = 0; i < users.Length; i++)
            {
                if (users[i] is not null && users[i].Id == user.Id)
                {
                    Console.WriteLine("Bu id-e mexsus user var.");
                    return;
                }
            }

            User[] newArr = new User[users.Length + 1];

            for (int i = 0; i < users.Length; i++)
            {
                newArr[i] = users[i];
            }

            newArr[newArr.Length - 1] = user;

            users = newArr;

            Console.WriteLine("User ugurla elave edildi.");

        }

        public User GetById(int id)
        {
            for (int i = 0; i < users.Length; i++)
            {
                if (users[i] != null && users[i].Id == id)
                {
                    return users[i];
                }
            }

            return null;
        }

        public void GetAll()
        {
            Console.WriteLine("\n📃 Movcud istifadeciler:");
            foreach (var user in users)
            {
                if (user != null)
                    Console.WriteLine($"{user.Id} - {user.UserName} - {user.Email}");
            }
        }

        public void Delete(int id)
        {
            bool found = false;
            User[] newArr = new User[users.Length - 1];
            int index = 0;

            for (int i = 0; i < users.Length; i++)
            {
                if (users[i].Id == id)
                {
                    found = true;
                    continue;
                }

                if (index < newArr.Length)
                {
                    newArr[index++] = users[i];
                }

            }

            if (!found)
            {
                Console.WriteLine("user Tapilmadi");
                return;
            }

            users = newArr;

            Console.WriteLine("User silindi");

        }
    }
}
