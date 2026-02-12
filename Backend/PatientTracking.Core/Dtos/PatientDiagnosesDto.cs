namespace PatientTracking.Core
{
    public record PatientDiagnosesDto : PatientDto
    {
       public ICollection<DiagnosisDto> Diagnoses { get; set; } = new List<DiagnosisDto>();
    }
}
