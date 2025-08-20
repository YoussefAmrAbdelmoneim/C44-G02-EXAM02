namespace Examination_system
{
    internal class TrueOrFalse : Question
    {
        public TrueOrFalse(string header, string body, int mark, Answers[] answers, int rightAnswer)
             : base(header, body, mark, answers, rightAnswer)
        {
            if (answers.Length != 2)
                throw new ArgumentException("True/False questions must have exactly 2 answers.");
        }

        protected override Question CreateClone(Answers[] clonedAnswers)
        {
            return new TrueOrFalse(Header??"", Body??"", Mark, clonedAnswers, RightAnswer);
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Header} (True/False)");
            Console.WriteLine(Body);
            Console.WriteLine($"Marks: {Mark}");
            for (int i = 0; i < AnswerList.Length; i++)
            {
                Console.WriteLine(AnswerList[i]);
            }
        }
    }
}
