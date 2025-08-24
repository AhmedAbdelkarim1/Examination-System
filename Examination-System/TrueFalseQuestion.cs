using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
	internal class TrueFalseQuestion : Question
	{
		public bool CorrectAnswer { get; set; }

		public TrueFalseQuestion(string body, int marks, bool correctAnswer) : base(body, "[True/False]", marks)
		{
			CorrectAnswer = correctAnswer;
			Answers = new AnswerList();
			Answers.Add(new Answer("True", correctAnswer));
			Answers.Add(new Answer("False", !correctAnswer));
		}

		public override string ToString()
		{
			return $"{base.ToString()}\n1- true\n2- false";
		}

		public override string Display()
		{
			string options = "";
			for (int i = 0; i < Answers!.Count; i++)
			{
				options += $"{i + 1}. {Answers[i].Text}\n";
			}
			return $"{base.ToString()}\n{options}";
		}
	}
}
