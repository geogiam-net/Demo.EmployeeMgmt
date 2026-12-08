# Introduction

This demo was created as a request from a interview process.

The original description of the tecnical task is at: [Document](https://github.com/geogiam-net/Demo.EmployeeMgmt/blob/main/docs/Aufgabe.md).

The stack is for a full stack developer, which means it includes decision of architecture, design of domain, building backend, frontend and containerizing everything. Also it imposes limitations and provides a Database.

Based on the explanaition of the imaginary client request and database, I assume the client is a small company with a database that is currently in use and can not be changed, at least for now.

We are buildling a working Demo to show it to the client as initial aproach, not a final product.

Having that into consideration, this demo fulfills that purpose, it is missing many things a live deployment should contain, but since I have other interviews in North Germany and Switzerland, I will deliver a simple demo and based on my available time:

- Retry pattern, circuit breaker pattern, timeout pattern, rate limit + lockout (specially for login endpoint), throttling pattern.
- Loggins, monitoring and traces.
- Unit tests and integration tests.

Another thing to point, the kept it simple by letting the webassembly store the token locally and call the Api directly, but in live product one muss never do that, that will open a door for attacks, a better approach will be the BFF pattern + redis. [Link](https://medium.com/@chaimaechakir24/why-you-should-never-store-jwts-in-localstorage-a-simple-guide-to-safer-authentication-63d1651092a6).

Security has to come first, specially when one works with personal data and financial data. If the api is only intended for the webserver, then it should be configured to accept only request from that server.

The task describes some wishes from the client.

If this were a real situation, evidently I would ask questions to check if there are other user cases, if the database can be changed, expanded, or set another one apart to store information for opentelemery.

I will have to ask about the usage, estimated quantity of users, allowed downtime, if we have users with other roles other than admin, if they provide the servers or how much they intend to spend on servers, because that defines if we have a single server for backend and frontend, or we can have a farm, and based on that, some of the patterns still not implemented should be implemented in different ways.

For this demo, we assume the client's company is small and that one single isntance of the backend and frontend will suffice.

One thing that should be communicated to the client is that if they have multiple application that require a login, that one could create a login server/api to decople that functionality from all the applications.

Another extremely important thing to communicate is that financial data and passwords are not encrypted inside the database!

As last point to discuss, the current demo is not safe for concurrent users, I didn't implement transactions or test over datarow changes.

The given database does not has RowVersion or a timestampt to figure out if the data has been changed, in such case we can still program a workaround.

In such scenario Get requests stay the same, Updates and deletes request must receive always a copy of the original that was queried, then before we update or delete, we start a transaction, get the current data and compare to what we have and compare it, if the data has changed then we return a conflict (typically HTTP 409 Conflict) and let the user reload, compare changes, or merge their edits. Else we can safely update or delete and end the transaction. This solution requires changed in the API and in the frontend, because the web.client must keep in memory original values.

## Used Skills

c#, minimal api, interactive Blazor, mudblazor, docker containers, AI agent, SqlServer, plain sql.

## Getting Started

What you need to run the projects:

1. Clone project with Git
2. Activate WSL (only for windows)
3. Install docker in linux
4. Docker compose docker-sqlserver2022.yml and seed the database afterwards by hand
5. Install .Net 10 with SDK in windows
6. Install Visual Studio (code) or Rider if you want to run it locally.

or

1. Clone project with Git
2. Activate WSL (only for windows)
3. Install docker in linux
4. Read and execute the bash commands as explained on [Document](https://github.com/geogiam-net/Demo.EmployeeMgmt/blob/main/docker/README.md).

## Backend Configuration

For the moment only the backend needs appsettings configured, if you run the softawre locally you have to put them in the project, or as alternative configure the user secrets if you use Windows. For more information on how to: https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0&tabs=windows

```
    "ConnectionStrings": {
    	"EmployeeMgmtDb": "",
    },
    "EmployeeMgmtJwt": {
    	"Issuer": "Demo.EmployeeMgmt.Api",
    	"Audience": "Demo.EmployeeMgmt.Web.Client",
    	"SigningKey": "",
    	"ExpirationMinutes": 480
    },
```

## Test

If you want to test, the database should be seeded, else you wont be able to log in.

You can prefill the database manually with the script at `docker/dev-database.sql`, in case you deployed the containers, there is a boolean already set to true to seed the database.

Because this is a demo, I will save you the time to connect to the database and check logins, here is one.

username:
Karl-Heinz.Brandt@example.com

password:
sb2c)d_r?y5l#Hjl
