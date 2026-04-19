//1
// Teacher teacher1 = new Teacher("John Doe", "Mathematics", 10);
// teacher1.Teach();
// teacher1.SetExperience(12);
// Console.WriteLine($"Experience: {teacher1.GetExperience()} years");
// class Teacher
// {
//     private string FullName;
//     private string Subject;
//     private int Experience;
//     public Teacher(string fullName, string subject, int experience)
//     {
//         FullName = fullName;
//         Subject = subject;
//         Experience = experience;
//     }
//     public void Teach()
//     {
//         Console.WriteLine($"{FullName} is teaching {Subject}");
//     }
//     public void   SetExperience(int experience)
//     {
//         Experience = experience;
//     }
//     public int GetExperience()
//     {
//         return Experience;
//     }
// }


//2
// var student1 = new Student("Alice Smith", 20, "A");
// student1.Study();
// student1.SetGrade("A+");
// Console.WriteLine($"Grade: {student1.GetGrade()}");
// class Student
// {
//     private string FullName;
//     private int Age;
//     private string Grade;
//     public Student(string fullName, int age, string grade)
//     {
//         FullName = fullName;
//         Age = age;
//         Grade = grade;
//     }
//     public void Study()
//     {
//         Console.WriteLine($"{FullName} is studying ");
//     }
//     public void SetGrade(string grade)
//     {
//         Grade = grade;
//     }
//     public string GetGrade()
//     {        
//         return Grade;
//     }
// }

//3
// var patient1 = new Patient("Bob Johnson", 45, "Diabetes");
// patient1.GetFullName();
// patient1.AddMedicalHistory("Hypertension");
// patient1.GetMedicalHistory();
// var doctor1 = new Doctor("Dr. Emily Davis", "Endocrinology", 15);
// doctor1.TreartPatient(patient1);
// doctor1.PerformMedicalExamination(patient1);
// doctor1.PrescribeMedication(patient1, "Metformin");
// class Patient
// {
//     private string FullName;
//     private int Age;
//     private List<string> MedicalHistory;
//     public Patient(string fullName, int age, string medicalHistory)
//     {
//         FullName = fullName;
//         Age = age;
//         MedicalHistory = new List<string> { medicalHistory };
//     }
//     public void GetFullName()
//     {
//         Console.WriteLine($"Patient's Full Name: {FullName}");
//     }
//     public void AddMedicalHistory(string history)
//     {
//         MedicalHistory.Add(history);
//     }
//     public void GetMedicalHistory()
//     {
//         Console.WriteLine($"Medical History of {FullName}:");
//         foreach (var history in MedicalHistory)        
//         {
//             Console.WriteLine($"- {history}");  
//         }
//     }
// class Doctor
// {
//     private string FullName;
//     private string? Specialty;
//     private int Experience;
//     private List<Patient>? Patients;
//     public Doctor(string fullName, string specialty, int experience)
//     {
//         FullName = fullName;
//         Specialty = specialty;
//         Experience = experience;
//         Patients = new List<Patient>();
//     }
//     public void TreartPatient(Patient patient)
//     {
//         if (Patients != null)
//         {
//             Patients.Add(patient);
//             Console.WriteLine($"{FullName} is treating {patient.FullName}");
//         }
//     }
//     public void PerformMedicalExamination(Patient patient)
//     {
//         Console.WriteLine($"{FullName} is performing a medical examination on {patient.FullName}");
//     }
//     public void PrescribeMedication(Patient patient, string medication)
//     {
//         Console.WriteLine($"{FullName} is prescribing {medication} to {patient.FullName}");
//     }
//     public void SetExperience(int experience)
//     {
//         Experience = experience;
//     }
//     public int GetExperience()
//     {
//         return Experience;
//     }
// }
// }

//4
// var movie1 = new Movie("Inception", 2010);
// var actor1 = new Movie.Actor("Leonardo DiCaprio", 46, "Male", "Inception");
// actor1.GetMoviesPlayed();
// actor1.AddMovie("The Revenant");
// actor1.GetMoviesPlayed();  
// class Movie
// {
//     private string Title;
//     private int ReleaseYear;
//     public Movie(string title, int releaseYear)
//     {
//         Title = title;
//         ReleaseYear = releaseYear;
//     }
//     public class Actor
//     {
//         private string FullName;
//         private int Age;
//         private string Gender;
//         private string MoviesPlayed;

//         public Actor(string fullName, int age, string gender, string moviesPlayed)
//         {
//             FullName = fullName;
//             Age = age;
//             Gender = gender;
//             MoviesPlayed = moviesPlayed;

//         }
//         public void AddMovie(string movie)
//         {
//             MoviesPlayed += $", {movie}";
//         }
//         public void GetMoviesPlayed()        
//         {
//             Console.WriteLine($"Movies played by {FullName}: {MoviesPlayed}");
//         }
//         public void SetAge(int age)
//         {
//             Age = age;
//         }
//         public int GetAge()
//         {
//             return Age;
//         }
//         public void SetGender(string gender)
//         {
//             Gender = gender;    
//         }
//         public string GetGender()
//         {
//             return Gender; 
//         }
//     }
// }



//homework
//1
// var rectangle1 = new Rectangle(5.0, 3.0, "Red");
// Console.WriteLine($"Area: {rectangle1.GetArea()}");
// Console.WriteLine($"Perimeter: {rectangle1.GetPerimeter()}");
// class Rectangle
// {
//     public double Length;
//     public double Width;
//     public string Color;

