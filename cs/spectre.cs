using System.Globalization;
using Spectre.Console;
using Calendar = Spectre.Console.Calendar;

// PdfTesting x = new();
// x.Test1();

// MailTesting engine = new();
// engine.Test1();

Environment.SetEnvironmentVariable("NO_COLOR", "1");


var calendar = new Calendar(2026, 12)
{
    Culture = new CultureInfo("en-US")
};

calendar.AddCalendarEvent(2026, 12, 16);

calendar.HighlightStyle(
    new Style(decoration: Decoration.Bold)
);


AnsiConsole.Write(calendar);

var table = new Table();
table.AddColumn("Name");
table.AddColumn("Vorname");
table.AddRow("Degen", "Jasmin");
table.AddRow("Degen", "Robert");
table.Border(TableBorder.Ascii);

AnsiConsole.Write(table);

var panel = new Panel("Verbindung erfolgreich hergestellt.")
    .Header("Information")
    .Border(BoxBorder.Rounded);

AnsiConsole.Write(panel);

if (AnsiConsole.Confirm("Datei wirklich löschen?"))
{
    var choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("Was möchtest du tun?")
            .AddChoices("Öffnen", "Speichern", "Beenden")
    );

    var selected = AnsiConsole.Prompt(
        new MultiSelectionPrompt<string>()
            .Title("Dienste auswählen:")
            .NotRequired()
            .AddChoices("SSH", "HTTP", "HTTPS", "SMTP")
    );

    string name = AnsiConsole.Ask<string>("Hostname:");
    int port = AnsiConsole.Ask<int>("Port:");

    string password = AnsiConsole.Prompt(
        new TextPrompt<string>("Passwort:")
            .Secret()
    );
}