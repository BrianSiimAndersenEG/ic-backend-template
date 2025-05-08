# Configuring NuGet for private repository

The NuGet configuration is a cascading configuration meaning that it can be set on multiple levels. We store the repository credentials in the global configuration and only keep location information in the local NuGet configuration. That way we can check in the local configuration without stored credentials.

## Add private repository to global configuration

Add information about the private NuGet repository to the global list of NuGet repositories by executing the following command:
```
dotnet nuget update source IndustrialsNuGet --username MYUSERNAME --password MYPASSWORD --store-password-in-clear-text
```
Replace MYUSERNAME and MYPASSWORD with the details from Artifactory "Set Me Up" select industrials-nuget-local and Click <Generate Token & Create Instructions>. It is required to store the password in clear text to allow Rider to use the password. If only Visual Studio 2022 is used it will not be necessary. 


## Add private repository to location configuration

The source repository for the backend contains a file - NuGet.Config - that holds the local configuration. 
