using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace Examination_System
{
	internal class ChooseOneQuestion : Question
	{
		public List<string> Options { get; set; }
		public int CorrectAnswerIndex { get; set; }

		public ChooseOneQuestion(string body, int marks, List<string> options, int correctAnswerIndex)
			: base(body, "[Choose One]", marks)
		{
			Options = options;
			Answers = new AnswerList();
			CorrectAnswerIndex = correctAnswerIndex;
			for (int i = 0; i < options.Count; i++)
			{
				Answers.Add(new Answer(options[i], i == correctAnswerIndex));
			}
		}

		public override string ToString()
		{
			return Display();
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
