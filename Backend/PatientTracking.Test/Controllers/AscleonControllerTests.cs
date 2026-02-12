using PatientTracking.Core;
using PatientTracking.Api.Controllers; 
using Microsoft.AspNetCore.Mvc;
using Moq;


namespace PatientTracking.Test
{
    public class AscleonControllerTests
    {
        private readonly Mock<IAscleonService> _ascleonServiceMock;
         private readonly AscleonController _controller;

        public AscleonControllerTests()
        {
            _ascleonServiceMock = new Mock<IAscleonService>();
            _controller = new AscleonController(_ascleonServiceMock.Object);
        }

        [Fact]
        public async Task Predict_ReturnsSuccessResponse_WhenServiceReturnsResponse()
        {
            // Arrange
            var request = new AscleonRequestDto();
            var expectedResponse = new AscleonResponseDto();

            _ascleonServiceMock.Setup(x => x.AskToAscleon(request)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.AskToAscleon(request);

            // Assert
           var actionResult = Assert.IsType<ActionResult<ApiResponseDto<AscleonResponseDto>>>(result);
           var response = Assert.IsType<ApiResponseDto<AscleonResponseDto>>(actionResult.Value);

            Assert.True(response.Success);
            Assert.Equal(string.Empty, response.Message);
            Assert.Equal(expectedResponse, response.Data);
        }

        [Fact]
        public async Task Predict_ReturnsErrorResponse_WhenExceptionThrown()
        {
            // Arrange
            var request = new AscleonRequestDto();
            var exceptionMessage = "AI service error";

            _ascleonServiceMock.Setup(x => x.AskToAscleon(request)).ThrowsAsync(new Exception(exceptionMessage));

            // Act
           var result = await _controller.AskToAscleon(request);

            // Assert
            var actionResult = Assert.IsType<ActionResult<ApiResponseDto<AscleonResponseDto>>>(result);
            var response = Assert.IsType<ApiResponseDto<AscleonResponseDto>>(actionResult.Value);

            Assert.False(response.Success);
            Assert.Equal(exceptionMessage, response.Message);
        }
    }
}
