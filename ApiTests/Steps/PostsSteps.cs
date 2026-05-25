using NUnit.Framework;
using Reqnroll;
using RestSharp;

namespace ApiTesting.Steps
{
    [Binding]
    public class PostsSteps
    {
        private RestClient client;
        private RestResponse response;

        [Given("API client is initialized")]
        public void GivenApiClientIsInitialized()
        {
            client = new RestClient("https://jsonplaceholder.typicode.com");
        }

        [When(@"I send GET request to ""(.*)""")]
        public void WhenISendGetRequest(string endpoint)
        {
            var request = new RestRequest(endpoint);

            response = client.Execute(request);
        }

        [Then(@"response status code should be (.*)")]
        public void ThenResponseStatusCodeShouldBe(int statusCode)
        {
            Assert.That((int)response.StatusCode, Is.EqualTo(statusCode));
        }
    }
}