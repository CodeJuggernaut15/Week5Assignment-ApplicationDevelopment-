SOLID is a mnemonic coined by Robert C. Martin (Uncle Bob) that represents five essential principles of object-oriented design. When applied well, these principles make code more adaptable, maintainable, and easier to extend as projects grow in complexity. They are language-agnostic but often demonstrated using class-based examples 
The five SOLID principles:
1.	Single Responsibility Principle (SRP)
Each class should have only one well-defined responsibility—one reason to change.
For instance, a class that both calculates and formats data mixes two responsibilities.
The fix is to split it into two: one class for computation and another for formatting output. This makes changes localized and reduces coupling.
2.	Open-Closed Principle (OCP)
Software components should be open to extension but closed to modification.
In practice, new behavior should be added without altering the existing code.
By moving shape-specific logic into individual shape classes and using interfaces, you can introduce new shapes (e.g., Triangle, Hexagon) without rewriting the AreaCalculator class.
3.	Liskov Substitution Principle (LSP)
Subclasses must be usable anywhere their parent class is expected, without changing desirable behavior.
For example, if a VolumeCalculator class extends an AreaCalculator, it should behave consistently so that it can be substituted safely—returning compatible outputs instead of unexpected values or types.
4.	Interface Segregation Principle (ISP)
Clients shouldn’t be forced to depend on methods they don’t use.
Rather than one large interface for all shapes, define smaller, focused ones:
o	ShapeInterface for 2D shapes with area()
o	ThreeDimensionalShapeInterface for 3D shapes with volume()
Classes then only implement what makes sense—Square only has area, while Cuboid has both.
5.	Dependency Inversion Principle (DIP)
High-level modules shouldn’t rely on concrete implementations; both should depend on abstractions (interfaces).
For example, instead of PasswordReminder depending directly on MySQLConnection, it should depend on a generic DBConnectionInterface.
Actual database connectors—MySQLConnection, PostgreSQLConnection, etc.—implement this interface. Thus, swapping databases later won’t require changes in the PasswordReminder logic, only in the injected dependency.


