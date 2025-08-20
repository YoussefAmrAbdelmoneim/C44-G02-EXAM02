namespace Examination_system
{
    internal class Answers: ICloneable, IComparable<Answers>
    {
        public int AnswerId { get; set; }
        public string? AnswerText { get; set; }

        public Answers(int id, string text)
        {
            AnswerId = id;
            AnswerText = text;
        }

        public object Clone()
        {
            return new Answers(this.AnswerId, this.AnswerText??"");
        }

        public int CompareTo(Answers? other)
        {
            return this.AnswerId.CompareTo(other?.AnswerId);
        }

        public override string ToString()
        {
            return $"{AnswerId}. {AnswerText}";
        }
    }
}
