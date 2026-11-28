# AspireApiTemplate

This project is my own small aspire template for web APIs.

## Dotnet Coding Conventions

**Baseline:** Use these conventions for any setting not covered by an applicable `.editorconfig`. Where it specifies a setting, `.editorconfig` takes precedence.

## Class Design

- **Single Responsibility Principle:** One class or interface should have only a single responsibility. If the class name contains "and" it likely violates this principle.
- **Open/Closed Principle:** Classes should be open for extension but closed for modification. Design abstractions that allow behavior to be extended without altering existing code.
- **Liskov Substitution Principle:** Subtypes must be substitutable for their base types. Derived classes should extend the behavior of the base class without changing its expected behavior.
- **Interface Segregation Principle:** Clients should not be forced to depend on interfaces they do not use. Split large interfaces into smaller, more specific ones.
- **Dependency Inversion Principle:** High-level modules should not depend on low-level modules; both should depend on abstractions. Abstractions should not depend on details; details should depend on abstractions.
- If initialization logic is implemented (in constructors, factory methods or lifecycle hooks), the resulting state should be consistent and valid, and any required dependencies should be properly injected or initialized. No partially initialized or invalid state should be exposed.
- Interfaces should be preferred over abstract base classes when defining contracts, as they provide greater flexibility and decoupling.
- Static classes which contain non-functional code (e.g., extension methods, utility functions) should be avoided, as they hinder testability and flexibility. Prefer instance-based designs that can be injected and mocked.
- Avoid the `new` keyword when extending base class methods. Use `override` to extend base class behavior instead of hiding it with `new`.
- **Law of Demeter (Principle of Least Knowledge):** A class should only communicate with its immediate collaborators and not with the internal details of other classes. Avoid chaining method calls that reach deep into object graphs. Method chaining by returning the object itself (like LINQ) is acceptable.
- Avoid bidirectional dependencies between classes. Interfaces and Dependency Injection can be used to decouple classes and manage dependencies effectively. Domain models can sometimes rely on bidirectional relationships to model real-world associations, but this should be done with great care.
- Classes should protect their internal state, by not exposing mutable internal fields directly and providing controlled access, with validation, using properties or methods.
- Do not mark classes or records `sealed` by default. Use `sealed` only when derivation must be deliberately prevented, e.g. because a subclass could break invariants, security guarantees or a fixed behavior contract, and state the reason in a comment or the XML doc.
- Avoid `this` and `base` if not necessary.

## Type Members

- Properties should not depend on the order in which they are set. Setting properties should not affect the overall behavior of the object in unexpected ways.
- Prefer methods over properties for operations that have side effects, perform significant computation, or are non-deterministic. Properties should represent simple, quick, and predictable access to the object's state.
- Avoid mutually exclusive properties. If two properties cannot be set at the same time, consider splitting them into separate types or using a single property with a discriminated union or enum to represent the mutually exclusive states.
- **Single Responsibility Principle for Members:** Each member (method, property) should have a single, well-defined responsibility. A method or property name containing "and" likely violates this principle.
- Static members which depend on application state should be avoided, as they can lead to hidden dependencies and make testing difficult.
- Readonly collections should be preferred over mutable collections for public APIs to ensure immutability and prevent unintended modifications.
- Tasks and Collections should never be `null`. Always initialize them to an empty collection or a completed task to avoid null reference exceptions.
- Parameters should be kept as specific and minimal as possible. If a method only requires an iterating collection, consider passing an `IEnumerable<T>` instead of a concrete collection type and if a method only requires one property of an object, consider passing that property directly instead of the entire object.
- Domain specific value types can be used to encapsulate and validate specific pieces of data, for example an ISBN-Number. This can help if validation rules are complex and used frequently.

## Exceptions

- Use exceptions for error reporting instead of return codes. Return codes lead to `if`/`else` chains and make error handling cumbersome and error-prone.
- Use clear and descriptive exception messages that indicate the cause of the error and how it can be avoided.
- Use the most specific exception type available that accurately represents the error condition. Avoid using general exception types like `Exception` or `SystemException` unless absolutely necessary.
- Avoid catching general exceptions unless necessary. Only in the top-level layers for logging, application shutdown, or to return controlled HTTP responses should general exceptions be caught.

## Events

