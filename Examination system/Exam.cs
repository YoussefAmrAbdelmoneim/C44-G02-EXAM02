namespace Examination_system
{
    internal abstract class Exam:ICloneable
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[] Questions { get; set; }

        protected Exam(int time, int numberOfQuestions, Question[] questions)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Questions = questions;
        }

        public abstract void ShowExam();
        public abstract void DisplayResults(int[] studentAnswers, TimeSpan timeTaken);

        public object Clone()
        {
            Question[] clonedQuestions = new Question[Questions.Length];
            for (int i = 0; i < Questions.Length; i++)
            {
                clonedQuestions[i] = (Question)Questions[i].Clone();
            }
            return CreateClone(clonedQuestions);
        }

        protected abstract Exam CreateClone(Question[] clonedQuestions);

        public override string ToString()
        {
            return $"Exam Time: {Time} minutes\nNumber of Questions: {NumberOfQuestions}";
        }
    }
}
