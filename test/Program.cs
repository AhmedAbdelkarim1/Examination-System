using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public enum ExamMode { Starting, Queued, Finished }

// Subject class
public class Subject
{
	public string Name { get; set; }
	public List<Student> EnrolledStudents { get; set; }

	public Subject(string name)
	{
		Name = name;
		EnrolledStudents = new List<Student>();
	}
}

// Student class with answer tracking
public class Student
{
	public string Name { get; set; }
	public Dictionary<Question, List<int>> Answers { get; set; } // Stores selected answer indices

	public Student(string name)
	{
		Name = name;
		Answers = new Dictionary<Question, List<int>>();
	}
}

// Base Question class
public abstract class Question : ICloneable, IComparable<Question>
{
	public string Header { get; set; }
	public string Body { get; set; }
	public int Marks { get; set; }
	public AnswerList Answers { get; set; }

	protected Question(string header, string body, int marks)
	{
		Header = header;
		Body = body;
		Marks = marks;
		Answers = new AnswerList();
	}

	public object Clone() => MemberwiseClone();

	public int CompareTo(Question other)
	{
		if (other == null) return 1;
		return Marks.CompareTo(other.Marks);
	}

	public override string ToString() => $"{Header}: {Body} ({Marks} marks)";

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType()) return false;
		Question other = (Question)obj;
		return Header == other.Header && Body == other.Body && Marks == other.Marks;
	}

	public override int GetHashCode() => HashCode.Combine(Header, Body, Marks);

	public abstract string GetQuestionRepresentation();
}

// Derived Question Types
public class TrueFalseQuestion : Question
{
	public bool CorrectAnswer { get; set; }

	public TrueFalseQuestion(string header, string body, int marks, bool correctAnswer)
		: base(header, body, marks)
	{
		CorrectAnswer = correctAnswer;
		Answers.Add(new Answer("True", correctAnswer));
		Answers.Add(new Answer("False", !correctAnswer));
	}

	public override string GetQuestionRepresentation()
		=> $"{base.ToString()}\nA) True\nB) False";
}

public class ChooseOneQuestion : Question
{
	public int CorrectAnswerIndex { get; set; }

	public ChooseOneQuestion(string header, string body, int marks, List<string> options, int correctAnswerIndex)
		: base(header, body, marks)
	{
		CorrectAnswerIndex = correctAnswerIndex;
		for (int i = 0; i < options.Count; i++)
		{
			Answers.Add(new Answer(options[i], i == correctAnswerIndex));
		}
	}

	public override string GetQuestionRepresentation()
	{
		string options = string.Join("\n", Answers.Select((a, i) => $"{(char)('A' + i)}) {a.Text}"));
		return $"{base.ToString()}\n{options}";
	}
}

public class ChooseAllQuestion : Question
{
	public List<int> CorrectAnswerIndices { get; set; }

	public ChooseAllQuestion(string header, string body, int marks, List<string> options, List<int> correctAnswerIndices)
		: base(header, body, marks)
	{
		CorrectAnswerIndices = correctAnswerIndices;
		for (int i = 0; i < options.Count; i++)
		{
			Answers.Add(new Answer(options[i], correctAnswerIndices.Contains(i)));
		}
	}

	public override string GetQuestionRepresentation()
	{
		string options = string.Join("\n", Answers.Select((a, i) => $"{(char)('A' + i)}) {a.Text}"));
		return $"{base.ToString()}\n{options}\n(Select all that apply)";
	}
}

// Answer class
public class Answer
{
	public string Text { get; set; }
	public bool IsCorrect { get; set; }

	public Answer(string text, bool isCorrect)
	{
		Text = text;
		IsCorrect = isCorrect;
	}

	public override string ToString() => Text;
}

// AnswerList class
public class AnswerList : List<Answer>
{
	public AnswerList() : base() { }
}

// QuestionList class with logging
public class QuestionList : List<Question>
{
	private readonly string _logFilePath;

	public QuestionList(string logFilePath) : base()
	{
		_logFilePath = logFilePath;
	}

	public new void Add(Question question)
	{
		base.Add(question);
		LogQuestion(question);
	}

	private void LogQuestion(Question question)
	{
		try
		{
			using (StreamWriter writer = new StreamWriter(_logFilePath, true))
			{
				writer.WriteLine($"{DateTime.Now}: {question}");
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Error logging question: {ex.Message}");
		}
	}
}

// Base Exam class
public abstract class Exam
{
	public TimeSpan Duration { get; set; }
	public int NumberOfQuestions => Questions.Count;
	public QuestionList Questions { get; set; }
	public Dictionary<Question, AnswerList> QuestionAnswers { get; set; }
	public Subject Subject { get; set; }
	public ExamMode Mode { get; set; }
	public delegate void ExamStatusHandler(string message);
	public event ExamStatusHandler OnExamStatusChanged;

