namespace Examination_system
{
    internal abstract class Question:ICloneable, IComparable<Question>
    {
        public string? Header { get; set; }
        public string? Body { get; set; }
        public int Mark { get; set; }
        public Answers[] AnswerList { get; set; }
        public int RightAnswer { get; set; }

        protected Question(string header, string body, int mark, Answers[] answers, int rightAnswer)
        {
            Header = header;
            Body = body;
            Mark = mark;
            AnswerList = answers;
            RightAnswer = rightAnswer;
        }

        public object Clone()
        {
            Answers[] clonedAnswers = new Answers[AnswerList.Length];
            for (int i = 0; i < AnswerList.Length; i++)
            {
                clonedAnswers[i] = (Answers)AnswerList[i].Clone();
            }
            return CreateClone(clonedAnswers);
        }

        protected abstract Question CreateClone(Answers[] clonedAnswers);

        public int CompareTo(Question? other)
        {
            return this.Mark.CompareTo(other?.Mark);
        }

        public abstract void DisplayQuestion();

        public override string ToString()
        {
            return $"{Header}\n{Body}\nMarks: {Mark}";
        }
    }
}
