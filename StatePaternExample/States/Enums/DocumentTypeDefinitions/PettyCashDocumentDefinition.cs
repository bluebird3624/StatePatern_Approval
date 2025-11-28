using StatePaternExample.States.Enums.CoreInterfaces;
using StatePaternExample.States.Enums.DocumentTyepes;
using StatePaternExample.States.Enums.Statuses;

namespace StatePaternExample.States.Enums.DocumentTypeDefinitions
{
	public class PettyCashDocumentDefinition : CoreInterfaces.IDocumentTypeDefinitionInterface<leave_status_enum>
	{
		public document_types_enum Type => document_types_enum.petty_cash;
	}
}
