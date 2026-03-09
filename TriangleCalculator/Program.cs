using Microsoft.Extensions.DependencyInjection;
using TriangleCalculator;
using TriangleCalculator.Handlers;


var serviceCollection = new ServiceCollection();
serviceCollection.AddTransient<TriangleHandler>();
serviceCollection.AddSingleton<IConsole, SimpleConsole>();

var serviceProvider = serviceCollection.BuildServiceProvider();

var handler = serviceProvider.GetRequiredService<TriangleHandler>();

handler.Handle();