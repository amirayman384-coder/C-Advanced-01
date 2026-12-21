namespace C__Advanced_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             * Advanced C# - Generics
             *
             * Q1: What is a generic class? Why use generics?
             *   A generic class is a class that works with a type given later as a
             *   type parameter, like class Container<T>. The type is chosen when you
             *   create the object: new Container<int>().
             *   Why use generics?
             *   - Type safety: errors are caught at compile time, not at runtime.
             *   - No boxing/unboxing and no casting, so better performance.
             *   - Code reuse: write the logic once and use it with any type.
             *
             * Q17: What is the difference between covariance and contravariance?
             *   Covariance     : keyword 'out', T is output only (return values),
             *                    direction Derived -> Base
             *                    IProducer<Dog> can be used as IProducer<Animal>.
             *   Contravariance : keyword 'in', T is input only (parameters),
             *                    direction Base -> Derived
             *                    IConsumer<Animal> can be used as IConsumer<Dog>.
             *   Both work only on interfaces and delegates, with reference types.
             */

            // Q2
            Console.WriteLine("--- Q2: Container<T> ---");
            Container<string> names = new Container<string>();
            names.Add("Ahmed");
            names.Add("Sara");
            Console.WriteLine(names.Get(1));

            // Q3
            Console.WriteLine("\n--- Q3: Pair<TKey, TValue> ---");
            Pair<int, string> pair = new Pair<int, string>(1, "One");
            Console.WriteLine(pair);

            // Q4
            Console.WriteLine("\n--- Q4: Swap<T> ---");
            int x = 5, y = 10;
            GenericMethods.Swap(ref x, ref y);
            Console.WriteLine($"x = {x}, y = {y}");

            // Q5
            Console.WriteLine("\n--- Q5: FindMax<T> ---");
            Console.WriteLine(GenericMethods.FindMax(new[] { 3, 9, 2, 7 }));
            Console.WriteLine(GenericMethods.FindMax(new[] { "apple", "pear", "banana" }));

            // Q6
            Console.WriteLine("\n--- Q6: IRepository<T> ---");
            IRepository<Customer> repo = new InMemoryRepository<Customer>();
            repo.Add(new Customer { Id = 1, Name = "Mona" });
            repo.Add(new Customer { Id = 2, Name = "Omar" });
            repo.GetById(2)?.Print();
            Console.WriteLine($"Total customers: {repo.GetAll().Count()}");

            // Q7
            Console.WriteLine("\n--- Q7: struct constraint ---");
            ValueHolder<int> holder = new ValueHolder<int> { Value = 42 };
            Console.WriteLine($"HasValue = {holder.HasValue}, Value = {holder.Value}");

            // Q8
            Console.WriteLine("\n--- Q8: class constraint ---");
            ReferenceHolder<string> refHolder = new ReferenceHolder<string>();
            Console.WriteLine($"IsNull = {refHolder.IsNull}");

            // Q9
            Console.WriteLine("\n--- Q9: new() constraint ---");
            Factory<Customer> factory = new Factory<Customer>();
            Customer created = factory.Create();
            Console.WriteLine($"Created: {created.GetType().Name}");

            // Q10
            Console.WriteLine("\n--- Q10: interface constraint ---");
            new Printer<Customer>().PrintItem(new Customer { Id = 7, Name = "Hany" });

            // Q11
            Console.WriteLine("\n--- Q11: base class constraint ---");
            new EntityPrinter<Customer>().ShowId(new Customer { Id = 9 });

            // Q12
            Console.WriteLine("\n--- Q12: multiple constraints ---");
            new Manager<Customer>().CreateAndPrint(15);

            // Q13 + Q14
            Console.WriteLine("\n--- Q13/Q14: default + SafeList<T> ---");
            SafeList<int> safeInts = new SafeList<int>();
            safeInts.Add(100);
            Console.WriteLine($"Valid index  : {safeInts.Get(0)}");
            Console.WriteLine($"Invalid index: {safeInts.Get(5)}");

            SafeList<string> safeStrings = new SafeList<string>();
            Console.WriteLine($"Invalid index (string): {safeStrings.Get(3) ?? "null"}");

            // Q15
            Console.WriteLine("\n--- Q15: Covariance (out) ---");
            IProducer<Dog> dogProducer = new DogProducer();
            IProducer<Animal> animalProducer = dogProducer;
            Console.WriteLine($"Produced: {animalProducer.Produce().Name}");

            // Q16
            Console.WriteLine("\n--- Q16: Contravariance (in) ---");
            IConsumer<Animal> animalConsumer = new AnimalConsumer();
            IConsumer<Dog> dogConsumer = animalConsumer;
            dogConsumer.Consume(new Dog());

            // Q18
            Console.WriteLine("\n--- Q18: static members in generics ---");
            _ = new Counter<int>();
            _ = new Counter<int>();
            _ = new Counter<string>();
            Console.WriteLine($"Counter<int>.Count    = {Counter<int>.Count}");
            Console.WriteLine($"Counter<string>.Count = {Counter<string>.Count}");

            // Q19
            Console.WriteLine("\n--- Q19: inheriting from a generic class ---");
            IntContainer ints = new IntContainer();
            ints.Add(10);
            ints.Add(20);
            Console.WriteLine($"Sum = {ints.Sum()}");

            SpecialContainer<string> special = new SpecialContainer<string>();
            special.Add("first");
            special.Add("last");
            Console.WriteLine($"Last = {special.Last()}");

            NamedPair<double> named = new NamedPair<double>("Pi", 3.14);
            Console.WriteLine(named);

            // Q20
            Console.WriteLine("\n--- Q20: Cache<TKey, TValue> ---");
            Cache<string, string> cache = new Cache<string, string>(TimeSpan.FromSeconds(5));
            cache.Add("user1", "Ahmed");
            cache.Add("temp", "Short life", TimeSpan.FromMilliseconds(500));

            Console.WriteLine($"Contains user1: {cache.Contains("user1")}");
            Console.WriteLine($"Get user1     : {cache.Get("user1")}");
            Console.WriteLine($"Contains temp : {cache.Contains("temp")}");

            Thread.Sleep(700);   // wait for "temp" to expire
            Console.WriteLine($"Contains temp after expiry: {cache.Contains("temp")}");
            Console.WriteLine($"Get temp after expiry     : {cache.Get("temp") ?? "null"}");

            cache.Remove("user1");
            Console.WriteLine($"Contains user1 after Remove: {cache.Contains("user1")}");
        }
    }
}