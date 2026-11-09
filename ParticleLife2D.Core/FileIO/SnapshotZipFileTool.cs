using Microsoft.Extensions.Logging;
using ParticleLife2D.Core.FileIO.FileModels;
using ParticleLife2D.Core.FileIO.Results;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;

namespace ParticleLife2D.Core.FileIO;

public class SnapshotZipFileTool
{
    private static readonly string ManifestFilename = "Manifest.json";

    private readonly JsonFileTool _jsonFileTool;
    private readonly CsvFileTool _csvFileTool;
    private readonly ILogger<SnapshotZipFileTool> _logger;

    public SnapshotZipFileTool(JsonFileTool jsonFileTool, CsvFileTool csvFileTool, ILogger<SnapshotZipFileTool> logger)
    {
        _jsonFileTool = jsonFileTool;
        _csvFileTool = csvFileTool;
        _logger = logger;
    }

    public async Task<FileIOResult<ManifestJson?>> ExtractManifestAsync(string zipFilepath)
    {
        try
        {
            using FileStream fileStream = new(zipFilepath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using ZipArchive zipArchive = new(fileStream, ZipArchiveMode.Read);

            var manifestResult = await LoadJsonFileEntryAsync<ManifestJson>(zipArchive, ManifestFilename);

            if (manifestResult is null)
            {
                return FileIOResult<ManifestJson?>.Failure(new FileIOError(
                    FileIOErrorCode.ZipEntryNotFoundError,
                    $"The file \"{ManifestFilename}\" is not found in the zip file.",
                    filepath: zipFilepath,
                    entryName: ManifestFilename));
            }
            if (!manifestResult.IsSuccess)
            {
                return FileIOResult<ManifestJson?>.Failure(
                    manifestResult.Error!.WithContext(zipFilepath, ManifestFilename));
            }

            return manifestResult;
        }
        catch (FileNotFoundException ex)
        {
            return FileIOResult<ManifestJson?>.Failure(new FileIOError(
                FileIOErrorCode.FileNotFoundError, ex.Message, filepath: zipFilepath));
        }
        catch (InvalidDataException ex)
        {
            _logger.LogError(ex, "Failed to read ZIP file stream from ({Filepath}).", zipFilepath);
            return FileIOResult<ManifestJson?>.Failure(new FileIOError(
                FileIOErrorCode.ZipError, ex.Message, filepath: zipFilepath));
        }
        catch (NotSupportedException ex)
        {
            _logger.LogError(ex, "Attempted an unsupported operation.");
            return FileIOResult<ManifestJson?>.Failure(new FileIOError(
                FileIOErrorCode.NotSupportedError, ex.Message, filepath: zipFilepath));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogError(ex, "Reading ZIP file ({Filepath}) was denied.", zipFilepath);
            return FileIOResult<ManifestJson?>.Failure(new FileIOError(
                FileIOErrorCode.UnauthorizedAccessError, ex.Message, filepath: zipFilepath));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred whild reading ZIP file ({Filepath}).", zipFilepath);
            return FileIOResult<ManifestJson?>.Failure(new FileIOError(
                FileIOErrorCode.GenericError, ex.Message, filepath: zipFilepath));
        }
    }

    public async Task<FileIOResult<SnapshotZip?>> LoadAsync(string filepath)
    {
        try
        {
            using FileStream fileStream = new(filepath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using ZipArchive zipArchive = new(fileStream, ZipArchiveMode.Read);

            // Read manifest file first. The manifest file is necessary.
            var manifestResult = await LoadJsonFileEntryAsync<ManifestJson>(zipArchive, ManifestFilename);
            if (manifestResult is null)
            {
                return FileIOResult<SnapshotZip?>.Failure(new FileIOError(
                    FileIOErrorCode.ZipEntryNotFoundError,
                    $"The file \"{ManifestFilename}\" is not found in the zip file.",
                    filepath: filepath,
                    entryName: ManifestFilename));
            }
            if (!manifestResult.IsSuccess)
            {
                return FileIOResult<SnapshotZip?>.Failure(
                    manifestResult.Error!.WithContext(filepath, ManifestFilename));
            }

            ManifestJson manifest = manifestResult.Value!;

            /*
             * - Focuses on "ContainedFilenameJson" property.
             *   If the specified filename does not exist, the reading of its corresponding file will be ignored.
             * 
             * - If the corresponding file cannot be read successfully,
             *   the whole zip is considered an invalid snapshot
             */
            ContainedFilenameJson containedFilename = manifest.ContainedFilename;
            RuleParameterJson? ruleParameter = null;
            SimulationSettingJson? simulationSetting = null;
            List<ParticleCsv>? particleSnapshot = null;

            if (!string.IsNullOrWhiteSpace(containedFilename.RuleParameter))
            {
                var ruleParameterResult = await LoadJsonFileEntryAsync<RuleParameterJson>(
                    zipArchive, containedFilename.RuleParameter);

                if (ruleParameterResult is null)
                {
                    return FileIOResult<SnapshotZip?>.Failure(new FileIOError(
                        FileIOErrorCode.ZipEntryNotFoundError,
                        $"The file \"{containedFilename.RuleParameter}\" is not found in the zip file.",
                        filepath: filepath,
                        entryName: containedFilename.RuleParameter));
                }
                if (!ruleParameterResult.IsSuccess)
                {
                    return FileIOResult<SnapshotZip?>.Failure(
                        ruleParameterResult.Error!.WithContext(filepath, containedFilename.RuleParameter));
                }

                ruleParameter = ruleParameterResult.Value;
            }

            if (!string.IsNullOrWhiteSpace(containedFilename.SimulationSetting))
            {
                var simulationSettingResult = await LoadJsonFileEntryAsync<SimulationSettingJson>(
                    zipArchive, containedFilename.SimulationSetting);

                if (simulationSettingResult is null)
                {
                    return FileIOResult<SnapshotZip?>.Failure(new FileIOError(
                        FileIOErrorCode.ZipEntryNotFoundError,
                        $"The file \"{containedFilename.SimulationSetting}\" is not found in the zip file.",
                        filepath: filepath,
                        entryName: containedFilename.SimulationSetting));
                }
                if (!simulationSettingResult.IsSuccess)
                {
                    return FileIOResult<SnapshotZip?>.Failure(
                        simulationSettingResult.Error!.WithContext(filepath, containedFilename.SimulationSetting));
                }

                simulationSetting = simulationSettingResult.Value;
            }

            if (!string.IsNullOrWhiteSpace(containedFilename.ParticleSnapshot))
            {
                var particleSnapshotResult = await LoadCsvFileEntryAsync<ParticleCsv>(
                    zipArchive, containedFilename.ParticleSnapshot);

                if (particleSnapshotResult is null)
                {
                    return FileIOResult<SnapshotZip?>.Failure(new FileIOError(
                        FileIOErrorCode.ZipEntryNotFoundError,
                        $"The file \"{containedFilename.ParticleSnapshot}\" is not found in the zip file.",
                        filepath: filepath,
                        entryName: containedFilename.ParticleSnapshot));
                }
                if (!particleSnapshotResult.IsSuccess)
                {
                    return FileIOResult<SnapshotZip?>.Failure(
                        particleSnapshotResult.Error!.WithContext(filepath, containedFilename.ParticleSnapshot));
                }

                particleSnapshot = particleSnapshotResult.Value;
            }

            return FileIOResult<SnapshotZip?>.Success(new SnapshotZip()
            {
                Manifest = manifest,
                RuleParameter = ruleParameter,
                SimulationSetting = simulationSetting,
                ParticleSnapshot = particleSnapshot
            });
        }
        catch (FileNotFoundException ex)
        {
            return FileIOResult<SnapshotZip?>.Failure(new FileIOError(
                FileIOErrorCode.FileNotFoundError, ex.Message, filepath: filepath));
        }
        catch (InvalidDataException ex)
        {
            _logger.LogError(ex, "Failed to read ZIP file stream from ({Filepath}).", filepath);
            return FileIOResult<SnapshotZip?>.Failure(new FileIOError(
                FileIOErrorCode.ZipError, ex.Message, filepath: filepath));
        }
        catch (NotSupportedException ex)
        {
            _logger.LogError(ex, "Attempted an unsupported operation.");
            return FileIOResult<SnapshotZip?>.Failure(new FileIOError(
                FileIOErrorCode.NotSupportedError, ex.Message, filepath: filepath));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogError(ex, "Reading ZIP file ({Filepath}) was denied.", filepath);
            return FileIOResult<SnapshotZip?>.Failure(new FileIOError(
                FileIOErrorCode.UnauthorizedAccessError, ex.Message, filepath: filepath));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred whild reading ZIP file ({Filepath}).", filepath);
            return FileIOResult<SnapshotZip?>.Failure(new FileIOError(
                FileIOErrorCode.GenericError, ex.Message, filepath: filepath));
        }
    }

    public async Task<FileIOResult> SaveAsync(SnapshotZip snapshot, string filepath)
    {
        try
        {
            string tempFilepath = Path.Combine(Path.GetTempPath(), Path.GetFileName(filepath));
            bool writeSuccessfully = true;
            FileIOError? error = null;

            // Write the file to temp folder first
            using (FileStream fileStream = new(tempFilepath, FileMode.Create, FileAccess.Write, FileShare.Read))
            using (ZipArchive zipArchive = new(fileStream, ZipArchiveMode.Create))
            {
                ManifestJson manifest = snapshot.Manifest;

                // Write manifest
                var manifestSaveResult = await SaveJsonFileEntryAsync(zipArchive, manifest, ManifestFilename);
                if (!manifestSaveResult.IsSuccess)
                {
                    writeSuccessfully = false;
                    error = manifestSaveResult.Error!.WithContext(filepath, ManifestFilename);
                }

                /*
                 * Focuses on "ContainedFilenameJson" property.
                 * If the specified filename does not exist, the reading of its corresponding file will be ignored.
                 */
                ContainedFilenameJson containedFilename = manifest.ContainedFilename;

                // Write rule parameter
                if (writeSuccessfully
                    && !string.IsNullOrWhiteSpace(containedFilename.RuleParameter)
                    && snapshot.RuleParameter is not null)
                {
                    var ruleParameterSaveResult = await SaveJsonFileEntryAsync(
                        zipArchive, snapshot.RuleParameter, containedFilename.RuleParameter);

                    if (!ruleParameterSaveResult.IsSuccess)
                    {
                        writeSuccessfully = false;
                        error = ruleParameterSaveResult.Error!.WithContext(
                            filepath, containedFilename.RuleParameter);
                    }
                }

                // Write simulation setting
                if (writeSuccessfully
                    && !string.IsNullOrWhiteSpace(containedFilename.SimulationSetting)
                    && snapshot.SimulationSetting is not null)
                {
                    var simulationSettingSaveResult = await SaveJsonFileEntryAsync(
                        zipArchive, snapshot.SimulationSetting, containedFilename.SimulationSetting);

                    if (!simulationSettingSaveResult.IsSuccess)
                    {
                        writeSuccessfully = false;
                        error = simulationSettingSaveResult.Error!.WithContext(
                            filepath, containedFilename.SimulationSetting);
                    }
                }

                // Write particle snapshot
                if (writeSuccessfully
                    && !string.IsNullOrWhiteSpace(containedFilename.ParticleSnapshot)
                    && snapshot.ParticleSnapshot is not null)
                {
                    var particleSnapshotSaveResult = await SaveCsvFileEntryAsync(
                        zipArchive, snapshot.ParticleSnapshot, containedFilename.ParticleSnapshot);

                    if (!particleSnapshotSaveResult.IsSuccess)
                    {
                        writeSuccessfully = false;
                        error = particleSnapshotSaveResult.Error!.WithContext(
                            filepath, containedFilename.ParticleSnapshot);
                    }
                }
            }

            // Move the file from temp path to target path if writeSuccessfully. Otherwise delete it.
            FileInfo tempFile = new(tempFilepath);

            if (!writeSuccessfully)
            {
                tempFile.Delete();
                return FileIOResult.Failure(
                    error ?? new FileIOError(FileIOErrorCode.GenericError, "Failed to save the snapshot.", filepath: filepath));
            }

            tempFile.MoveTo(filepath, true);
            return FileIOResult.Success();
        }
        catch (FileNotFoundException ex)
        {
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.FileNotFoundError, ex.Message, filepath: filepath));
        }
        catch (InvalidDataException ex)
        {
            _logger.LogError(ex, "Failed to write ZIP file stream to ({Filepath}).", filepath);
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.ZipError, ex.Message, filepath: filepath));
        }
        catch (NotSupportedException ex)
        {
            _logger.LogError(ex, "Attempted an unsupported operation.");
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.NotSupportedError, ex.Message, filepath: filepath));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogError(ex, "Writing ZIP file ({Filepath}) was denied.", filepath);
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.UnauthorizedAccessError, ex.Message, filepath: filepath));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred whild writing ZIP file ({Filepath}).", filepath);
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.GenericError, ex.Message, filepath: filepath));
        }
    }

    private async Task<FileIOResult<T?>?> LoadJsonFileEntryAsync<T>(ZipArchive zipArchive, string filename) where T : class
    {
        if (zipArchive.GetEntry(filename) is ZipArchiveEntry entry)
        {
            using Stream stream = await entry.OpenAsync();  // Only one entry may be held open at a time
            return await _jsonFileTool.LoadAsync<T>(stream);
        }

        // The null value means that given filename is not found in the zip archive.
        return null;
    }

    private async Task<FileIOResult<List<T>?>?> LoadCsvFileEntryAsync<T>(ZipArchive zipArchive, string filename) where T : class
    {
        if (zipArchive.GetEntry(filename) is ZipArchiveEntry entry)
        {
            using Stream stream = await entry.OpenAsync();  // Only one entry may be held open at a time
            return await _csvFileTool.LoadAsync<T>(stream);
        }

        // The null value means that given filename is not found in the zip archive.
        return null;
    }

    private async Task<FileIOResult> SaveJsonFileEntryAsync<T>(ZipArchive zipArchive, T fileObject, string filename) where T : class
    {
        ZipArchiveEntry entry = zipArchive.CreateEntry(filename);
        using Stream stream = await entry.OpenAsync();  // Only one entry may be held open at a time
        return await _jsonFileTool.SaveAsync(fileObject, stream);
    }

    private async Task<FileIOResult> SaveCsvFileEntryAsync<T>(ZipArchive zipArchive, List<T> objects, string filename) where T : class
    {
        ZipArchiveEntry entry = zipArchive.CreateEntry(filename);
        using Stream stream = await entry.OpenAsync();  // Only one entry may be held open at a time
        return await _csvFileTool.SaveAsync(objects, stream);
    }
}
