Feature: Posts API

Scenario: Get post should return 200
    Given API client is initialized
    When I send GET request to "/posts/1"
    Then response status code should be 200