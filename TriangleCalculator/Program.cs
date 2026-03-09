using Microsoft.Extensions.DependencyInjection;
using TriangleCalculator.Handlers;

var serviceCollection = new ServiceCollection();
serviceCollection.AddTransient<TriangleHandler>();

var serviceProvider = serviceCollection.BuildServiceProvider();

var handler = serviceProvider.GetRequiredService<TriangleHandler>();

handler.Handle();