- Always check the event for `null` before invoking it to avoid `NullReferenceException`.
- Use a `protected virtual` method with the `On` prefix followed by the event name to raise events (e.g., `OnClosing`). This allows derived classes to override the event-raising behavior.
- Do not use `null` as an event argument to indicate the absence of data. Instead use `EventArgs.Empty` or a dedicated empty event argument class.

## Generics

- Use `where` constraints to specify the requirements for generic type parameters instead of relying on runtime checks.
- Prefer the `as` operator for casting instead of direct casts that can throw exceptions.
- Prefer the `is` operator for type checking instead of casting and then checking for `null`.

## LINQ

- Materialize LINQ queries before returning them to avoid repeated enumeration, except when returning `IQueryable` or `IQueryable<T>`. Return those queries unmaterialized so callers can compose them.

## Maintainability

- Keep cognitive complexity low. Methods < 15, properties < 3. We use Sonar Cloud rules as guidance.
- Keep visibility as restrictive as possible. Design public APIs consciously.
- Keep boolean variables and properties positively named (e.g., `IsEnabled`, `HasItems`). This avoids double negatives (e.g., avoid `!IsDisabled`).
- The root namespace should match the assembly name.
- One code file should contain a single type (class, struct, interface, enum) and should be named like the type it contains.
- Prefer `using` instead of fully qualified type names when possible. If naming conflicts arise, use aliases to resolve them.
- Avoid magic numbers and strings in the code. Use constants or configuration values instead. Logging strings are permitted as they are contextually clear.
- Use `var` where possible.
- Declare and initialize variables as close as possible to their first use to improve readability and maintainability.
- Avoid multiple `=` assignments in a single statement.
- Prefer Object Initializers for creating and initializing objects when possible.
- Prefer Collection Expressions and Collection Initializers for creating and initializing collections.
- Avoid comparing boolean variables to `true` or `false` explicitly (e.g., use `if (!isEnabled)` instead of `if (isEnabled == false)`).
- Do not modify the variable used as the loop counter in a `for` loop.
- Avoid nested loops when possible; consider refactoring to improve readability and performance.
- Start a new code block for `if`, `else if`, `else`, `for`, `foreach`, `while`, `do` and `case` statements to improve readability.
- When not using unions or closed hierarchies, always include a `default` case in `switch` statements to handle unexpected values.
- `if` statement with an `else if` branch should always include an `else` branch to handle unexpected cases.
- Be careful with early returns. They can improve readability if used right (guard clauses), but overuse can make the control flow harder to follow.
- Instead of using an `if` statement to assign values to variables use:
  - Direct assignment for boolean expressions
  - Conditional (ternary) operator for simple conditional assignments
  - Null-coalescing operator for assigning default values when dealing with potentially null expressions
- Split complex boolean expressions into private methods with descriptive names to improve readability and maintainability.
- Overload methods with optional parameters should call the most specific overload instead of duplicating logic.
- If the default value of an parameter is a compile-time constant, use optional parameters with default values instead of method overloads.
- Optional parameters in interfaces should be used cautiously, as implementing classes must respect the default values defined in the interface. Try to avoid them if possible and if used, ensure that the default values match between the interface and the implementing classes.
- Use named parameters when calling methods only when required due to optional parameters or when using boolean parameters.
- Limit parameter count to 7 to maintain method readability and simplicity, unless a comment explicitly justifies a higher number.
- Avoid `ref` and `out` parameters when possible, prefer returning tuples instead. `TryGet`-pattern methods are an exception where `out` parameters are acceptable.
- Be careful when using boolean parameters in methods. Sometimes a boolean parameter indicates that the method is doing more than one thing.
- Do not assign values to parameters within a method, except for `ref` or `out` parameters.
- Do not comment out code, remove it if not needed.
- Avoid method calls as parameters for other method calls. Assign the result to a variable first to improve debugging.

## Naming Conventions

- Use US English for the entire codebase.
- Avoid keywords of popular programming languages as identifiers to prevent confusion and potential conflicts.

Follow this table for naming conventions:

