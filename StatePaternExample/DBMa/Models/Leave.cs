using StatePaternExample.States;
using StatePaternExample.States.Enums.CoreInterfaces;
using StatePaternExample.States.Enums.DocumentTyepes;
using StatePaternExample.States.Enums.DocumentTypeDefinitions;
using StatePaternExample.States.Enums.Statuses;
using System.ComponentModel.DataAnnotations.Schema;

namespace StatePaternExample.DBMa.Models
{
	public class Leave : BaseEntityWithId, IApprovalDocumentInterface<LeaveDocumentDefinition, leave_status_enum>
	{
		[NotMapped]
		public LeaveDocumentDefinition Definition => new LeaveDocumentDefinition();

		public leave_status_enum CurrentStatus { get; set; }

		public document_types_enum documentType => Definition.Type;
	}

	public class PettyCash : BaseEntityWithId, IApprovalDocumentInterface<PettyCashDocumentDefinition, leave_status_enum>
	{
		[NotMapped]
		public PettyCashDocumentDefinition Definition => new PettyCashDocumentDefinition();

		public leave_status_enum CurrentStatus { get; set; }

		public document_types_enum documentType => Definition.Type;
	}
}
