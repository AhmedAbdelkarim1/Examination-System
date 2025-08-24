using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace Examination_System
{
	internal class ChooseAllQuestion : Question
	{
		public List<string> Options { get; set; }
		public List<int> CorrectAnswerIndices { get; set; }

		public ChooseAllQuestion(string body, int marks, List<string> options, List<int> correctAnswerIndices)
			: base(body, "[Choose All]", marks)
		{
			Options = options;
			CorrectAnswerIndices = correctAnswerIndices;
			Answers = new AnswerList();
			for (int i = 0; i < options.Count; i++)
			{
				Answers.Add(new Answer(options[i], correctAnswerIndices.Contains(i)));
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
