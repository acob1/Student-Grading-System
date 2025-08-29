class Student : Person
{
    public string StudentID { get; set; }

    // Encapsulation: keep grades private
    private List<Grade> grades = new List<Grade>();

    public Student(string id, string name, int age) : base(name, age)
    {
        StudentID = id;
    }

    // Add grade to student
    public void AddGrade(Grade grade)
    {
        grades.Add(grade);
    }

    // Calculate GPA
    public double CalculateGPA()
    {
        if (grades.Count == 0) return 0.0;

        double totalPoints = 0;
        int totalCredits = 0;

        foreach (var g in grades)
        {
            totalPoints += g.GetGradePoint() * g.Course.Credits;
            totalCredits += g.Course.Credits;
        }

        return totalCredits == 0 ? 0 : totalPoints / totalCredits;
    }

    public override void Introduce()
    {
        Console.WriteLine($"Student {Name} (ID: {StudentID}, Age: {Age})");
    }
}
