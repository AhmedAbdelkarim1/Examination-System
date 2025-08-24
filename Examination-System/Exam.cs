using System;
using System.Collections.Generic;
using System.Linq;
using Examination_System;

namespace Examination_System
{
	public delegate void ExamStatusHandler(string message);

	public enum ExamMode { Starting, Queued, Finished }

	internal abstract class Exam
	{
		public TimeSpan Duration { get; set; }
		public int NumberOfQuestions => Questions.Count;
		public QuestionList Questions { get; set; }
		public Dictionary<Question, AnswerList> QuestionAnswers { get; set; }
		public Subject Subject { get; set; }
		public ExamMode Mode { get; set; }


		public event ExamStatusHandler OnExamStatusChanged;

		protected Exam(TimeSpan duration, Subject subject, string filePath)
		{
			Duration = duration;
			Subject = subject;
			Questions = new QuestionList(filePath);
			QuestionAnswers = new Dictionary<Question, AnswerList>();
			Mode = ExamMode.Queued;
		}

		public void StartExam()
		{
			Mode = ExamMode.Starting;
			OnExamStatusChanged?.Invoke($"Exam for {Subject.Name} is starting!");
			NotifyStudents();
		}

		private void NotifyStudents()
		{
			foreach (var student in Subject.EnrolledStudents)
			{
				Console.WriteLine($"Notifying {student.Name}: Exam is starting!");
			}
		}

		public abstract void ShowExam(Student student);

		public int CalculateScore(Student student)
		{
			int score = 0;
			foreach (var question in Questions)
			{
				if (student.Answers.ContainsKey(question))
				{
					var studentAnswers = student.Answers[question];
					bool isCorrect = false;

					if (question is TrueFalseQuestion tf)
					{
						isCorrect = studentAnswers.Count == 1 &&
								   studentAnswers[0] == (tf.CorrectAnswer ? 0 : 1);
					}
					else if (question is ChooseOneQuestion co)
					{
						isCorrect = studentAnswers.Count == 1 &&
								   studentAnswers[0] == co.CorrectAnswerIndex;
					}
					else if (question is ChooseAllQuestion ca)
					{
						isCorrect = studentAnswers.OrderBy(x => x).SequenceEqual(ca.CorrectAnswerIndices.OrderBy(x => x));
					}

					if (isCorrect)
						score += question.Marks;
				}
			}
			return score;
		}

		public void FinishExam()
		{
			Mode = ExamMode.Finished;
			OnExamStatusChanged?.Invoke($"Exam for {Subject.Name} is finished!");
		}
	}
}