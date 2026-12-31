namespace System.Diagnostics;

internal static class ActivityExtensions
{
    // Enregistre l'exception sur la trace OpenTelemetry et marque l'opération en erreur.
    public static void SetExceptionTags(this Activity activity, Exception ex)
    {
        activity.AddException(ex);
        activity.SetStatus(ActivityStatusCode.Error, ex.Message);
    }
}
