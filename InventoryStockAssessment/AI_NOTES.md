# AI Notes

## AI Tools Used

I used ChatGPT as an AI development assistant during this assessment.

## How AI Was Used

AI assistance was used for:

- Project structure and scaffolding
- Reviewing C# and ASP.NET Core MVC code
- EF Core and SQL Server implementation guidance
- Stock calculation logic
- Stock movement validation
- Unit test structure
- Debugging compile-time errors
- README and documentation assistance

## Example of an AI Mistake

During development, an AI-generated implementation introduced a mismatch between the
`IProductService` interface and the `ProductService` implementation.

The interface expected an `UpdateAsync(EditProductViewModel)` method while the service
was implemented around the `Product` entity.

This caused a compile-time error:

`ProductService does not implement interface member IProductService.UpdateAsync(...)`

I reviewed the error, identified the interface/service mismatch, and corrected the
implementation so that the service uses the appropriate `Product` entity update flow.

## Developer Responsibility

All generated code was reviewed, tested, and adjusted during development. The final
implementation was verified by running the application and the required unit tests.