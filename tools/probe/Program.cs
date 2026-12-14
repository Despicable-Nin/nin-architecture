using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using espasyo.API.Controllers;
using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

var service = new AnalysisRunService();
service.Clear();

var req = new CreateAnalysisRunRequest("{ p: 1 }", "{ clusters: [] }", "{ quality: true }");

// Set up a proper controller context with a User (ClaimsPrincipal)
var controller = new AnalysisRunController(service);
controller.ControllerContext = new ControllerContext
{
    HttpContext = new DefaultHttpContext
    {
        User = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "user-123")
        }, "mock"))
    }
};

var (_, before) = await service.GetAllAsync(1, 10);
Console.WriteLine("before: " + before.Count());

var createResult = await controller.Create(req);
Console.WriteLine("controller.Create -> " + createResult.GetType().Name);

var (_, after) = await service.GetAllAsync(1, 10);
Console.WriteLine("after: " + after.Count());
