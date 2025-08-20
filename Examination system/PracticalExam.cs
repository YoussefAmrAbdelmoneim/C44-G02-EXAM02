namespace Examination_system
{
    internal class PracticalExam : Exam
    {
        public PracticalExam(int time, int numberOfQuestions, Question[] questions)
              : base(time, numberOfQuestions, questions) { }

        protected override Exam CreateClone(Question[] clonedQuestions)
        {
            return new PracticalExam(Time, NumberOfQuestions, clonedQuestions);
        }

        public override void ShowExam()
        {
            Console.WriteLine("Practical Exam");
            Console.WriteLine($"Time: {Time} minutes");
            Console.WriteLine($"Number of Questions: {NumberOfQuestions}");
            Console.WriteLine("----------------------------");
        }

        public override void DisplayResults(int[] studentAnswers, TimeSpan timeTaken)
        {
            Console.Clear();
            Console.WriteLine("Practical Exam Results");
            Console.WriteLine("---------------------");

            int totalMarks = 0;
            int earnedMarks = 0;

            for (int i = 0; i < Questions.Length; i++)
            {
                totalMarks += Questions[i].Mark;

                Console.WriteLine($"Question {i + 1}:");
                Questions[i].DisplayQuestion();
                Console.WriteLine($"Your Answer: {studentAnswers[i]}");

                if (studentAnswers[i] == Questions[i].RightAnswer)
                {
                    earnedMarks += Questions[i].Mark;
                    Console.WriteLine("Result: Correct!");
                }
                else
                {
                    Console.WriteLine("Result: Incorrect!");
                }
                Console.WriteLine($"Correct Answer: {Questions[i].RightAnswer}");
                Console.WriteLine();
            }

            double percentage = (double)earnedMarks / totalMarks * 100;
            Console.WriteLine($"Total Marks: {earnedMarks} out of {totalMarks}");
            Console.WriteLine($"Percentage: {percentage:F2}%");
            Console.WriteLine($"Time Taken: {timeTaken.TotalMinutes:F2} minutes out of {Time} minutes");
            Console.WriteLine("Thank You");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
