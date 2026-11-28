namespace CBT.Shared.Constants;

public static class ApiErrorCodes
{
	public const string ValidationFailed = "VALIDATION_FAILED";

	public const string ServiceUnavailable = "SERVICE_UNAVAILABLE";

	public const string NotFound = "NOT_FOUND";

	public const string Duplicate = "DUPLICATE";

	public const string Forbidden = "FORBIDDEN";

	public const string ConnectionError = "CONNECTION_ERROR";

	public const string AuthInvalidCredentials = "AUTH_INVALID_CREDENTIALS";

	public const string AuthTooManyAttempts = "AUTH_TOO_MANY_ATTEMPTS";

	public const string AuthSessionInvalid = "AUTH_SESSION_INVALID";

	public const string AuthAccountInUse = "AUTH_ACCOUNT_IN_USE";

	public const string AuthUnauthorized = "AUTH_UNAUTHORIZED";

	public const string ExamNotScheduled = "EXAM_NOT_SCHEDULED";

	public const string AppLocked = "APP_LOCKED";
}
