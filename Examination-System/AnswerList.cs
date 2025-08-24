using System.Collections.Generic;

namespace Examination_System
{
	internal class AnswerList : List<Answer>
	{
		public AnswerList()
		{
		}

		public new void Add(Answer answer)
		{
			base.Add(answer);
		}

		public Answer GetCorrectAnswer()
		{
			for (int i = 0; i < Count; i++)
			{
				if (this[i].IsCorrect)
				{
					return this[i];
				}
			}
			return null;
		}

		public List<Answer> GetAllCorrectAnswers()
		{
			List<Answer> correctAnswers = new List<Answer>();
			for (int i = 0; i < Count; i++)
			{
				if (this[i].IsCorrect)
				{
					correctAnswers.Add(this[i]);
				}
			}
			return correctAnswers;
		}
	}
}