using System.Globalization;

namespace DesafioInterface.Entities
{
    internal class Installments
    {
        public DateTime InstallmentDueDate { get; set; }
        public double Value { get; set; }
        public Installments(DateTime DueDate, double value)
        {
            InstallmentDueDate = DueDate;
            Value = value;
        }

        public override string ToString()
        {
            return $"{InstallmentDueDate.ToString("dd/MM/yyyy")} - {Value.ToString("F2", CultureInfo.InvariantCulture)}";
        }

    }
}
