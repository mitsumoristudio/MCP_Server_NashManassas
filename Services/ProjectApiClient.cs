using System.Diagnostics;
using System.Text.Json;
using Project_Manassas.Dto.Requests;
using Project_Manassas.Dto.Responses;
using Project_Manassas.Model;

namespace McpServer.Services;

public class ProjectApiClient
{
    private readonly HttpClient _httpClient;
   // private readonly string _baseUrl = "http://localhost:5000/api/projects";

    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public ProjectApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("http://localhost:5000/");
    }

    public async Task<List<ProjectResponse>> ListProjectsAsync()
    {
        var response = await _httpClient.GetAsync("api/projects");
        response.EnsureSuccessStatusCode();
        
        var stream = await response.Content.ReadAsStreamAsync();
        var wrapper = await JsonSerializer.DeserializeAsync<ProjectListsResponse>(stream, _jsonOptions);
       
        return wrapper?.Items ?? new List<ProjectResponse>();
    }
    
 
    
    public async Task<ProjectResponse> FindProjectByNameAsync(string name)
    {
        var url = $"{_httpClient.BaseAddress}/by-description?description={Uri.EscapeDataString(name)}";
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        var project = JsonSerializer.Deserialize<ProjectResponse>(json, _jsonOptions);
        
        Debug.Assert(project != null, nameof(project) + " != null");
        return project;
    }

    public async Task<ProjectEntity> CreateProjectAsync(CreateProjectRequest request)
    {
        var newProject = new ProjectEntity
        {
            Id = Guid.NewGuid(),
            Description = request.Description,
            Contractor = request.Contractor,
            CreatedAt = DateTime.UtcNow,
            ProjectName = request.Projectname,
            ProjectNumber = request.Projectnumber,
            Location = request.Location,
            ProjectManager = request.Projectmanager,
        };
        var jsonContent = new StringContent(JsonSerializer.Serialize(newProject, _jsonOptions), System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync(_httpClient.BaseAddress, jsonContent);
        response.EnsureSuccessStatusCode();
        
        var responseJson = await response.Content.ReadAsStringAsync();
        var createdProject = JsonSerializer.Deserialize<ProjectEntity>(responseJson, _jsonOptions);
        return createdProject;
    }
    
}