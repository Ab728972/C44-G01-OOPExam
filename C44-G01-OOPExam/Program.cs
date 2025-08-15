namespace C44_G01_OOPExam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
        }
        #region Answer Class
        public class Answer
        {
            public int AnswerId { get; set; }
            public string AnswerText { get; set; }

            public Answer(int id, string text)
            {
                AnswerId = id;
                AnswerText = text;
            }

            public override string ToString()
            {
                return $"{AnswerId}. {AnswerText}";
            }
        }
        #endregion
        #region Question Classes
        public abstract class Question
        {
            public string Header { get; set; }
            public string Body { get; set; }
            public int Mark { get; set; }
            public Answer[] AnswerList { get; set; }
            public Answer RightAnswer { get; set; }

            public Question(string header, string body, int mark)
            {
                Header = header;
                Body = body;
                Mark = mark;
            }

            public virtual void DisplayQuestion()
            {
                Console.WriteLine(Header);
                Console.WriteLine(Body);
                foreach (var answer in AnswerList)
                {
                    Console.WriteLine(answer);
                }
            }
        }

        public class TrueFalseQuestion : Question
        {
            public TrueFalseQuestion(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
                : base(header, body, mark)
            {
                AnswerList = answers;
                RightAnswer = rightAnswer;
            }
        }

        public class MCQQuestion : Question
        {
            public MCQQuestion(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
                : base(header, body, mark)
            {
                AnswerList = answers;
                RightAnswer = rightAnswer;
            }
        }
        #endregion
    }
}
