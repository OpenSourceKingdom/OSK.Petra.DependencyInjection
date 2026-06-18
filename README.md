# OSK.Petra.DependencyInjection

The core responsibility of this project is to provide the Petra ecosystem the ability to inject required parameters and variables into any object service
type. This is done using the OSK invoker library to perform quick and efficient injection. 

## Usage
You can access the main injector factory using `DependencyInjector`. This factor is capable of injecting any required properties given a valid `IServiceProvider` and a related target object to inject into. The properties to be injected must utilize the `InjectAttribute` for the library to attempt injection.

For service collection related purposes, callers should add the primary dependency injection services to their DI containers, if utilizing the `IGameServiceProvider`. This can be done by calling `AddGameServiceProvider` on the DI container.