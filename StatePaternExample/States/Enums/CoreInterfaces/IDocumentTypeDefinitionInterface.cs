using StatePaternExample.States.Enums.DocumentTyepes;

namespace StatePaternExample.States.Enums.CoreInterfaces
{
	public interface IDocumentTypeDefinitionInterface<TStatus> where TStatus : Enum
	{
		document_types_enum Type { get; }
	}
}
