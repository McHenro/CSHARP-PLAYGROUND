
namespace MyFirstProj
{
    class Program
    {
        static void Main (string[] args)
        {
            // Object = An instance of a class
            //          Object can have fields and methods

            Human human1 = new Human();
            Human human2 = new Human();

            human1.name  = "Henry";
            human1.age = 37;

            human2.name  = "Sandra";
            human2.age = 30;

            human1.Eat();
            human1.Sleep();
            human2.Eat();
            human2.Sleep();

        }
    }

    class Human
    {
        public string name;
        public int age;

        public void Eat()
        {
            Console.WriteLine( name + " " + "is eating!," + " " + age + "years of age");
        }
        public void Sleep()
        {
            Console.WriteLine( name + " " + "is sleeping" + " " + age + "years of age");
        }

    }
   
}