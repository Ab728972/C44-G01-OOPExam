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
    }
}
