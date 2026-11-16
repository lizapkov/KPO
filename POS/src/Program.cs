using Microsoft.Extensions.DependencyInjection;
using POS.Application;
using POS.Domain.Factories;
using POS.Domain.Repositories;
using POS.Domain.Services;
using POS.Infrastructure;
using POS.Presentation;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var services = new ServiceCollection();

services.AddSingleton<IDataStorage>(_ => new JsonStorage("data.json"));
services.AddSingleton<IStudentRepository, JsonStudentRepository>();
services.AddSingleton<ICriterionRepository, JsonCriterionRepository>();
services.AddSingleton<IEvaluationRepository, JsonEvaluationRepository>();
services.AddSingleton<IResultExporter, JsonResultExporter>();
services.AddSingleton<IFinalScoreStrategy, StrongStrategy>();
services.AddSingleton<IFinalScoreStrategy, OnlyWithMarksStrategy>();
services.AddSingleton<FinalScoreCalculator>();
services.AddSingleton<EvaluationFactory>();
services.AddSingleton<Facade>();
services.AddSingleton<ConsoleMenu>();

using var provider = services.BuildServiceProvider();

provider.GetRequiredService<ConsoleMenu>().Run();
