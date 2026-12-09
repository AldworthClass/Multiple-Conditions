namespace Multiple_Conditions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // AND (&&) Example - Are you a teen?

            int age;
            Console.WriteLine("How old are you?");
            age = Convert.ToInt32(Console.ReadLine());

            if (age >= 13 && age <= 19)
                Console.WriteLine("You are a teenager.");
            
  
            // AND Task 1 - Going to the Movies
            string working;
            double money;
            Console.WriteLine("How much money do you have?");
            Double.TryParse(Console.ReadLine(), out money);
            Console.WriteLine("Are you working (yes/no)?");
            working = Console.ReadLine().ToLower();
            if (working == "no" && money >= 20)
                Console.WriteLine("You can go to the movie");
           

            // AND Task 2 - Access Granted???
            string password;
            int guesses;
            Console.WriteLine("How many guesses did you take?");
            Int32.TryParse(Console.ReadLine(), out guesses);
            Console.WriteLine("What is the password?");
            password = Console.ReadLine(); // Passwords are case sensitive, so no ToLower()
            if (guesses < 5 && password == "santa")
                Console.WriteLine("Open Sesame.");
           

            // OR (||) Example - Pizza Topping
            string topping;
            Console.WriteLine("What is the pizza topping?");
            topping = Console.ReadLine().ToLower();
            if (topping == "pepperoni" || topping == "bacon")
                Console.WriteLine("I would eat this.");
           

            // Or Task 1 - Buss Pass
            Console.WriteLine("How old are you?");
            Int32.TryParse(Console.ReadLine(), out age);

            if (age <= 12 || age >= 60)
                Console.WriteLine("You get the discount.");
            

            
            // Or Task 2 - To Swim or not to Swim
            string weather;
            int temperature;
            Console.WriteLine("What is the temperature outside?");
            Int32.TryParse(Console.ReadLine(), out temperature);
            Console.WriteLine("What is the weather like (sunny/cloudy)?");
            weather = Console.ReadLine();
            if (weather == "sunny" || temperature > 25)
                Console.WriteLine("Swim Time!");


            // Putting it all together
            // Task 1 - Making the Team
            int average;
            string triedOut, invited;
            Console.WriteLine("What is your average?");
            Int32.TryParse(Console.ReadLine(), out average);
            Console.WriteLine("Have you tried out? (yes/no)");
            triedOut = Console.ReadLine().ToLower();
            Console.WriteLine("Were you invited be the coach?");
            invited = Console.ReadLine().ToLower();
            if (average >= 70 && (triedOut == "yes" || invited == "yes"))
            {
                Console.WriteLine("Welcome to the team");
            }

            // Task 2 - Making the Team
            double orderAmount;
            string province;
            Console.WriteLine("What is the order total?");
            Double.TryParse(Console.ReadLine(), out orderAmount);
            Console.WriteLine("What province are you from?");
            province = Console.ReadLine().ToLower();
            if (orderAmount > 50 && (province == "ontario" || province == "quebec"))
            {
                Console.WriteLine("You get free shipping");
            }


        }
    }
}