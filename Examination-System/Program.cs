namespace Examination_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
			Subject math = new Subject("Mathematics");
			Student student = new Student("Ali");
			math.EnrolledStudents.Add(student);
			math.EnrolledStudents.Add(new Student("Sara"));

			PracticeExam practiceExam = new PracticeExam(TimeSpan.FromHours(1), math, "practice.txt");
			FinalExam finalExam = new FinalExam(TimeSpan.FromHours(2), math, "final.txt");

			var q1 = new TrueFalseQuestion("3 is bigger than 4?", 5, false);
			var q2 = new ChooseOneQuestion("What is the result of 4 * 4?",5,new List<string> {"10","16","5"}, 1);
			var q3 = new ChooseAllQuestion("What even numbers?", 5, new List<string> { "2", "5", "6" }, new List<int> { 0, 2 });

			practiceExam.Questions.Add(q1);
			practiceExam.Questions.Add(q2);
			practiceExam.Questions.Add(q3);

			finalExam.Questions.Add(q1);
			finalExam.Questions.Add(q2);
			finalExam.Questions.Add(q3);

			Console.WriteLine("Select Exam Type (1: Practice, 2: Final):");
			string choice = Console.ReadLine();

			Exam selectedExam = choice == "1" ? practiceExam : finalExam;

			selectedExam.OnExamStatusChanged += message => Console.WriteLine($"Status: {message}");

			selectedExam.StartExam();
			selectedExam.ShowExam(student);
			selectedExam.FinishExam();
		}
	}
}