| Type | Format | Example |
| --- | --- | --- |
| Namespace | `PascalCase` with `.` separator | `BezBoard.Web` |
| Type parameter | `PascalCase` with `T` prefix | `TView` |
| Interface | `PascalCase` with `I` prefix | `IBusinessService` |
| Type (class, struct, enum, record, etc.) | `PascalCase` | `AppDomain` |
| Enum member | `PascalCase` | `FemaleGender` |
| Resource key | `PascalCase` | `SaveButtonTooltipText` |
| Constant | `SCREAMING_SNAKE_CASE` | `MAXIMUM_ITEMS` |
| Private field | `camelCase` with `_` prefix | `_listItem` |
| Property | `PascalCase` | `BackColor` |
| Event | `PascalCase` | `SaveClicked` |
| Event trigger | `PascalCase` with `On` prefix | `OnSaveClicked` |
| Method or local function | `PascalCase` | `ToString` |
| Parameter | `camelCase` | `firstName` |
| Tuple element name | `PascalCase` | `(string FirstName, string LastName) person = ("John", "Doe");` |
| Variable declared by tuple deconstruction | `camelCase` | `var (firstName, lastName) = ("John", "Doe");` |
| Local variable | `camelCase` | `listOfValues` |
| Git branch | `kebab-case` prefixed with a folder, the ticket ID and a hyphen | `dev/1234-my-branch` |

