namespace MackySoft.Testing.IO;

/// <summary> Specifies how a test directory reports cleanup failures. </summary>
public enum DirectoryCleanupMode
{
    /// <summary> Throws an <see cref="IOException" /> when the directory cannot be deleted. </summary>
    Strict,

    /// <summary> Suppresses expected filesystem failures after attempting to delete the directory. </summary>
    BestEffort,
}
