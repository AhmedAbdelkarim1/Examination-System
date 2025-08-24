using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
	internal abstract class Question
	{
		protected Question(string body, string header, int marks)
		{
			Body = body;
			Header = header;
			Marks = marks;
		}

		public string Body { get; set; } = null!;
		public string Header { get; set; } = null!;
		public int Marks { get; set; }

		public AnswerList? Answers { get; set; }
		public abstract string Display();

		public new virtual string ToString()
		{
			return $"{Header} {Marks} marks\n{Body}\n";
		}


	}
}
