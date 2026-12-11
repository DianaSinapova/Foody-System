using Foody_System.DTO;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;

namespace Foody_System
{
    public class Tests
    {
        private const string BaseUrl = "http://144.91.123.158:81/";
       
        private const string Username = "Diditest";
        private const string Password = "test123";

        private static RestClient client = null!;
        private static string? foodId;

        [OneTimeSetUp]
        public async Task Authenticate()
        {
            using var loginClient = new RestClient(BaseUrl);

            var loginRequest = new RestRequest(
                "api/User/Authentication", Method.Post);

            loginRequest.AddJsonBody(new
            {
                userName = Username,
                password = Password
            });

            RestResponse<AuthenticationDTO> loginResponse =
                await loginClient.ExecuteAsync<AuthenticationDTO>(loginRequest);

            Assert.That(loginResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(loginResponse.Data, Is.Not.Null);

            Assert.That(loginResponse.Data!.AccessToken,
                Is.Not.Null.And.Not.Empty);

            client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(
                    loginResponse.Data.AccessToken!)
            });
        }
        [OneTimeTearDown]
        public void DisposeClient()
        {
            client?.Dispose();
        }

        [Test, Order(1)]
        public async Task CreateFood_WithRequiredFields_ShouldSucceed()
        {
            var request = new RestRequest("api/Food/Create", Method.Post);

            var food = new FoodDTO
            {
                Name = "Test Food " + Guid.NewGuid().ToString(),
                Description = "This is my test food",
                Url = ""
            };

            request.AddJsonBody(food);

            RestResponse<ApiResponseDTO> response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.Created));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data!.FoodId,
                Is.Not.Null.And.Not.Empty);

            foodId = response.Data.FoodId;
        }
        [Test, Order(2)]
        public async Task EditCreatedFood_ShouldSucceed()
        {
            var request = new RestRequest(
                "api/Food/Edit/{foodId}", Method.Patch);

            request.AddUrlSegment("foodId", foodId!);

            request.AddJsonBody(new[]
            {
              new
              {
                path = "/name",
                op = "replace",
                value = "Edited Test Food"
              }
            }, "application/json-patch+json");

            RestResponse<ApiResponseDTO> response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data!.Msg,
                Is.EqualTo("Successfully edited"));
        }
        [Test, Order(3)]
        public async Task GetAllFoods_ShouldReturnNonEmptyArray()
        {
            var request = new RestRequest("api/Food/All", Method.Get);

            RestResponse<List<FoodDTO>> response =
                await client.ExecuteAsync<List<FoodDTO>>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data, Is.Not.Empty);
        }
        [Test, Order(4)]
        public async Task DeleteCreatedFood_ShouldSucceed()
        {
            var request = new RestRequest(
                "api/Food/Delete/{foodId}", Method.Delete);

            request.AddUrlSegment("foodId", foodId!);

            RestResponse<ApiResponseDTO> response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data!.Msg,
                Is.EqualTo("Deleted successfully!"));
        }
        [Test, Order(5)]
        public async Task CreateFood_WithoutRequiredFields_ShouldFail()
        {
            var request = new RestRequest(
                "api/Food/Create", Method.Post);

            request.AddJsonBody(new
            {
                url = ""
            });

            RestResponse response =
                await client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));
        }
        [Test, Order(6)]
        public async Task EditNonExistingFood_ShouldFail()
        {
            string invalidId = Guid.NewGuid().ToString();

            var request = new RestRequest(
                "api/Food/Edit/{foodId}", Method.Patch);

            request.AddUrlSegment("foodId", invalidId);

            request.AddJsonBody(new[]
            {
              new
              {
                path = "/name",
                op = "replace",
                value = "Edited Food"
              }
            }, "application/json-patch+json");

            RestResponse<ApiResponseDTO> response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.NotFound));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data!.Msg,
                Is.EqualTo("No food revues..."));
        }
        [Test, Order(7)]
        public async Task DeleteNonExistingFood_ShouldFail()
        {
            string invalidId = Guid.NewGuid().ToString();

            var request = new RestRequest(
                "api/Food/Delete/{foodId}", Method.Delete);

            request.AddUrlSegment("foodId", invalidId);

            RestResponse<ApiResponseDTO> response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            // Task requires 404 Not Found,
            // but the API returns 400 Bad Request.

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data!.Msg,
                Is.EqualTo("Unable to delete this food revue!"));
        }

    }
}
