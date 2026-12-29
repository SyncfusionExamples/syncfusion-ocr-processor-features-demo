using Syncfusion.OCRProcessor;
using Syncfusion.Drawing;
using System.Text;

internal static class Program
{
    private static readonly string OutputFolder =
        Path.GetFullPath("../../../Output");

    private static async Task Main()
    {
        Directory.CreateDirectory(OutputFolder);

        ParagraphLevel();
        CharacterLevelWithBounds();
        OverallAndPerWordConfidence();
        ImageOfARecognizedWord();
        HOCRExport();
        await AsyncOCR();
        await MultithreadingWithParallelismLimit();

        Console.WriteLine("All OCR results saved successfully.");
        Console.WriteLine("Output folder: " + OutputFolder);
    }

    private static void SaveResult(string methodName, string content)
    {
        string outputPath = Path.Combine(OutputFolder, methodName + ".txt");

        File.WriteAllText(outputPath, content, Encoding.UTF8);

        Console.WriteLine("Saved: " + outputPath);
    }

    public static void ParagraphLevel()
    {
        StringBuilder sb = new StringBuilder();

        using (OCRProcessor processor = new OCRProcessor())
        {
            processor.Settings.Language = Languages.English;

            using (FileStream imageStream = new FileStream(
                "../../../Inputs/input.jpg", FileMode.Open, FileAccess.Read))
            {
                processor.PerformOCR(
                    imageStream, processor.TessDataPath, out OCRLayoutResult result);

                foreach (Paragraph paragraph in result.Pages[0].Paragraphs)
                {
                    sb.AppendLine("Text: " + paragraph.Text);
                    sb.AppendLine("Rectangle: " + paragraph.Rectangle);
                    sb.AppendLine();
                }
            }
        }

        SaveResult(nameof(ParagraphLevel), sb.ToString());
    }

    public static void CharacterLevelWithBounds()
    {
        StringBuilder sb = new StringBuilder();

        using (OCRProcessor processor = new OCRProcessor())
        {
            processor.Settings.Language = Languages.English;
            processor.Settings.IsCharacterBoundsEnabled = true;

            using (FileStream imageStream = new FileStream(
                "../../../Inputs/input.jpg", FileMode.Open, FileAccess.Read))
            {
                processor.PerformOCR(
                    imageStream, processor.TessDataPath, out OCRLayoutResult result);

                Word word = result.Pages[0].Lines[0].Words[0];

                foreach (Character character in word.Characters)
                {
                    sb.AppendLine(
                        character.Text + " " + character.Rectangle);
                }
            }
        }

        SaveResult(nameof(CharacterLevelWithBounds), sb.ToString());
    }

    public static void OverallAndPerWordConfidence()
    {
        StringBuilder sb = new StringBuilder();

        using (OCRProcessor processor = new OCRProcessor())
        {
            processor.Settings.Language = Languages.English;

            using (FileStream imageStream = new FileStream(
                "../../../Inputs/input.jpg", FileMode.Open, FileAccess.Read))
            {
                processor.PerformOCR(
                    imageStream, processor.TessDataPath, out OCRLayoutResult result);

                Page page = result.Pages[0];

                sb.AppendLine("Page confidence: " + page.Confidence);
                sb.AppendLine();

                foreach (Line line in page.Lines)
                {
                    foreach (Word word in line.Words)
                    {
                        sb.AppendLine(
                            word.Text + " : " + word.Confidence);
                    }
                }
            }
        }

        SaveResult(nameof(OverallAndPerWordConfidence), sb.ToString());
    }

    public static void ImageOfARecognizedWord()
    {
        StringBuilder sb = new StringBuilder();

        using (OCRProcessor processor = new OCRProcessor())
        {
            processor.Settings.Language = Languages.English;
            processor.Settings.IsElementImageEnabled = true;

            using (FileStream imageStream = new FileStream(
                "../../../Inputs/input.jpg", FileMode.Open, FileAccess.Read))
            {
                processor.PerformOCR(
                    imageStream, processor.TessDataPath, out OCRLayoutResult result);

                Word word = result.Pages[0].Lines[0].Words[0];

                string imagePath = Path.Combine(OutputFolder, "Word.png");

                using (Stream wordImage = word.GetImage())
                using (FileStream output = new FileStream(
                    imagePath, FileMode.Create))
                {
                    wordImage.CopyTo(output);
                }

                sb.AppendLine("Recognized Word: " + word.Text);
                sb.AppendLine("Rectangle: " + word.Rectangle);
                sb.AppendLine("Image saved: " + imagePath);
            }
        }

        SaveResult(nameof(ImageOfARecognizedWord), sb.ToString());
    }

    public static void HOCRExport()
    {
        StringBuilder sb = new StringBuilder();

        using (OCRProcessor processor = new OCRProcessor())
        {
            processor.Settings.Language = Languages.English;

            using (FileStream imageStream = new FileStream(
                "../../../Inputs/input.jpg", FileMode.Open, FileAccess.Read))
            {
                processor.PerformOCR(
                    imageStream, processor.TessDataPath, out OCRLayoutResult result);

                string hocrPath = Path.Combine(OutputFolder, "Output.hocr");

                using (FileStream hocr = new FileStream(
                    hocrPath, FileMode.Create))
                {
                    result.SaveAsHocr(hocr);
                }

                sb.AppendLine("hOCR exported successfully.");
                sb.AppendLine("File saved: " + hocrPath);
            }
        }

        SaveResult(nameof(HOCRExport), sb.ToString());
    }

    public static async Task AsyncOCR()
    {
        StringBuilder sb = new StringBuilder();

        try
        {
            using (OCRProcessor processor = new OCRProcessor())
            {
                processor.Settings.Language = Languages.English;

                using (FileStream imageStream = new FileStream(
                    "../../../Inputs/input.jpg", FileMode.Open, FileAccess.Read))
                {
                    string text = await processor.PerformOCRAsync(
                        imageStream, processor.TessDataPath);

                    sb.AppendLine(text);
                }
            }
        }
        catch (Exception ex)
        {
            sb.AppendLine("OCR Error: " + ex);
        }

        SaveResult(nameof(AsyncOCR), sb.ToString());
    }

    public static async Task MultithreadingWithParallelismLimit()
    {
        StringBuilder sb = new StringBuilder();

        try
        {
            using (OCRProcessor processor = new OCRProcessor())
            {
                processor.Settings.Language = Languages.English;
                processor.Settings.MaxDegreeOfParallelism = 2;

                using (FileStream first = new FileStream(
                    "../../../Inputs/input.jpg",
                    FileMode.Open,
                    FileAccess.Read))
                using (FileStream second = new FileStream(
                    "../../../Inputs/input1.jpg",
                    FileMode.Open,
                    FileAccess.Read))
                {
                    Task<string> t1 = processor.PerformOCRAsync(
                        first, processor.TessDataPath);

                    Task<string> t2 = processor.PerformOCRAsync(
                        second, processor.TessDataPath);

                    string[] texts = await Task.WhenAll(t1, t2);

                    sb.AppendLine("===== First Image OCR Result =====");
                    sb.AppendLine(texts[0]);

                    sb.AppendLine();
                    sb.AppendLine("===== Second Image OCR Result =====");
                    sb.AppendLine(texts[1]);
                }
            }
        }
        catch (Exception ex)
        {
            sb.AppendLine("OCR Error:");
            sb.AppendLine(ex.ToString());
        }

        SaveResult(
            nameof(MultithreadingWithParallelismLimit),
            sb.ToString());
    }
}