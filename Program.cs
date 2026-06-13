//Task1
// System.Console.Write("Enter first name: ");
// string firstname = Console.ReadLine();
// System.Console.Write("Enter Last name: ");
// string lastname = Console.ReadLine();
// System.Console.Write("Enter Age: ");
// int age = Convert.ToInt32(Console.ReadLine());

// var person = new Person()
// {
//     FirstName = firstname,
//     LastName = lastname,
//     Age = age
// };
// System.Console.WriteLine(person.GetInfo());


// class Person
// {
//     public string FirstName;
//     public string LastName;
//     public int Age;
//     public string GetInfo()
//     {
//         return $"{FirstName} {LastName} is {Age} years old.";
//     }
// }






//Task2
// var p = new Post();

// p.SetPost("This is our new post");

// System.Console.WriteLine("1-Like 2-Add comment 3-Get info");
// while (true)
// {
//     var a = Console.ReadLine();
//     switch (a)
//     {
//         case "1":
//             p.AddLike();
//             break;
//         case "2":
//             Console.Write("write comment: ");
//             var c = Console.ReadLine();
//             p.AddComment(c);
//             break;
//         case "3":
//             p.GetInfo();
//             break;
//         default:
//             return;
//     }
// }
// public class Post
// {
//     public string Text;
//     public int Likes;
//     public List<string> Comments=[];

//     public void SetPost(string text)
//     {
//         Text = text;
//     }
//     public void AddLike()
//     {
//         Likes++;
//     }
//     public void AddComment(string comment)
//     {
//         Comments.Add(comment);
//     }
//     public void GetInfo()
//     {
//         System.Console.WriteLine(Text);
//         System.Console.WriteLine($"Likes: {Likes}");
//         foreach(var c in Comments)
//         {
//             System.Console.WriteLine(c);
//         }
//     }
// }


//Task3
// System.Console.Write("Name: ");
// string Name = Console.ReadLine();
// System.Console.Write("Number: ");
// int  Number = Convert.ToInt32(Console.ReadLine());
// System.Console.Write("Position: ");
// string Position = Console.ReadLine();
// System.Console.Write("Team: ");
// string Team = Console.ReadLine();

// var player = new Player()
// {
//     Name = Name,
//     Number = Number,
//     Position = Position,
//     Team = Team
// };
// System.Console.WriteLine(player.GetInfo());
// player.ScoreGoal();
// player.AssistGoal("Neymar");
// class Player
// {
//     public string Name;
//     public int Number;
//     public string Position;
//     public string Team;
//     public string GetInfo()
//     {
//         return $"Name: {Name}\nNumber: {Number}\nPosition: {Position}\nTeam: {Team}";
//     }
//     public void ScoreGoal()
//     {
//         System.Console.WriteLine($"{Name} scores a goal!");
//     }
//     public void AssistGoal(string playername)
//     {
//         System.Console.WriteLine($"{Name} assists a goal for {playername}.");
//     }
// }



//Task4
// System.Console.Write("Firs Name: ");
// string firstName = Console.ReadLine();
// System.Console.Write("Last Name: ");
// string lastName = Console.ReadLine();
// System.Console.Write("Age: ");
// int age = Convert.ToInt32(Console.ReadLine());
// System.Console.Write("Position: ");
// string position = Console.ReadLine();
// System.Console.Write("Salary: ");
// double salary = Convert.ToDouble(Console.ReadLine());

// Employee emp = new Employee();

// emp.FirstName = firstName;
// emp.LastName = lastName;
// emp.Age = age;
// emp.Position = position;

// emp.SetSalary(salary);



// Console.WriteLine(emp.GetInfo());

// class Employee
// {
//     public string FirstName;
//     public string LastName;
//     public int Age;
//     public string Position;
//     public double Salary;
//     public void SetSalary(double salary)
//     {
//        Salary = salary; 
//     }
//      public double GetSalary()
//     {
//         return Salary;
//     }
//     public string GetInfo()
//     {
//         return $"FirstName: {FirstName}\nLastName: {LastName}\nAge: {Age}\nPosition: {Position}\nSalary: {Salary:0.0}";
//     }
// }


//Task1
// System.Console.Write("Firs Name: ");
// string firstName = Console.ReadLine();
// System.Console.Write("Last Name: ");
// string lastName = Console.ReadLine();
// System.Console.Write("Age: ");
// int age = Convert.ToInt32(Console.ReadLine());
// System.Console.Write("Addres: ");
// string address = Console.ReadLine();

// Person person = new Person();
// person.FirstName = firstName;
// person.LastName = lastName;
// person.Age = age;
// person.Address = address;
// Console.WriteLine("My name is " + person.GetFullName());
// Console.WriteLine("My birth year is " + person.GetBirthYear() + ".");

// class Person
// {
//      public string FirstName;
//      public string LastName;
//      public int Age;
//      public string Address;
//     public string GetFullName()
//     {
//         return $" {FirstName} {LastName}";
//     }
//     public int GetBirthYear()
//     {
//         return 2026 - Age;
//     }
// }


//Task2
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());

// Rectangle rect = new Rectangle();
// rect.Width = a;
// rect.Height = b;
// Console.WriteLine("Area = " + rect.GetArea());

// class Rectangle
// {
//     public double Width;
//     public double Height;

//     public double GetArea()
//     {
//         return Width * Height;
//     }
// }




// Console.Write("Name: ");
// string name = Console.ReadLine();
// Console.Write("Gradelevel: ");
// int gradelevel = Convert.ToInt32(Console.ReadLine());
// Console.Write("TestScores: ");
// int a = Convert.ToInt32(Console.ReadLine());
// int[] scoress = new int[a];
// for(int i = 0 ; i<a ; i++)
// {
//     scoress[i] = Convert.ToInt32(Console.ReadLine());
// }

// var n = new Student()
// {
//   Name = name,
//   GradeLavel = gradelevel,
//   TestScore = scoress
// };

// System.Console.WriteLine(n.GetAverage());


// class Student
// {
//     public string Name;
//     public int GradeLavel;
//     public int[] TestScore;
//     public string GetAverage()
//     {
//         double sum = 0;
//         int cnt = 0;
//     foreach(var i in TestScore)
//         {
//             sum+=i;
//             cnt++;
//         }
//         double Avarage = sum/cnt;
//         return $"Congratulations Shahrom Sharipov on achieving above average scores ({Avarage}) in grade {cnt}!";
//     }
// }