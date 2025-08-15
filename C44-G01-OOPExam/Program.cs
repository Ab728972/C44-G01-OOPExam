namespace C44_G01_OOPExam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region test
            {
                
                Answer[] tfAnswers = {
                new Answer(1, "True"),
                new Answer(2, "False")
            };

                Answer[] mcqAnswers = {
                new Answer(1, "Option A"),
                new Answer(2, "Option B"),
                new Answer(3, "Option C"),
                new Answer(4, "Option D")
            };

               
                Question[] questions = {
                new TrueFalseQuestion("Q1", "C# is object-oriented?", 5, tfAnswers, tfAnswers[0]),
                new MCQQuestion("Q2", "What is 2+2?", 10, mcqAnswers, mcqAnswers[1])
            };

                
                Subject math = new Subject(101, "Mathematics");
                math.CreateExam("Final", 60, questions);

                
                Console.WriteLine($"Subject: {math.Name}");
                math.Exam.ShowExam();
            }
            #endregion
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
        #region Exam Classes
        public abstract class Exam
        {
            public int Time { get; set; }
            public int NumOfQuestions { get; set; }
            public Question[] Questions { get; set; }

            public Exam(int time, int numOfQuestions)
            {
                Time = time;
                NumOfQuestions = numOfQuestions;
            }

            public abstract void ShowExam();
        }

        public class FinalExam : Exam
        {
            public FinalExam(int time, int numOfQuestions, Question[] questions)
                : base(time, numOfQuestions)
            {
                Questions = questions;
            }

            public override void ShowExam()
            {
                Console.WriteLine("Final Exam Results:");
                foreach (var question in Questions)
                {
                    question.DisplayQuestion();
                    Console.WriteLine($"Mark: {question.Mark}\n");
                }
            }
        }

        public class PracticalExam : Exam
        {
            public PracticalExam(int time, int numOfQuestions, Question[] questions)
                : base(time, numOfQuestions)
            {
                Questions = questions;
            }

            public override void ShowExam()
            {
                Console.WriteLine("Practical Exam Answers:");
                foreach (var question in Questions)
                {
                    question.DisplayQuestion();
                    Console.WriteLine($"Correct Answer: {question.RightAnswer}\n");
                }
            }
        }
        #endregion
        #region Subject Class
        public class Subject
        {
            public int SubjectId { get; set; }
            public string Name { get; set; }
            public Exam Exam { get; set; }

            public Subject(int id, string name)
            {
                SubjectId = id;
                Name = name;
            }

            public void CreateExam(string examType, int time, Question[] questions)
            {
                if (examType == "Final")
                    Exam = new FinalExam(time, questions.Length, questions);
                else
                    Exam = new PracticalExam(time, questions.Length, questions);
            }
        }
        #endregion

    }
}
