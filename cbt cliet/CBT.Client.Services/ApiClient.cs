using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using CBT.Shared.Common;
using CBT.Shared.Dto.Client;

namespace CBT.Client.Services;

public class ApiClient
{
	private readonly HttpClient _httpClient;

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
	};

	public ApiClient(ClientConfig config)
	{
		_httpClient = new HttpClient
		{
			BaseAddress = new Uri(config.ServerUrl),
			Timeout = TimeSpan.FromSeconds(10L)
		};
	}

	public async Task<ApiResponse<LoginResponseDto>> LoginAsync(string nis, string password, bool lockdownActive)
	{
		ApiResponse<LoginResponseDto> apiResponse = await PostAsync<LoginResponseDto>("/api/v1/client/auth/login", new ClientLoginRequest
		{
			Nis = nis,
			Password = password,
			LockdownActive = lockdownActive
		});
		if (apiResponse.Success && apiResponse.Data != null)
		{
			_httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiResponse.Data.SessionToken);
		}
		return apiResponse;
	}

	public Task<ApiResponse<bool>> VerifyExitPasswordAsync(string password)
	{
		return PostAsync<bool>("/api/v1/client/auth/verify-exit-password", new VerifyExitPasswordRequest
		{
			Password = password
		});
	}

	public async Task<(HeartbeatResult Result, HeartbeatResponseDto? Config)> SendHeartbeatAsync()
	{
		_ = 1;
		try
		{
			using HttpResponseMessage response = await _httpClient.PostAsync("/api/v1/client/auth/heartbeat", null);
			if (response.StatusCode == HttpStatusCode.Unauthorized)
			{
				return (Result: HeartbeatResult.SessionEnded, Config: null);
			}
			if (!response.IsSuccessStatusCode)
			{
				return (Result: HeartbeatResult.ConnectionError, Config: null);
			}
			HeartbeatResponseDto config = null;
			try
			{
				config = (await response.Content.ReadFromJsonAsync<ApiResponse<HeartbeatResponseDto>>(JsonOptions))?.Data;
			}
			catch (Exception)
			{
			}
			return (Result: HeartbeatResult.Ok, Config: config);
		}
		catch
		{
			return (Result: HeartbeatResult.ConnectionError, Config: null);
		}
	}

	public async Task<bool> ReportEventAsync(string type, string details)
	{
		try
		{
			using HttpResponseMessage httpResponseMessage = await _httpClient.PostAsJsonAsync("/api/v1/client/auth/event", new ClientEventRequest
			{
				Type = type,
				Details = details
			}, JsonOptions);
			return httpResponseMessage.IsSuccessStatusCode;
		}
		catch
		{
			return false;
		}
	}

	public async Task LogoutAsync()
	{
		try
		{
			using (await _httpClient.PostAsync("/api/v1/client/auth/logout", null))
			{
			}
		}
		catch
		{
		}
		_httpClient.DefaultRequestHeaders.Authorization = null;
	}

	public async Task<ForcedExitResultDto?> ReportForcedExitAsync(string? sessionToken, bool endSession, DateTime startedAt, string? crashMessage = null)
	{
		_ = 1;
		try
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/client/auth/forced-exit")
			{
				Content = JsonContent.Create(new ForcedExitRequest
				{
					EndSession = endSession,
					StartedAt = startedAt.ToString("dd/MM HH:mm"),
					CrashMessage = crashMessage
				}, null, JsonOptions)
			};
			if (sessionToken != null)
			{
				request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", sessionToken);
			}
			using HttpResponseMessage response = await _httpClient.SendAsync(request);
			if (!response.IsSuccessStatusCode)
			{
				return null;
			}
			return (await response.Content.ReadFromJsonAsync<ApiResponse<ForcedExitResultDto>>(JsonOptions))?.Data;
		}
		catch
		{
			return null;
		}
	}

	private async Task<ApiResponse<T>> PostAsync<T>(string url, object body)
	{
		HttpResponseMessage response;
		try
		{
			response = await _httpClient.PostAsJsonAsync(url, body, JsonOptions);
		}
		catch
		{
			return Fail<T>("CONNECTION_ERROR", "Tidak dapat terhubung ke server ujian. Hubungi pengawas.");
		}
		using (response)
		{
			string json = await response.Content.ReadAsStringAsync();
			try
			{
				ApiResponse<T> apiResponse = JsonSerializer.Deserialize<ApiResponse<T>>(json, JsonOptions);
				if (apiResponse != null)
				{
					return apiResponse;
				}
			}
			catch (JsonException)
			{
			}
			if (response.StatusCode == HttpStatusCode.Unauthorized)
			{
				return Fail<T>("AUTH_SESSION_INVALID", "Sesi ujian sudah diakhiri.");
			}
			return Fail<T>("SERVICE_UNAVAILABLE", $"Gagal memproses respons server (HTTP {(int)response.StatusCode}).");
		}
	}

	private static ApiResponse<T> Fail<T>(string code, string message)
	{
		return new ApiResponse<T>
		{
			Success = false,
			Error = new ApiError
			{
				Code = code,
				Message = message
			}
		};
	}
}
