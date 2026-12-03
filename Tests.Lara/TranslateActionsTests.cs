using Apps.Lara.Actions;
using Apps.Lara.Constants;
using Apps.Lara.Model;
using Apps.Lara.Model.Request.Translations;
using Blackbird.Applications.Sdk.Common.Files;
using Tests.Lara.Base;

namespace Tests.Lara;

[TestClass]
public class TranslateActionsTests : TestBase
{
    [TestMethod]
    public async Task TranslateText_IsSuccessful()
    {
        var action = new TranslateActions(InvocationContext, FileManager);

        var textRequest = new TranslateTextRequest
        {
            Text = "Hello, how are you?",
            TargetLanguage = "uk-UA",
            SourceLanguage = "en"
        };
        var settings = new TranslationSettingsRequest
        {
            Style = TranslationStyles.Creative
        };

        var response = await action.TranslateText(textRequest, settings);

        PrintJsonResult(response);
    }

    [TestMethod]
    public async Task TranslateFile_IsSuccessful()
    {
        var action = new TranslateActions(InvocationContext, FileManager);

        var textRequest = new TranslateFileRequest
        {
            File = new FileReference { Name = "contentful.html" },
            TargetLanguage = "es-ES",
        };
        var settings = new TranslationSettingsRequest { };

        var response = await action.TranslateFile(textRequest, settings);

        PrintJsonResult(response);
    }

    [TestMethod]
    public async Task TranslateFile_original_format_IsSuccessful()
    {
        var action = new TranslateActions(InvocationContext, FileManager);

        var textRequest = new TranslateFileRequest
        {
            File = new FileReference { Name = "test.html" },
            TargetLanguage = "uk-UA",
            OutputFileHandling = "original",
        };
        var settings = new TranslationSettingsRequest
        {
            Style = TranslationStyles.Creative
        };

        var response = await action.TranslateFile(textRequest, settings);

        PrintJsonResult(response);
    }

    [TestMethod]
    public async Task TranslateFile_native_api()
    {
        var action = new TranslateActions(InvocationContext, FileManager);

        var textRequest = new TranslateFileRequest
        {
            File = new FileReference { Name = "test.html", ContentType = "text/html" },
            TargetLanguage = "uk-UA",
            OutputFileHandling = "original",
            FileTranslationStrategy = "lara"
        };
        var settings = new TranslationSettingsRequest { };

        var response = await action.TranslateFile(textRequest, settings);

        PrintJsonResult(response);
    }
}
