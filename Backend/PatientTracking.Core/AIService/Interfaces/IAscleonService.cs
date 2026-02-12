namespace PatientTracking.Core
{
    public interface IAscleonService
    {
        Task<AscleonResponseDto> AskToAscleon(AscleonRequestDto request);
    }
}
