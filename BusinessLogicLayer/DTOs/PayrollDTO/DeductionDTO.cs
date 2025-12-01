namespace BusinessLogicLayer.DTOs.PayrollDTO
{
    public class DeductionDTO
    {
        public int DeductionType { get; set; }

        public double DeductionAmount { get; set; }

        public bool IsChecked { get; set; }
    }
}
