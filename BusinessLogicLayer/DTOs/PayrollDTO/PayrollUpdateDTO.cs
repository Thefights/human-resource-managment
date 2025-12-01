namespace BusinessLogicLayer.DTOs.PayrollDTO

{
    public class PayrollUpdateDTO
    {
        public int Id { get; set; }
        public string RefNumber { get; set; }
        public double SalaryPerHour { get; set; }
        public int PayRollStatus { get; set; }

        public List<AllowanceDTO> Allowances { get; set; }
        public List<DeductionDTO> Deductions { get; set; }
    }
}