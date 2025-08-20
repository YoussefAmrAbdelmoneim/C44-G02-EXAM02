using System.Diagnostics;

namespace Examination_system
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Examination System");
            Console.WriteLine("--------------------------------");

            Console.Write("Enter Subject ID: ");
            int subjectId;
            while (!int.TryParse(Console.ReadLine(), out subjectId))
            {
                Console.Write("Invalid input. Please enter a number for Subject ID: ");
            }

            Console.Write("Enter Subject Name: ");
            string? subjectName = Console.ReadLine();

            Subject subject = new Subject(subjectId, subjectName ?? "");

            Console.Clear();
            Console.WriteLine(subject);
            Console.WriteLine("\nPress any key to create an exam for this subject...");
            Console.ReadKey();

            subject.CreateExam();

            Console.Clear();
            Console.WriteLine("Do you want to start the exam now? (Y/N)");
            string? startExam = Console.ReadLine()?.ToUpper();

            if (startExam == "Y")
            {
                Exam? exam = subject.Exam;
                exam?.ShowExam();

                Console.WriteLine("Press any key to begin the exam...");
                Console.ReadKey();

                Console.Clear();

                int[] studentAnswers = new int[exam?.NumberOfQuestions??0];
                Stopwatch stopwatch = Stopwatch.StartNew();

                for (int i = 0; i < exam?.Questions.Length; i++)
                {
                    Console.Clear();
                    Console.WriteLine($"Question {i + 1} of {exam.Questions.Length}");
                    Console.WriteLine($"Time Elapsed: {stopwatch.Elapsed.TotalMinutes:F2} minutes");
                    Console.WriteLine("----------------------------");

                    exam.Questions[i].DisplayQuestion();
                    Console.WriteLine("\nEnter your answer (enter the answer ID):");

                    int answer;
                    while (!int.TryParse(Console.ReadLine(), out answer))
                    {
                        Console.WriteLine("Invalid input. Please enter a number for your answer:");
                    }

                    studentAnswers[i] = answer;
                }

                stopwatch.Stop();
                exam?.DisplayResults(studentAnswers, stopwatch.Elapsed);
            }
            else
            {
                Console.WriteLine("Exam not started. Press any key to exit...");
                Console.ReadKey();
            }
        }
    }
}