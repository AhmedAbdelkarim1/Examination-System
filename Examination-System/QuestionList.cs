using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
	internal class QuestionList : List<Question>
	{
		 string path { get; set; }

		public QuestionList(string fileName)
		{
			path = fileName + ".txt";
		}

		public new void Add(Question q)
		{
			using (TextWriter writer = new StreamWriter(path, append:true))
			{
				writer.WriteLine(q.ToString());
				writer.WriteLine("----------");
			}

			base.Add(q);
		}

		public string ReadFromFile()
		{
			using (TextReader reader = new StreamReader(path))
			{
				return reader.ReadToEnd();
			}
		}
	}
}
