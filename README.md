## Creating a view.

dotnet aspnet-codegenerator view <ViewName> <Template> -outDir <OutputDirectory>

example: dotnet aspnet-codegenerator view Index Empty -outDir Areas/Sales/View

## Creating a controller.

dotnet aspnet-codegenerator controller -name HomeController -outDir Controllers

## This is also needed.

dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
