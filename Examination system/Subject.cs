namespace Examination_system
{
    internal class Subject:ICloneable
    {
        public int SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public Exam? Exam { get; set; }

        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;
        }

        public void CreateExam()
        {
            Console.Clear();
            Console.WriteLine($"Creating Exam for Subject: {SubjectName}");
            Console.WriteLine("Choose Exam Type:");
            Console.WriteLine("1. Final Exam");
            Console.WriteLine("2. Practical Exam");

            int examType;
            while (!int.TryParse(Console.ReadLine(), out examType) || (examType != 1 && examType != 2))
            {
                Console.WriteLine("Invalid input. Please enter 1 for Final Exam or 2 for Practical Exam:");
            }

            Console.WriteLine("Enter exam time (in minutes):");
            int time;
            while (!int.TryParse(Console.ReadLine(), out time) || time <= 0)
            {
                Console.WriteLine("Invalid input. Please enter a positive number for exam time:");
            }

            Console.WriteLine("Enter number of questions:");
            int numQuestions;
            while (!int.TryParse(Console.ReadLine(), out numQuestions) || numQuestions <= 0)
            {
                Console.WriteLine("Invalid input. Please enter a positive number for number of questions:");
            }

            Question[] questions = new Question[numQuestions];

            for (int i = 0; i < numQuestions; i++)
            {
                Console.Clear();
                Console.WriteLine($"Creating Question {i + 1} of {numQuestions}");

                Console.WriteLine("Enter question header:");
                string? header = Console.ReadLine();

                Console.WriteLine("Enter question body:");
                string? body = Console.ReadLine();

                Console.WriteLine("Enter question mark:");
                int mark;
                while (!int.TryParse(Console.ReadLine(), out mark) || mark <= 0)
                {
                    Console.WriteLine("Invalid input. Please enter a positive number for question mark:");
                }

                if (examType == 1)
                {
                    Console.WriteLine("Choose question type for Final Exam:");
                    Console.WriteLine("1. True/False");
                    Console.WriteLine("2. MCQ (One Answer)");

                    int questionType;
                    while (!int.TryParse(Console.ReadLine(), out questionType) || (questionType != 1 && questionType != 2))
                    {
                        Console.WriteLine("Invalid input. Please enter 1 for True/False or 2 for MCQ:");
                    }

                    if (questionType == 1)
                    {
                        Answers[] answers = new Answers[2];
                        answers[0] = new Answers(1, "True");
                        answers[1] = new Answers(2, "False");

                        Console.WriteLine("Enter the right answer (1 for True, 2 for False):");
                        int rightAnswer;
                        while (!int.TryParse(Console.ReadLine(), out rightAnswer) || (rightAnswer != 1 && rightAnswer != 2))
                        {
                            Console.WriteLine("Invalid input. Please enter 1 for True or 2 for False:");
                        }

                        questions[i] = new TrueOrFalse(header ?? "", body ?? "", mark, answers, rightAnswer);
                    }
                    else
                    {
                        Console.WriteLine("Enter number of answers (2-5):");
                        int numAnswers;
                        while (!int.TryParse(Console.ReadLine(), out numAnswers) || numAnswers < 2 || numAnswers > 5)
                        {
                            Console.WriteLine("Invalid input. Please enter a number between 2 and 5:");
                        }

                        Answers[] answers = new Answers[numAnswers];
                        for (int j = 0; j < numAnswers; j++)
                        {
                            Console.WriteLine($"Enter answer text for option {j + 1}:");
                            string? answerText = Console.ReadLine();
                            answers[j] = new Answers(j + 1, answerText??"");
                        }

                        Console.WriteLine("Enter the ID of the right answer:");
                        int rightAnswer;
                        while (!int.TryParse(Console.ReadLine(), out rightAnswer) || rightAnswer < 1 || rightAnswer > numAnswers)
                        {
                            Console.WriteLine($"Invalid input. Please enter a number between 1 and {numAnswers}:");
                        }

                        questions[i] = new MCQ(header ?? "", body ?? "" , mark, answers, rightAnswer);
                    }
                }
                else
                {
                    Console.WriteLine("Enter number of answers (2-5):");
                    int numAnswers;
                    while (!int.TryParse(Console.ReadLine(), out numAnswers) || numAnswers < 2 || numAnswers > 5)
                    {
                        Console.WriteLine("Invalid input. Please enter a number between 2 and 5:");
                    }

                    Answers[] answers = new Answers[numAnswers];
                    for (int j = 0; j < numAnswers; j++)
                    {
                        Console.WriteLine($"Enter answer text for option {j + 1}:");
                        string? answerText = Console.ReadLine();
                        answers[j] = new Answers(j + 1, answerText ??"");
                    }

                    Console.WriteLine("Enter the ID of the right answer:");
                    int rightAnswer;
                    while (!int.TryParse(Console.ReadLine(), out rightAnswer) || rightAnswer < 1 || rightAnswer > numAnswers)
                    {
                        Console.WriteLine($"Invalid input. Please enter a number between 1 and {numAnswers}:");
                    }

                    questions[i] = new MCQ(header ?? "", body ?? "", mark, answers, rightAnswer);
                }
            }

            if (examType == 1)
                Exam = new FinalExam(time, numQuestions,questions);
            else
                Exam = new PracticalExam(time, numQuestions, questions);

            Console.Clear();
            Console.WriteLine("Exam created successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        public object Clone()
        {
            Subject cloned = new Subject(SubjectId, SubjectName??"");
            if (Exam != null)
            {
                cloned.Exam = (Exam)Exam.Clone();
            }
            return cloned;
        }

        public override string ToString()
        {
            return $"Subject ID: {SubjectId}\nSubject Name: {SubjectName}\nHas Exam: {(Exam != null ? "Yes" : "No")}";
        }
    }
}
