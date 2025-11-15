using System.ComponentModel;
using McpServer.Services;
using Microsoft.AspNetCore.SignalR;
using ModelContextProtocol.Server;
using Nash_Manassas.Hub;
using Project_Manassas.Dto.Requests;
using Project_Manassas.Dto.Responses;
using Project_Manassas.Model;

namespace McpServer;

[McpServerToolType]
public class ProjectMcpTools
{
    private readonly ProjectApiClient _projectClient;
    private readonly IHubContext<ProjectHub> _hub;
    
    public ProjectMcpTools(ProjectApiClient projectClient, IHubContext<ProjectHub> hub)
    {
        _projectClient = projectClient;
        _hub = hub;
    }
    
    [McpServerTool, Description("Retrieves all the projects in the MCP server")]
    public async Task<List<ProjectResponse>> ListProjectsAsync()
    {
        var result = await _projectClient.ListProjectsAsync();
        
        await _hub.Clients.All.SendAsync("listProjects", new 
        {
            type = "list_projects_async",
            count = result.Count,
            data = result
        });
        
        return result;
    }

    [McpServerTool, Description("Retrieve project by Name")]
    public async Task<ProjectResponse> FindProjectByNameAsync(string name)
    {
        var result = await _projectClient.FindProjectByNameAsync(name: name);

        await _hub.Clients.All.SendAsync("findProject", new
        {
            type = "find_project_by_name_async",
            name,
            data = result
        });
        
        return result;
    }

    [McpServerTool, Description("Create new project")]
    public async Task<ProjectEntity> CreateProjectAsync(CreateProjectRequest request)
    {
        var result = await _projectClient.CreateProjectAsync(request: request);

        await _hub.Clients.All.SendAsync("createProject", new
        {
            type = " create_project_async",
            data = result
        });
        
        return result;
    }
    
}