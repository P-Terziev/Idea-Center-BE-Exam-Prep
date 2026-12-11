using Idea_Center_BE_Exam_Prep.Data_Transfer_Objects__DTO_;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Text.Json;

namespace Idea_Center_BE_Exam_Prep
{
    public class Tests
    {
        private const string BaseUrl = "http://144.91.123.158:82";
        private const string Email = "pesho@gmail.com";
        private const string Password = "pesho123";

        private static RestClient client = null;
        private static string? lastCreatedIdeaId;

        [OneTimeSetUp]
        public async Task Authenticate()
        {
            var loginClient = new RestClient(BaseUrl);
            var loginRequest = new RestRequest("/api/User/Authentication", Method.Post);
            loginRequest.AddJsonBody(new
            {
                email = Email,
                password = Password
            });
            RestResponse loginResponse = await loginClient.ExecuteAsync(loginRequest);

            Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Authentication failed");
            Assert.That(loginResponse.Content, Is.Not.Null.And.Not.Empty, "Authentication response is null or empty");

            using JsonDocument document = JsonDocument.Parse(loginResponse.Content);
            string token = document.RootElement.GetProperty("accessToken").GetString();

            Assert.That(token, Is.Not.Null.And.Not.Empty, "Access token is null or empty");

            client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            });
        }
        [OneTimeTearDown]
        public void DisposeClient()
        {
            client?.Dispose();
        }

        [Test, Order(1)]
        public async Task CreateIdeaWithRequiredFieldsShouldSucceed()
        {
            var request = new RestRequest("/api/Idea/Create", Method.Post);
            request.AddJsonBody(new IdeaDTO
            {
                Title = "Test Idea",
                Description = "This is a test idea created during testing"
            });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data.Msg, Is.EqualTo("Successfully created!"));
        }
        [Test, Order(2)]
        public async Task GetAllIdeas_ShouldRetunrNonEmptyArray()
        {
            var request = new RestRequest("/api/Idea/All", Method.Get);

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Content, Is.Not.Null.And.Not.Empty, "The list of ideas is null or empty");

            using JsonDocument document = JsonDocument.Parse(response.Content!);
            JsonElement ideas = document.RootElement;

            Assert.That(ideas.ValueKind, Is.EqualTo(JsonValueKind.Array), "The response is not an array");
            Assert.That(ideas.GetArrayLength(), Is.GreaterThan(0), "The list of ideas is empty");

            lastCreatedIdeaId = ideas[ideas.GetArrayLength() - 1].GetProperty("id").GetString();

            Assert.That(lastCreatedIdeaId, Is.Not.Null.And.Not.Empty, "The last created idea ID is null or empty");

        }
        [Test, Order(3)]
        public async Task EditLastCreatedIdea_ShuoldSucceed()
        {
            var request = new RestRequest($"/api/Idea/Edit", Method.Put);
            request.AddQueryParameter("ideaId", lastCreatedIdeaId);
            request.AddJsonBody(new IdeaDTO
            {
                Title = "Updated Test Idea",
                Description = "This is an updated test idea created during testing"
            });
            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data.Msg, Is.EqualTo("Edited successfully"));
        }
        [Test, Order(4)]
        public async Task DeleteEditedIdea_ShouldSucceed()
        {
            var request = new RestRequest($"/api/Idea/Delete", Method.Delete);
            request.AddQueryParameter("ideaId", lastCreatedIdeaId);

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Content, Is.EqualTo("\"The idea is deleted!\""));
        }
        [Test, Order(5)]
        public async Task CreateIdea_WithoutRequiredFields_ShouldFail()
        {
            var request = new RestRequest("/api/Idea/Create", Method.Post);
            request.AddJsonBody(new IdeaDTO
            {
                Title = "",
                Description = ""
            });
            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
        }
        [Test, Order(6)]
        public async Task EditNonExistingIdea_ShouldReturnBadReqyest()
        {
            var request = new RestRequest($"/api/Idea/Edit", Method.Put);
            request.AddQueryParameter("ideaId", "non-existing-id");
            request.AddJsonBody(new IdeaDTO
            {
                Title = "Updated Test Idea",
                Description = "This is an updated test idea created during testing"
            });
            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
            Assert.That(response.Content, Does.Contain("There is no such idea!"));
        }
        [Test, Order(7)]
        public async Task DeleteNonExistingIdea_ShouldReturnBadRequest()
        {
            var request = new RestRequest($"/api/Idea/Delete", Method.Delete);
            request.AddQueryParameter("ideaId", "non-existing-id");

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
            Assert.That(response.Content, Does.Contain("There is no such idea!"));
        }
    }
}
