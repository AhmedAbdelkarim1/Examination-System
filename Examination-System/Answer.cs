using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
	internal class Answer
	{
		public Answer(string text, bool isCorrect)
		{
			Text = text;
			IsCorrect = isCorrect;
		}

		public string Text { get; set; } = null!;
		public bool IsCorrect { get; set; }
		//public int Index { get; set; }


		public override string ToString()
		{
			return $"Your Answer: {Text}, Correct: {IsCorrect}";
		}
	}
}
