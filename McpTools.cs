using System.ComponentModel;
using McpServer.Services;
using ModelContextProtocol.Server;
using Project_Manassas.Dto.Requests;
using Project_Manassas.Dto.Responses;
using Project_Manassas.Model;

namespace McpServer;

[McpServerToolType]
public class McpTools
{
    [McpServerTool, Description("Retrieves all projects from Project list")]
    public static Task<List<ProjectResponse>> ListProjectsAsync(ProjectApiClient projectClient)
    {
        return projectClient.ListProjectsAsync();
    }

    [McpServerTool, Description("Retrieve project by Name")]
    public static Task<ProjectResponse> FindProjectByNameAsync(ProjectApiClient projectClient, string name)
    {
        return projectClient.FindProjectByNameAsync(name: name);
    }

    [McpServerTool, Description("Create new project")]
    public static Task<ProjectEntity> CreateProjectAsync(ProjectApiClient projectClient, CreateProjectRequest request)
    {
        return projectClient.CreateProjectAsync(request: request);
    }
    
    
}