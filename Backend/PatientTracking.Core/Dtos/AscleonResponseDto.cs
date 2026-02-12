namespace PatientTracking.Core
{
    public record AscleonResponseDto
    {
        public string Diagnosis { get; set; } = string.Empty;
        public double Confidence { get; set; }
        public string RiskLevel { get; set; } = string.Empty;
        public string AscleonRemarks { get; set; } = string.Empty;
    }
}
