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

AnsiConsole.MarkupLine($"Nombre: [blue]{Markup.Escape(name)}[/]");
AnsiConsole.MarkupLine($"Edad: [blue]{age}[/]");
AnsiConsole.MarkupLine($"Cargo: [blue]{Markup.Escape(position)}[/]");
AnsiConsole.MarkupLine($"Género: [blue]{Markup.Escape(gender)}[/]");
