namespace oop
{
    public class Program
    {
       public static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Person person1 = new Person("dato", "jgamaia", 20, "Harvard");
            Console.WriteLine(person1);
            Person person2 = new Person("ana", "anaaaa", 18);
            Console.WriteLine(person2);


            Cat cat1 = new Cat("Mimi", "2 years");
            Cat cat2 = new Cat("Tom", "3 years");

            cat1.Speak();
            cat2.Speak();

            Bank anagarishii = new Bank(1000);
            anagarishii.Shetana(500);
            anagarishii.gatana(200);

            
        }
    }
}
