# Syncfusion OCR Processor - New Features Demo

This repository contains a .NET application demonstrating newly added capabilities in the **Syncfusion OCR Processor** library: paragraph-level OCR layout, character bounds, recognition confidence, recognized-word image extraction, hOCR export, asynchronous OCR, and parallel OCR processing.

The sample reads input images, runs each feature, and saves its results to separate files for easy inspection and comparison.

## Features demonstrated

| Feature / method | What it demonstrates | Output |
| --- | --- | --- |
| `ParagraphLevel()` | Recognized paragraph text and its bounding rectangle | `ParagraphLevel.txt` |
| `CharacterLevelWithBounds()` | Characters and bounding rectangles for the first recognized word | `CharacterLevelWithBounds.txt` |
| `OverallAndPerWordConfidence()` | Page confidence and confidence for each recognized word | `OverallAndPerWordConfidence.txt` |
| `ImageOfARecognizedWord()` | Extracts the image of the first recognized word | `ImageOfARecognizedWord.txt`, `Word.png` |
| `HOCRExport()` | Exports recognized text and layout information in hOCR format | `HOCRExport.txt`, `Output.hocr` |
| `AsyncOCR()` | Performs OCR asynchronously with `PerformOCRAsync()` | `AsyncOCR.txt` |
| `MultithreadingWithParallelismLimit()` | Starts two asynchronous OCR operations with `MaxDegreeOfParallelism = 2` | `MultithreadingWithParallelismLimit.txt` |

> **Scope:** This is a feature demonstration, not an automated accuracy or performance benchmark. The character-bounds and word-image examples intentionally use only the first recognized word. The parallel example demonstrates two OCR calls; it does not, by itself, prove that two native Tesseract engines ran simultaneously.

## Prerequisites

- Visual Studio or a compatible .NET SDK for the target framework of the included console project.
- The **Syncfusion OCR Processor** package/assemblies that expose the APIs used in this sample, with their matching dependencies. Use the version specified by the sample project or your applicable Syncfusion release.
- Tesseract native components and **English language data** (`eng.traineddata`) configured as required by that OCR Processor build.
- Windows/Linux/macOS environment supported by the exact OCR Processor package and native dependencies being used.

The exact target framework and dependency versions should be checked in the repository's `.csproj` file. Do not mix assemblies from different Syncfusion builds.

## Project structure

The application expects the following relative layout when run from the standard build output directory:

```text
Project/
├── Inputs/
│   ├── input.jpg
│   └── input1.jpg
├── Output/                     # Created automatically
│   ├── ParagraphLevel.txt
│   ├── CharacterLevelWithBounds.txt
│   ├── OverallAndPerWordConfidence.txt
│   ├── ImageOfARecognizedWord.txt
│   ├── HOCRExport.txt
│   ├── AsyncOCR.txt
│   ├── MultithreadingWithParallelismLimit.txt
│   ├── Word.png
│   └── Output.hocr
├── Program.cs
└── <project-name>.csproj
```

## How to run

1. Clone or download this repository.
2. Open the console application project in Visual Studio.
3. Restore the project dependencies. If the repository references private OCR assemblies, configure those references to point to your compatible local assemblies.
4. Place the images in `Inputs/`:
   - `input.jpg` is used by the paragraph, character, confidence, word-image, hOCR, async, and first parallel OCR operations.
   - `input1.jpg` is used by the second parallel OCR operation.
5. Ensure the Tesseract language data and native runtime dependencies are available to the application.
6. Build and run the application. From the project directory, you can typically use:

   ```bash
   dotnet restore
   dotnet run
   ```

7. Open `Output/` and inspect the generated files.

### File paths

The sample uses relative input paths such as:

```csharp
"../../../Inputs/input.jpg"
"../../../Inputs/input1.jpg"
```

It also creates the output directory with:

```csharp
private static readonly string OutputFolder =
    Path.GetFullPath("../../../Output");
```

These paths are resolved relative to the **process working directory**. They work only if that directory makes `../../../` point to the project directory. If running with `dotnet run` or a different IDE working directory, update the paths or configure the working directory accordingly. For a more portable sample, use `AppContext.BaseDirectory` with a known project-relative path.

## Understanding the results

- **ParagraphLevel.txt:** Paragraph text followed by its rectangle.
- **CharacterLevelWithBounds.txt:** Character text and rectangle for each character in the first word.
- **OverallAndPerWordConfidence.txt:** Page confidence and a list of words with their confidence values. Confidence is an OCR estimate, not a guarantee of correctness.
- **ImageOfARecognizedWord.txt / Word.png:** First recognized word details and its extracted image.
- **HOCRExport.txt / Output.hocr:** Export status/path and the actual hOCR document.
- **AsyncOCR.txt:** Recognized text returned by the asynchronous API, or an error message if the method catches an exception.
- **MultithreadingWithParallelismLimit.txt:** Recognized text from both images, separated by headings.

Files are overwritten on subsequent successful runs. A failed method may stop execution before later outputs are created; previously generated files may remain in `Output/`, so clear the folder before a fresh validation run if needed.

## API settings used

```csharp
processor.Settings.Language = Languages.English;
processor.Settings.IsCharacterBoundsEnabled = true; // Character bounds demo
processor.Settings.IsElementImageEnabled = true;    // Word image demo
processor.Settings.MaxDegreeOfParallelism = 2;      // Parallel OCR demo
```

The synchronous layout examples use:

```csharp
processor.PerformOCR(imageStream, processor.TessDataPath,
    out OCRLayoutResult result);
```

The asynchronous examples use `PerformOCRAsync(...)` and await the returned task(s).

## Additional resources

- [Syncfusion documentation](https://help.syncfusion.com/document-processing/data-extraction/net/ocr-overview)
- [Syncfusion NuGet packages](https://www.nuget.org/packages/Syncfusion.PDF.OCR.Net.Core)
