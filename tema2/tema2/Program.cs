using System;

class Program
{
    // 1.

    public static bool CheckAge(int age)
    {
        return age >= 18;
    }

    public static int Add(int a, int b)
    {
        return a + b;
    }

    // 2. 
    class User
    {
        public string Login;
        public string Password;
        public string Email;
        public int Age;
        public string Phone;
    }

    static void Main()
    {
        int result = Add(5, 3);
        Console.WriteLine(result);

        User user = new User();
        user.Login = "Valdep";
        user.Password = "0000";
        user.Email = "sokoln728@gmail.com";
        user.Age = 19;
        user.Phone = "+79960247404";

        Console.WriteLine($"\nПользователь создан:");
        Console.WriteLine($"Логин: {user.Login}");
        Console.WriteLine($"Email: {user.Email}");
        Console.WriteLine($"Возраст: {user.Age}");
        Console.WriteLine($"Телефон: {user.Phone}");
    }
}