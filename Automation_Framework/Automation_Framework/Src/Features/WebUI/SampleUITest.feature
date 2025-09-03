Feature: SampleUITest

A short summary of the feature

@tag1
Scenario: Launch Google Browser
	Given Launching Browser as Google Chrome with URL as "https://www.google.co.in/"
	When Search text as "findMe"
	Then Verify Google Search Result


	@tag1
Scenario: Launch Google Browser for another serach
	Given Launching Browser as Google Chrome with URL as "https://www.google.co.in/"
	When Search text as "chatgpt"
	Then Verify Google Search Result