- Avoid numbers in identifier names.
- Avoid `m_`, `s_` or `g_` prefixes for members. All private fields share a `_` prefix, other members have no prefix. If differentiation for static and non-static members is needed, the class is probably too complex.
- Avoid abbreviations in identifier names, except for well known ones (`Id`, `UI`, ...).
- Avoid one letter variables, except for in lambda expressions or for loop indices.
- Base names on the variable usecase, not on their type.
- Collection variables should be named in plural form.
- Name types with nouns or noun phrases that describe their role (e.g., `ExamSearchPage`), or with adjectives or adjective phrases that describe a capability (e.g., `IPersistable`). Prefer a name that states the type’s specific responsibility over vague labels like `Common`, `Helper`, or `Utility`.
- Type Parameters should be prefixed with a `T`. Only if a more specific name gives no benefit, a lone `T` is acceptable. Usually the name stands in relation with the `where` constraint it represents (`TSession` for an `ISession` constraint).
- Do not repeat the type name in a member name. No `SaveEmployee` method on an `Employee` class, use `Save` instead.
- Name things similar to established names. If something behaves like a collection, the methods should follow the established collection naming patterns (e.g., `Add`, `Remove`, `Clear`, `Count`).
- Avoid ambiguous variable names. If a variable `l0` exists, do not create another variable `IO`, due to similar looking characters.
- Name properties with nouns or noun phrases, or occasionally adjective phrases. A property may share its type’s name or its generic type name when that name describes the value, as in `CacheLevel CacheLevel` or `IEnumerable<Employee> Employees`.
- Name Boolean properties affirmatively: use `CanSeek` rather than `CannotSeek`. Consider prefixes such as `Is`, `Has`, `Can`, `Allows`, or `Supports` when they read naturally.
- Method names should be verbs or verb phrases that describe the action performed (e.g., `Save`, `Load`, `CalculateTotal`).
- Namespaces should mirror the folder structure and project names. `BezBoard.Data.Test.Fixtures` should be in `BezBoard.Data.Test\Fixtures\` and the `.csproj` file should be `BezBoard.Data.Test.Fixtures/BezBoard.Data.Test.Fixtures.csproj`
- Events names should be verbs or verb phrases that describe the action that triggers the event (e.g., `SaveClicked`).
- Use suffixes `ing` and `ed` to indicate if an event occurs before or after an action. For example, `Saving` for before an action and `Saved` for after an action, or `Save` for a general event not tied to a specific timing.
- Use `_` to discard unused parameters in lambda expressions or method signatures.
- Use an `Extensions` suffix for static classes that contain extension methods (e.g., `StringExtensions`).
- Only use an `Async` suffix for asynchronous methods, if a synchronous counterpart exists.

## Performance

- Use `.Any()` instead of `.Count() > 0` for checking the existence of elements in a collection, if no O(1) `Count` property is available.
- `async` methods do not run in a separate thread by default, it only allows waiting for asynchronous operations without blocking the calling thread. IO-bound operations benefit from `async`/`await`, while CPU-bound operations may require `Task.Run` or similar approaches.
- Use correct threading mechanisms for CPU-bound operations. `Task.Run` for offloading work to the thread pool, and `Task.Factory.StartNew` with `TaskCreationOptions.LongRunning` for long-running CPU-bound tasks.
- Avoid blocking calls in asynchronous code, such as `Task.Wait` or accessing `Task.Result`, as they can lead to deadlocks in single-threaded synchronization contexts.
- Avoid `Thread.Sleep` in asynchronous code; use `Task.Delay` instead to avoid blocking the thread.

## .NET

- Prefer C# type aliases over built-in types (e.g., use `int` instead of `System.Int32`, `string` instead of `System.String`).
- Prefer syntactic sugar provided by C# over more verbose alternatives (for example for nullability, collection expressions, pattern matching, tuples).
- No hard-coded configuration values. Use configuration files, environment variables, or other appropriate mechanisms to manage application settings.
- Prefer the method syntax over query syntax for LINQ.
- Prefer lambda expressions over anonymous delegates where applicable.
- Avoid using `dynamic` unless absolutely necessary, such as for interop scenarios.
- Tuples (ValueTuples) should be used primarily in private scopes. For public APIs, prefer Records or Classes.
- Use `async`/`await` for asynchronous programming instead of blocking calls or continuations with `Task.ContinueWith`.
- Use file-scoped namespaces.
- Use `global using` directives sparingly and only for commonly used namespaces across the project (e.g., `Xunit` in test projects).
- Use nullable reference types.
- Use `required` keyword for mandatory properties in classes and records to enforce initialization at object creation.
- Raw string literals (`"""ABC"""`) should be used for multi-line strings instead of concatenated strings or verbatim string literals (`@"ABC"`).
- Prefer primary constructors for simple initialization of classes and records where applicable. If more complex initialization logic is required, use traditional constructors.
- Type aliases should be used sparingly and only in a private scope.

## Comments

- Comments should be written in English.
- XML comments should be used where API contract/documentation is required. In projects where XML documentation is not mandatory, only use them where the name alone is not sufficient to convey the purpose or behavior of the member.
- XML comments should convey information even if no access to the source code is available.
- Inline comments often point to code, which should be split into multiple methods, with concise and descriptive names, reducing the need for explanatory comments.
- If inline comments are used, they should explain the "why" behind the code rather than the "how", which should be evident from well-named methods and variables.

## Formatting

- Max line length should be 200 characters.
- Use 4 spaces for indentation.
- Place a space between keywords and parentheses, e.g., `if (condition)` instead of `if(condition)`.
- Place a space between operators, e.g., `a + b` instead of `a+b`.
- Opening and closing braces should be placed on separate lines for blocks:

  ```csharp
  if (condition)
  {
      // code
  }
  ```

- Treat object initializers as block statements:

  ```csharp
  var obj = new MyClass
  {
      Property1 = value1,
      Property2 = value2,
      ComplexProperty =
      {
          SubProperty1 = subValue1,
          SubProperty2 = subValue2
      }
  };
  ```

- Long parameter lists should be split across multiple lines for readability, aligning wrapped parameters with the first one:

  ```csharp
  public class MyClass(int param1,
                       string param2,
                       bool param3)
      : IMyInterface
  {
      public void MyMethod(int param1,
                           string param2,
                           bool param3)
      {
          // code
      }
  }
  ```

- Implementations of interfaces should be on a separate line, indented by 4 spaces, if the parameters were split across multiple lines.
- Lambda blocks should not be indented:

  ```csharp
  var numbers = new List<int> { 1, 2, 3 };
  var squared = numbers.Select(x =>
  {
      return x * x;
  }).ToList();
  ```

- Generally, if an expression is broken across multiple lines, the operator should be placed at the beginning of the new line, so it is clear that the expression continues.
- Expression bodied members should either be in one line, or if on a separate line, the line break should occur before the `=>` and the expression should be properly indented:

  ```csharp
  public int MyProperty => 42;

  public int MyMethod(int x) 
      => x * x;
  ```

- When multiple LINQ methods are chained, each method should be on a separate line for readability:

  ```csharp
  var result = collection
      .Where(x => x.IsActive)
      .OrderBy(x => x.Name)
      .Select(x => x.Name)
      .ToList();
  ```

- Long boolean expressions should be split across multiple lines for readability, indenting subsequent lines and putting the operator at the beginning of the line:

  ```csharp
  if (condition1
      && value1 == value2
      && condition3)
  {
      // code
  }
  ```

- Empty lines should be inserted between multi-line statements, multi-line members, after block closing braces and between two code blocks.
- `using` statements should be ordered alphabetically. Static using statements and alias directives should be placed after regular `using` statements and also ordered alphabetically.
- Members should be ordered in the following order and in each category by visibility:
  1. Constants
  2. Fields
  3. Constructors
  4. Finalizers
  5. Events
  6. Properties
  7. Indexers
  8. Methods
