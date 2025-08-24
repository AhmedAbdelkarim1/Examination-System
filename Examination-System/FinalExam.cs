using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
	internal class FinalExam : Exam
	{
		public FinalExam(TimeSpan duration, Subject subject, string filePath): base(duration, subject, filePath) { }

		public override void ShowExam(Student student)
		{
			Console.WriteLine($"Final Exam for  {Subject.Name}");
			int totalMarks = 0;

			foreach (var question in Questions)
			{
				totalMarks += question.Marks;
				Console.WriteLine(question.ToString());
				List<int> studentAnswers = CollectStudentAnswers(question);
				student.Answers[question] = studentAnswers;
				Console.WriteLine();
			}

			int score = CalculateScore(student);
			Console.WriteLine($"Your degree: {score}/{totalMarks}");
		}

		private List<int> CollectStudentAnswers(Question question)
		{
			List<int> answers = new List<int>();
			Console.WriteLine("Enter your answers sperated  by comma");
			string input = Console.ReadLine();

			if (string.IsNullOrEmpty(input))
				return answers;

			foreach (string num in input.Split(','))
			{
				if (int.TryParse(num, out int answerIndex) &&
					answerIndex >= 1 && answerIndex <= question.Answers.Count)
				{
					answers.Add(answerIndex - 1);
				}
			}

			return answers;
		}
	}
}
