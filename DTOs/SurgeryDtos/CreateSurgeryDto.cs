namespace MedicalServicePlatform.DTOs.SurgeryDtos
{
    public class CreateSurgeryDto
    {
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int PatientId { get; set; }
    }
}