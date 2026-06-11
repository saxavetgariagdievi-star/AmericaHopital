namespace MedicalServicePlatform.DTOs.TreatmenDtos
{
    public class CreateTreatment
    {
        public string Description { get; set; } = string.Empty;
        public int DiagnosisId { get; set; }
    }
}