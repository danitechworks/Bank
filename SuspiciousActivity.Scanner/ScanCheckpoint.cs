namespace SuspiciousActivity.Scanner;

internal static class ScanCheckpoint
{
    public static async Task<int> ReadAsync(string checkpointPath, string legacyCheckpointPath)
    {
        if (!File.Exists(checkpointPath) && File.Exists(legacyCheckpointPath))
        {
            File.Move(legacyCheckpointPath, checkpointPath);
        }

        if (!File.Exists(checkpointPath))
        {
            return 0;
        }

        var savedValue = await File.ReadAllTextAsync(checkpointPath);

        if (!int.TryParse(savedValue, out var transactionId) || transactionId < 0)
        {
            throw new InvalidDataException($"Invalid scan checkpoint in '{checkpointPath}'.");
        }

        return transactionId;
    }

    public static async Task SaveAsync(string checkpointPath, int transactionId)
    {
        // Write to a temporary file first, then move it to the checkpoint path to avoid partial writes
        var temporaryPath = $"{checkpointPath}.tmp";

        await File.WriteAllTextAsync(
            temporaryPath,
            transactionId.ToString(System.Globalization.CultureInfo.InvariantCulture));

        File.Move(temporaryPath, checkpointPath, overwrite: true);
    }
}
