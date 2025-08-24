using System.Collections.Generic;
using Examination_System;

namespace Examination_System
{
	internal class Student
	{
		public string Name { get; set; }
		public Dictionary<Question, List<int>> Answers { get; set; }

		public Student(string name)
		{
			Name = name;
			Answers = new Dictionary<Question, List<int>>();
		}
	}
}