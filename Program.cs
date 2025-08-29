class Program
{
    static void Main(string[] args)
    {
        // Create courses
        Course math = new Course("Mathematics", 3);
        Course cs = new Course("Computer Science", 4);
        Course eng = new Course("English", 2);

        // Create student
        Student s1 = new Student("S001", "Francis Addo", 20);
        Student s2 = new Student("S002", "Anges Addo", 21);
        s1.Introduce();
        s2.Introduce();

        // Assign grades
        s1.AddGrade(new Grade(math, 'A')); // Math A (3 credits)
        s1.AddGrade(new Grade(cs, 'B'));   // CS B (4 credits)
        s1.AddGrade(new Grade(eng, 'A'));  // English A (2 credits)

        // Assign grades
        s2.AddGrade(new Grade(math, 'A')); // Math A (3 credits)
        s2.AddGrade(new Grade(cs, 'A'));   // CS B (4 credits)
        s2.AddGrade(new Grade(eng, 'A'));  // English A (2 credits)

        // Calculate GPA
        Console.WriteLine($"GPA of {s1.Name}: {s1.CalculateGPA():F2}");
        // Calculate GPA
        Console.WriteLine($"GPA of {s2.Name}: {s2.CalculateGPA():F2}");
    }
}
