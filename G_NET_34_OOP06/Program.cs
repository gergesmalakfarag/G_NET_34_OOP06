using G_NET_34_OOP06.the_Movie_Ticket;

namespace G_NET_34_OOP06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions
            #region Q1 :
            //What is abstraction in OOP?
            //Abstraction is a fundamental principle of Object-Oriented Programming (OOP) that focuses on hiding the complex implementation details of an object and exposing only the essential features and functionalities to the user. It allows developers to create a simplified and more user-friendly interface for interacting with objects, while keeping the underlying complexity hidden.
            //In OOP, abstraction is achieved through the use of abstract classes and interfaces. An abstract class can contain both abstract and concrete methods, while an interface only contains abstract methods. By using abstraction, developers can create more modular and maintainable code, as it allows for better separation of concerns and promotes code reusability.
            //In summary, abstraction in OOP is the process of hiding the complex implementation details of an object and exposing only the essential features and functionalities to the user, which helps in creating a simplified and more user-friendly interface for interacting with objects.

            //How is it different from encapsulation?
            //Abstraction and encapsulation are two fundamental concepts in Object-Oriented Programming (OOP) that are often confused but serve different purposes.
            //Abstraction focuses on hiding the complex implementation details of an object and exposing only the essential features and functionalities to the user. It allows developers to create a simplified and more user-friendly interface for interacting with objects, while keeping the underlying complexity hidden.
            //Encapsulation, on the other hand, is the process of bundling data (attributes) and methods (functions) that operate on that data into a single unit called a class. It also involves restricting access to certain components of an object, which is achieved through access modifiers (e.g., private, protected, public). Encapsulation helps in protecting the internal state of an object from unauthorized access and modification, ensuring data integrity and security.
            //In summary, abstraction is about hiding complexity and providing a simplified interface, while encapsulation is about bundling data and methods together and controlling access to them. Both concepts are essential for creating modular, maintainable, and secure code in OOP.

            //Give a real - world example(not from the session) that shows the difference between the two?
            //A real-world example that illustrates the difference between abstraction and encapsulation is a car.
            //Abstraction: When you drive a car, you interact with a simplified interface (steering wheel, pedals, gear shift) that allows you to control the car without needing to understand the complex mechanics of how the engine works, how the transmission operates, or how the braking system functions. The car's design abstracts away the complexity and provides a user-friendly interface for driving.
            //Encapsulation: The car's internal components (engine, transmission, braking system) are encapsulated within the car's body. The car manufacturer has designed the car in such a way that you cannot directly access or modify these internal components without proper tools and knowledge. This encapsulation protects the internal workings of the car from unauthorized access and ensures that the car operates safely and efficiently.
            //In this example, abstraction is represented by the user-friendly interface of the car that allows you to drive without understanding the complex mechanics, while encapsulation is represented by the protection of the car's internal components from unauthorized access and modification.

            #endregion

            #region Q2 :
            //What is the difference between an abstract class and an interface?
            //An abstract class and an interface are both used to achieve abstraction in Object-Oriented Programming (OOP), but they have some key differences:
            //1. Abstract Class:
            //   - An abstract class can contain both abstract methods (without implementation) and concrete methods (with implementation).
            //   - It can have fields (variables) and constructors.
            //   - A class can inherit from only one abstract class (single inheritance).
            //   - Abstract classes are used when there is a common base class that provides some shared implementation for its subclasses, while still allowing for specific implementations in the subclasses.
            //   - Example: A "Vehicle" abstract class that has a concrete method "StartEngine()" and an abstract method "Drive()". Subclasses like "Car" and "Motorcycle" can inherit from the "Vehicle" class and provide their own implementation of the "Drive()" method.

            //2. Interface:
            //   - An interface can only contain abstract methods (without implementation) and properties. It cannot have fields or constructors.
            //   - A class can implement multiple interfaces (multiple inheritance).
            //   - Interfaces are used to define a contract that classes must adhere to, without providing any implementation. They are often used to achieve polymorphism and to allow for more flexible and decoupled code.
            //   - Example: An "IDrivable" interface that defines a method "Drive()". Both "Car" and "Bicycle" classes can implement the "IDrivable" interface and provide their own implementation of the "Drive()" method.


            //When would you choose one over the other?
            //You would choose an abstract class over an interface when:
            //1. You want to provide some common implementation for multiple related classes. An abstract class allows you to define both abstract and concrete methods, which can be shared among subclasses.
            //2. You want to define fields or constructors that can be used by subclasses. Abstract classes can have fields and constructors, while interfaces cannot.
            //3. You want to use single inheritance. If you want to create a class hierarchy where subclasses inherit from a common base class, an abstract class is more suitable.
            //You would choose an interface over an abstract class when:
            //1. You want to define a contract that multiple unrelated classes can implement. Interfaces allow for multiple inheritance, so different classes can implement the same interface without being related in a class hierarchy.
            //2. You want to achieve polymorphism without providing any implementation. Interfaces are ideal for defining a set of methods that must be implemented by any class that implements the interface, without dictating how those methods should be implemented.
            //3. You want to decouple your code and promote flexibility. Interfaces allow for more flexible and decoupled code, as they do not impose any implementation details on the classes that implement them.
            //In summary, the choice between an abstract class and an interface depends on the specific requirements of your design and the relationships between the classes in your application. If you need to provide shared implementation and have a clear class hierarchy, an abstract class may be more appropriate. If you need to define a contract for unrelated classes and promote flexibility, an interface may be the better choice.


            #endregion

            #region Q3 :
            //Look at the following code and answer the questions below:
            /*
             public abstract class Appliance
             {
                 public string Brand { get; set; }

                 protected Appliance(string brand) { Brand = brand; }

                 public abstract double PowerConsumption();

                 public virtual string Status() => "Standby";

                 public string Label() => $"{Brand} - {PowerConsumption()}W";
             }
             
             public class WashingMachine : Appliance
             {
                 public WashingMachine(string brand) : base(brand) { }
                 public override double PowerConsumption() => 500;
                 public override string Status() => "Washing";
             }
            public class Toaster : Appliance
             {
                 public Toaster(string brand) : base(brand) { }
                 public override double PowerConsumption() => 800;
             }
         */
            #region a)
            //Can you write: Appliance a = new Appliance("LG"); ? Why or why not?
            //No, you cannot write "Appliance a = new Appliance("LG");" because "Appliance" is an abstract class. Abstract classes cannot be instantiated directly. They are meant to be subclassed, and you can only create instances of the concrete subclasses (like "WashingMachine" or "Toaster") that inherit from the abstract class.
            //In this case, you would need to create an instance of a concrete subclass, such as:
            //Appliance a = new WashingMachine("LG");
            //or
            //Appliance a = new Toaster("LG");
            //This way, you can utilize the properties and methods defined in the abstract class through the concrete subclass instances.


            #endregion

            #region b)
            //What is the difference between the three methods: PowerConsumption(), Status(), and Label()?
            //1. PowerConsumption(): This is an abstract method defined in the "Appliance" class. It does not have an implementation in the abstract class and must be overridden by any concrete subclass that inherits from "Appliance". The purpose of this method is to return the power consumption of the appliance in watts (W). Each subclass will provide its own implementation of this method to specify the power consumption for that particular appliance.
            //2. Status(): This is a virtual method defined in the "Appliance" class. It has a default implementation that returns the string "Standby". However, subclasses can choose to override this method to provide a different status message. For example, the "WashingMachine" class overrides the "Status()" method to return "Washing", while the "Toaster" class does not override it, so it will return the default "Standby" status.

            //Why did the designer make each one abstract, virtual, or concrete?
            //The designer made each method abstract, virtual, or concrete based on the intended use and behavior of the methods:
            //1. PowerConsumption() is made abstract because it is a method that must be implemented by all subclasses of "Appliance". Each appliance will have a different power consumption value, so it makes sense to require subclasses to provide their own implementation of this method.
            //2. Status() is made virtual because it provides a default implementation that can be used by subclasses, but it also allows subclasses to override it if they want to provide a different status message. This gives flexibility to the subclasses while still providing a common behavior for those that do not need to override it.
            //3. Label() is made concrete because it provides a complete implementation that can be used by all subclasses without modification. It uses the properties and methods defined in the abstract class to generate a label for the appliance, and there is no need for subclasses to override this method since it can work with any subclass as long as they implement the required properties and methods.
            //In summary, the designer made PowerConsumption() abstract to enforce implementation in subclasses, Status() virtual to allow for optional overriding, and Label() concrete to provide a ready-to-use method for all subclasses without requiring modification.


            #endregion

            #region c)
            //If you call Status() on a Toaster object, what will it return? Why ?
            //If you call Status() on a Toaster object, it will return "Standby". This is because the "Toaster" class does not override the "Status()" method, so it will use the default implementation provided in the "Appliance" abstract class. The default implementation of the "Status()" method returns the string "Standby", which is why calling Status() on a Toaster object will yield that result.
            //In contrast, if you call Status() on a WashingMachine object, it will return "Washing" because the "WashingMachine" class overrides the "Status()" method to provide a different implementation that returns "Washing" instead of the default "Standby".
            //In summary, the Toaster object will return "Standby" when calling Status() because it does not override the method and relies on the default implementation from the abstract class.

            //why?
            //The reason why calling Status() on a Toaster object returns "Standby" is because the "Toaster" class does not provide its own implementation of the Status() method. In object-oriented programming, when a method is called on an object, the runtime checks if the object's class has an overridden version of that method. If it does, it executes the overridden method; if it does not, it falls back to the base class's implementation.
            //In this case, since the "Toaster" class does not override the Status() method, it uses the implementation from the "Appliance" abstract class, which returns "Standby". This is a fundamental aspect of inheritance and polymorphism in OOP, where subclasses can choose to override methods to provide specific behavior, but if they do not, they will inherit the behavior defined in the base class.
            //In contrast, the "WashingMachine" class does override the Status() method to return "Washing", which is why calling Status() on a WashingMachine object will yield "Washing" instead of "Standby". This illustrates how subclasses can customize behavior while still inheriting common functionality from the abstract class.
            //In summary, the Toaster object returns "Standby" when calling Status() because it does not override the method and relies on the default implementation from the abstract class, demonstrating the concept of inheritance and polymorphism in OOP.

            #endregion

            #endregion

            #region Q4 :
            //Look at the following code and answer the questions below:
            /*
             // File: Calculator.cs
public partial class Calculator
{
    public double LastResult { get; private set; }
    partial void OnCalculated(double result);

    public double Add(double a, double b)
    {
        LastResult = a + b;
        OnCalculated(LastResult);
        return LastResult;
    }
}

// File: Calculator.Logging.cs
public partial class Calculator
{
    partial void OnCalculated(double result)
    {
        Console.WriteLine($"Log: result = {result}");
    }
}

// File: DoubleExtensions.cs
public static class DoubleExtensions
{
    public static string ToCurrency(this double value)
        => $"${value:F2}";
}
*/
            #region a)
            //What is a partial class?
            //A partial class is a feature in C# that allows a class to be defined across multiple files. This means that the definition of a class can be split into two or more separate files, and the compiler will combine them into a single class at compile time. Each part of the partial class must use the "partial" keyword in its declaration, and all parts must have the same access level (e.g., public, internal) and namespace.
            //Partial classes are useful for organizing code, especially in large projects, as they allow developers to separate different aspects of a class's functionality into different files. For example, you might have one file that contains the core logic of the class and another file that contains logging or extension methods related to that class. This can improve readability and maintainability by keeping related code together while still allowing for separation of concerns.
            //In the provided code, the "Calculator" class is defined as a partial class across two files: "Calculator.cs" and "Calculator.Logging.cs". The first file contains the main logic for the Calculator class, while the second file contains a partial method implementation for logging the results of calculations. This demonstrates how partial classes can be used to organize code and separate different functionalities within the same class.
            //In summary, a partial class is a class that can be defined across multiple files, allowing for better organization and separation of concerns in large projects.

            //Why would a developer split Calculator into two files?
            //A developer might split the Calculator class into two files for several reasons:
            //1. Separation of Concerns: By splitting the Calculator class into two files, the developer can separate the core functionality of the calculator (e.g., performing calculations) from additional features such as logging. This makes it easier to manage and maintain the code, as each file focuses on a specific aspect of the class's functionality.
            //2. Improved Readability: Having a large class with multiple responsibilities can make it difficult to read and understand. By splitting the class into smaller, more focused files, the developer can improve readability and make it easier for other developers to navigate the codebase.
            //3. Collaboration: In a team environment, multiple developers may need to work on the same class simultaneously. By using partial classes, different developers can work on different parts of the class without causing conflicts in the code. For example, one developer could work on the core logic of the Calculator class while another developer works on the logging functionality in a separate file.
            //4. Code Organization: In larger projects, it can be beneficial to organize code into different files based on functionality or features. This can help keep the project organized and make it easier to find specific pieces of code when needed.
            //In summary, a developer might split the Calculator class into two files to achieve better separation of concerns, improve readability, facilitate collaboration among developers, and enhance code organization in larger projects.
            //In the provided code, the "Calculator" class is defined as a partial class across two files: "Calculator.cs" and "Calculator.Logging.cs". The first file contains the main logic for the Calculator class, while the second file contains a partial method implementation for logging the results of calculations. This demonstrates how partial classes can be used to organize code and separate different functionalities within the same class.


            #endregion

            #region b)
            //What is a partial method ?
            //A partial method is a special type of method in C# that is declared within a partial class and is intended to be implemented in another part of the partial class. Partial methods are defined using the "partial" keyword and have a specific syntax that allows them to be optional. If a partial method is not implemented in any part of the partial class, it will be removed by the compiler, and any calls to that method will be ignored without causing a compile-time error.
            //Partial methods are typically used to provide hooks or extension points in a class, allowing developers to add functionality without modifying the existing code. They are often used in code generation scenarios, where a tool generates part of a class and allows developers to implement additional behavior through partial methods.
            //In the provided code, the "OnCalculated" method is declared as a partial method in the "Calculator" class. This means that it can be implemented in another part of the partial class, as seen in the "Calculator.Logging.cs" file, where it is implemented to log the result of calculations. If the "OnCalculated" method were not implemented in any part of the partial class, it would simply be ignored by the compiler, and calls to it would have no effect.
            //In summary, a partial method is a method declared within a partial class that can be optionally implemented in another part of the class. If it is not implemented, it will be removed by the compiler, and any calls to it will be ignored without causing errors. Partial methods are useful for providing extension points and allowing developers to add functionality without modifying existing code.

            //What happens if the OnCalculated() implementation in Calculator.Logging.cs is deleted — will the code still compile?
            //If the OnCalculated() implementation in Calculator.Logging.cs is deleted, the code will still compile without any errors. This is because partial methods are designed to be optional. If a partial method is declared but not implemented in any part of the partial class, the compiler will simply remove the method and ignore any calls to it.
            //In this case, if the OnCalculated() method is not implemented, any calls to it in the Calculator class (such as in the Add() method) will be ignored, and the code will continue to function without logging the results. The LastResult property will still be updated correctly, and the Add() method will return the correct result, but there will be no logging output since the OnCalculated() method is not implemented.
            //In summary, if the OnCalculated() implementation in Calculator.Logging.cs is deleted, the code will still compile and run without errors, but the logging functionality provided by that method will no longer be available.

            //Why?
            //The reason why the code will still compile and run without errors if the OnCalculated() implementation in Calculator.Logging.cs is deleted is because of how partial methods work in C#. Partial methods are designed to be optional, meaning that they can be declared without being implemented. If a partial method is declared but not implemented in any part of the partial class, the compiler will simply remove the method and ignore any calls to it.
            //In the provided code, the OnCalculated() method is declared as a partial method in the Calculator class. If the implementation of this method in Calculator.Logging.cs is deleted, the compiler will recognize that the method is declared but not implemented, and it will remove the method from the compiled code. Any calls to OnCalculated() in the Calculator class will be ignored, and there will be no compile-time errors because the method is optional.
            //This allows developers to provide extension points in their code without requiring them to implement every method, which can be particularly useful in scenarios like code generation or when providing hooks for additional functionality. In this case, the logging functionality provided by the OnCalculated() method will simply be unavailable if the implementation is deleted, but the core functionality of the Calculator class will still work as intended.
            //In summary, the code will still compile and run without errors if the OnCalculated() implementation in Calculator.Logging.cs is deleted because partial methods are optional, and the compiler will remove any unimplemented partial methods and ignore calls to them without causing errors.
            #endregion

            #region c)
            //What is an extension method? 
            //An extension method is a special type of static method in C# that allows you to "add" new methods to existing types without modifying the original type or creating a new derived type. Extension methods are defined in static classes and are marked with the "this" keyword in the first parameter, which specifies the type that the method extends.
            //Extension methods provide a way to enhance the functionality of existing types, including those that you do not have control over (such as types from the .NET Framework or third-party libraries). They allow you to call the new method as if it were an instance method on the extended type, making the code more readable and intuitive.
            //In the provided code, the DoubleExtensions class defines an extension method called ToCurrency() for the double type. This method takes a double value and formats it as a currency string. By using this extension method, you can call ToCurrency() on any double value, like this:

            //What are the three rules for writing one?
            //1. The extension method must be defined in a static class. This is a requirement for all extension methods, as they are essentially static methods that are called as if they were instance methods on the extended type.
            //2. The extension method itself must be a static method. This is because extension methods are not associated with an instance of the class, but rather with the type they are extending.
            //3. The first parameter of the extension method must be preceded by the "this" keyword, and it specifies the type that the method extends. This allows you to call the extension method as if it were an instance method on the extended type.
            //In the provided code, the ToCurrency() method is an extension method for the double type. It is defined in a static class (DoubleExtensions), it is a static method, and its first parameter is preceded by the "this" keyword, indicating that it extends the double type. This allows you to call ToCurrency() on any double value to format it as a currency string.

            #endregion

            #region d) 
            //What will the following code print?
            /*
             Calculator calc = new Calculator();
             double result = calc.Add(19.5, 0.5);
             Console.WriteLine(result.ToCurrency());
             */
            //The code will print the following output:
            //Log: result = 20
            //$20.00
            //Here's a breakdown of what happens in the code:
            //1. A new instance of the Calculator class is created and assigned to the variable "calc".
            //2. The Add() method is called on the "calc" object with the arguments 19.5 and 0.5. This method calculates the sum of the two numbers, which is 20, and assigns it to the LastResult property.
            //3. The OnCalculated() partial method is called within the Add() method, which triggers the implementation in Calculator.Logging.cs to log the result. This will print "Log: result = 20" to the console.
            //4. Finally, the result (which is 20) is formatted as a currency string using the ToCurrency() extension method defined in DoubleExtensions.cs. This will format the number as "$20.00" and print it to the console.

            #endregion
            #endregion
            #endregion

            #region Part 02 : Practical (Extending the Movie Ticket Booking System)

            Cinema myCinema = new Cinema();
            myCinema.Open();

            
            var t1 = new StandardTicket("Inception", 80, "A5");
            var t2 = new VIPTicket("Avengers", 200);
            var t3 = new IMAXTicket("Dune", 130);

            t1.Book(); t2.Book(); t3.Book();

            myCinema.AddTicket(t1);
            myCinema.AddTicket(t2);
            myCinema.AddTicket(t3);
            myCinema.PrintAllTickets();

            Console.WriteLine("\n--- Polymorphism: Final Price per Ticket ---");
            Ticket[] ticketArray = myCinema.GetTicketArray();
            foreach (var t in ticketArray)
            {
                Console.WriteLine($"{t.GetType().Name} => Final Price: {t.CalculateFinalPrice():F2}");
            }

            Console.WriteLine("\n--- Extension Method: Receipt ---");
            Console.WriteLine(t2.GenerateReceipt());

            Console.WriteLine("\n--- Extension Method: Total Revenue ---");
            Console.WriteLine($"Total Revenue: {ticketArray.TotalRevenue():F2}");

            myCinema.Close();
            #endregion
        }
    }
}
