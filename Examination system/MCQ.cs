namespace Examination_system
{
    internal class MCQ : Question
    {
        public MCQ(string header, string body, int mark, Answers[] answers, int rightAnswer)
               : base(header, body, mark, answers, rightAnswer) { }

        protected override Question CreateClone(Answers[] clonedAnswers)
        {
            return new MCQ(Header??"", Body??"", Mark, clonedAnswers, RightAnswer);
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Header} (MCQ - Choose One)");
            Console.WriteLine(Body);
            Console.WriteLine($"Marks: {Mark}");
            for (int i = 0; i < AnswerList.Length; i++)
            {
                Console.WriteLine(AnswerList[i]);
            }
        }
    }
}