	protected Exam(TimeSpan duration, Subject subject, string logFilePath)
	{
		Duration = duration;
		Subject = subject;
		Questions = new QuestionList(logFilePath);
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

// Practice Exam
public class PracticeExam : Exam
{
	public PracticeExam(TimeSpan duration, Subject subject, string logFilePath)
		: base(duration, subject, logFilePath) { }

	public override void ShowExam(Student student)
	{
		Console.WriteLine($"Practice Exam for {Subject.Name}");
		foreach (var question in Questions)
		{
			Console.WriteLine(question.GetQuestionRepresentation());
			var studentAnswers = CollectStudentAnswers(question);
			student.Answers[question] = studentAnswers;

			Console.WriteLine("Correct Answer(s):");
			var correctAnswers = question.Answers.Where(a => a.IsCorrect)
				.Select((a, i) => $"{(char)('A' + i)}) {a.Text}");
			Console.WriteLine(string.Join(", ", correctAnswers));
			Console.WriteLine($"Your Answer(s): {string.Join(", ", studentAnswers.Select(i => $"{(char)('A' + i)}) {question.Answers[i].Text}"))}");
			Console.WriteLine();
		}

		int score = CalculateScore(student);
		Console.WriteLine($"Your Score: {score}/{Questions.Sum(q => q.Marks)}");
	}

	private List<int> CollectStudentAnswers(Question question)
	{
		List<int> answers = new List<int>();
		Console.WriteLine("Enter your answer(s) (e.g., A or A,B,C for multiple):");
		string input = Console.ReadLine()?.ToUpper();

		if (string.IsNullOrEmpty(input))
			return answers;

		foreach (var c in input.Split(','))
		{
			if (c.Length == 1 && c[0] >= 'A' && c[0] < 'A' + question.Answers.Count)
			{
				answers.Add(c[0] - 'A');
			}
		}

		return answers;
	}
}

// Final Exam
public class FinalExam : Exam
{
	public FinalExam(TimeSpan duration, Subject subject, string logFilePath)
		: base(duration, subject, logFilePath) { }

	public override void ShowExam(Student student)
	{
		Console.WriteLine($"Final Exam for {Subject.Name}");
		foreach (var question in Questions)
		{
			Console.WriteLine(question.GetQuestionRepresentation());
			var studentAnswers = CollectStudentAnswers(question);
			student.Answers[question] = studentAnswers;
			Console.WriteLine();
		}

		int score = CalculateScore(student);
		Console.WriteLine($"Your Score: {score}/{Questions.Sum(q => q.Marks)}");
	}

	private List<int> CollectStudentAnswers(Question question)
	{
		List<int> answers = new List<int>();
		Console.WriteLine("Enter your answer(s) (e.g., A or A,B,C for multiple):");
		string input = Console.ReadLine()?.ToUpper();

		if (string.IsNullOrEmpty(input))
			return answers;

		foreach (var c in input.Split(','))
		{
			if (c.Length == 1 && c[0] >= 'A' && c[0] < 'A' + question.Answers.Count)
			{
				answers.Add(c[0] - 'A');
			}
		}

		return answers;
	}
}

// Main Program
public class Program
{
	public static void Main()
	{
		// Create subject and students
		Subject math = new Subject("Mathematics");
		Student student = new Student("Ali");
		math.EnrolledStudents.Add(student);
		math.EnrolledStudents.Add(new Student("Sara"));

		// Create exams
		PracticeExam practiceExam = new PracticeExam(TimeSpan.FromHours(1), math, "practice_log.txt");
		FinalExam finalExam = new FinalExam(TimeSpan.FromHours(2), math, "final_log.txt");

		// Add questions to practice exam
		practiceExam.Questions.Add(new TrueFalseQuestion("Q1", "Is 2 + 2 = 4?", 5, true));
		practiceExam.Questions.Add(new ChooseOneQuestion("Q2", "What is 3 × 3?", 5,
			new List<string> { "6", "9", "12" }, 1));
		practiceExam.Questions.Add(new ChooseAllQuestion("Q3", "Which are even numbers?", 10,
			new List<string> { "1", "2", "3", "4" }, new List<int> { 1, 3 }));

		// Add questions to final exam
		finalExam.Questions.Add(new TrueFalseQuestion("Q1", "Is 5 a prime number?", 5, true));
		finalExam.Questions.Add(new ChooseOneQuestion("Q2", "What is 4 × 4?", 5,
			new List<string> { "12", "16", "20" }, 1));

		// Populate question-answer dictionaries
		foreach (var q in practiceExam.Questions)
			practiceExam.QuestionAnswers[q] = q.Answers;
		foreach (var q in finalExam.Questions)
			finalExam.QuestionAnswers[q] = q.Answers;

		// User interaction
		Console.WriteLine("Select Exam Type (1: Practice, 2: Final):");
		string choice = Console.ReadLine();

		Exam selectedExam = choice == "1" ? practiceExam : finalExam;

		// Subscribe to exam status changes
		selectedExam.OnExamStatusChanged += message => Console.WriteLine($"Status: {message}");

		// Run exam for the student
		selectedExam.StartExam();
		selectedExam.ShowExam(student);
		selectedExam.FinishExam();
	}
}