using System.Text.Json;
using E_Learning.Application.Helpers.Pagination;
using Microsoft.AspNetCore.Http;

namespace E_Learning.Api.Extensions;

public static class HttpExtensions
{
    private static readonly JsonSerializerOptions CamelCaseOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static void AddPaginationHeader<T>(this HttpResponse response, PagedList<T> pagedList)
    {
        var metadata = pagedList.MetaData;
        var json = JsonSerializer.Serialize(metadata, CamelCaseOptions);

        response.Headers.Append("X-Pagination", json);
        response.Headers.Append("Access-Control-Expose-Headers", "X-Pagination");
    }
}
