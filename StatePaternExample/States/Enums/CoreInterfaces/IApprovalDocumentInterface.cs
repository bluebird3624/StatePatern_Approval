using StatePaternExample.States.Enums.DocumentTyepes;

namespace StatePaternExample.States.Enums.CoreInterfaces
{
	public interface IApprovalDocumentInterface<TDocumentDefinition,TStatus>
		where TStatus : Enum
		where TDocumentDefinition : IDocumentTypeDefinitionInterface<TStatus>
	{
		TDocumentDefinition Definition { get; }
		TStatus CurrentStatus { get; set; }
		document_types_enum documentType { get; }
	}
}
