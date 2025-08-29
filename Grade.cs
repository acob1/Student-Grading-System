class Grade
{
    public Course Course { get; set; }
    public char LetterGrade { get; set; }

    public Grade(Course course, char letterGrade)
    {
        Course = course;
        LetterGrade = letterGrade;
    }

    // Convert Letter Grade → Grade Points
    public double GetGradePoint()
    {
        switch (LetterGrade)
        {
            case 'A': return 4.0;
            case 'B': return 3.0;
            case 'C': return 2.0;
            case 'D': return 1.0;
            case 'F': return 0.0;
            default: return 0.0;
        }
    }
}
