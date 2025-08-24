using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
	internal class Subject
	{
		public string Name { get; set; }
		public List<Student> EnrolledStudents { get; set; }

		public Subject(string name)
		{
			Name = name;
			EnrolledStudents = new List<Student>();
		}
	}
}
