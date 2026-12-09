using Spectre.Console;

var name = AnsiConsole.Ask<string>("¿Cuál es tu [green]nombre[/]?");

var age = AnsiConsole.Prompt(
    new TextPrompt<int>("¿Cuál es tu [green]edad[/]?")
        .Validate(value => value is > 0 and < 120
            ? ValidationResult.Success()
            : ValidationResult.Error("[red]Ingresa una edad válida[/]")));

var position = AnsiConsole.Ask<string>("¿Cuál es tu [green]cargo[/]?");

var gender = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Selecciona tu [green]género[/]")
        .AddChoices("Masculino", "Femenino", "Otro", "Prefiero no decirlo"));

var province = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Selecciona la [green]provincia[/]")
        .AddChoices(LocationCatalog.Data.Keys));

var cities = LocationCatalog.Data[province];

var city = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Selecciona la [green]ciudad[/]")
        .AddChoices(cities.Keys));

var canton = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Selecciona el [green]cantón[/]")
        .AddChoices(cities[city]));

var table = new Table()
    .Title("[green]Datos registrados[/]")
    .AddColumn("Campo")
    .AddColumn("Valor");

table.AddRow("Nombre", Markup.Escape(name));
table.AddRow("Edad", age.ToString());
table.AddRow("Cargo", Markup.Escape(position));
table.AddRow("Género", Markup.Escape(gender));
table.AddRow("Provincia", Markup.Escape(province));
table.AddRow("Ciudad", Markup.Escape(city));
table.AddRow("Cantón", Markup.Escape(canton));

AnsiConsole.Write(table);