//     public Rectangle(double length, double width, string color)
//     {
//         Length = length;
//         Width = width;
//         Color = color;
//     }
//     public double GetArea()
//     {
//         return Length * Width;
//     }
//     public double GetPerimeter()
//     {
//         return 2 * (Length + Width);
//     }
// }

//2
// var user1 = new User("Alice", "Smith", "password123");
// user1.Login("Alice", "password123");
// user1.GetFullInfo();
// user1.ChangePassword("password123", "newpassword456");
// user1.GetAccountAgeInDays();
// public class User
// {
//     public string FirstName;
//     public string LastName;
//     public string PasswordHash;
//     public bool ISLoggedIn;
//     public DateTime CreatedAt;
//     public User(string firstName, string lastName, string passwordHash)
//     {
//         FirstName = firstName;
//         LastName = lastName;
//         PasswordHash = passwordHash;
//         ISLoggedIn = false;
//         CreatedAt = DateTime.Now;
//     }
//     public void Login(string username, string password)
//     {
//         if (username == FirstName && password == PasswordHash)
//         {
//             ISLoggedIn = true;
//             Console.WriteLine($"{FirstName} {LastName} logged in successfully.");
//         }
//         else
//         {
//             Console.WriteLine("Invalid username or password.");
//         }
//     }
//     public void Logout()
//     {
//         ISLoggedIn = false;
//         Console.WriteLine($"{FirstName} {LastName} logged out successfully.");
//     }
//     public void GetFullInfo()
//     {
//         Console.WriteLine($"User: {FirstName} {LastName}");
//         Console.WriteLine($"Created At: {CreatedAt}");
//         Console.WriteLine($"Is Logged In: {ISLoggedIn}");
//     }
//     public void ChangePassword(string oldPassword, string newPassword)
//     {
//         if (oldPassword == PasswordHash)
//         {
//             PasswordHash = newPassword;
//             Console.WriteLine("Password changed successfully.");
//         }
//         else
//         {
//             Console.WriteLine("Invalid old password.");
//         }
//     }
//     public void GetAccountAgeInDays()
//     {
//         Console.WriteLine($"{FirstName} {LastName}'s account is { (DateTime.Now - CreatedAt).Days } days old.");
//     }
// }


//3
// var author1 = new Author("Jane Austen", 41, "British");
// author1.Introduce();
// author1.CelebrateBirthday();
// author1.AddBook("Pride and Prejudice");
// author1.AddBook("Sense and Sensibility");   
// var book1 = new Author.Book("Pride and Prejudice", "Romance", 432);
// book1.GetInfo(); 
// class Author
// {
//     public string Name;
//     public int Age;
//     public string Nationality;
//     public List<string> Books;
//     public Author(string name, int age, string nationality)
//     {
//         Name = name;
//         Age = age;
//         Nationality = nationality;
//         Books = new List<string>();
//     }
//     public void GetName()
//     {
//         Console.WriteLine($"Author's Name: {Name}");
//     }
//     public void GetAge()    
//     {
//         Console.WriteLine($"Author's Age: {Age}");
//     }
//     public void GetNationality()
//     {
//         Console.WriteLine($"Author's Nationality: {Nationality}");
//     }
//     public void Introduce()
//     {
//         Console.WriteLine($"Hello, I'm {Name}, a {Age}-year-old author from {Nationality}.");  
//     }
//     public void CelebrateBirthday()
//     {
//         Age++;
//         Console.WriteLine($"Happy Birthday, {Name}! You are now {Age} years old.");
//     }
//     public void AddBook(string book)
//     {
//         Books.Add(book);
//     }
//     public void ListBooks()
//     {
//         Console.WriteLine($"Books by {Name}:");
//         foreach (var book in Books)
//         {
//             Console.WriteLine($"- {book}");
//         }
//     }
//     class Book
//     {
//         public string Title;
//         public string Genre;
//         public int Pages;
//         public Book(string title, string genre, int pages)
//         {
//             Title = title;
//             Genre = genre;
//             Pages = pages;
//         }
//         public void GetInfo()
//         {
//             Console.WriteLine($"Book: {Title}, Genre: {Genre}, Pages: {Pages}");
//         }
//     }
// }

//4
// var country1 = new Country("France", "Paris", 67000000, "French");
// country1.GetCapital();
// country1.GetPopulation();
// country1.GetOfficialLanguage();
// class Country
// {
//     public string Name;
//     public string Capital;
//     public int Population;
//     public string officialLanguage;
//     public Country(string name, string capital, int population, string officialLanguage)
//     {
//         Name = name;
//         Capital = capital;
//         Population = population;
//         this.officialLanguage = officialLanguage;
//     }
//     public void SetCapital(string capital)
//     {
//         Capital = capital;
//     }
//     public void GetCapital()
//     {
//         Console.WriteLine($"The capital of {Name} is {Capital}.");  
//     }
//     public void SetPopulation(int population)
//     {
//         Population = population;
//     }
//     public void GetPopulation()
//     {
//         Console.WriteLine($"The population of {Name} is {Population}.");  
//     }
//     public void SetOfficialLanguage(string officialLanguage)
//     {
//         this.officialLanguage = officialLanguage;   
//     }
//     public void GetOfficialLanguage()
//     {
//         Console.WriteLine($"The official language of {Name} is {officialLanguage}.");  
//     }
// }